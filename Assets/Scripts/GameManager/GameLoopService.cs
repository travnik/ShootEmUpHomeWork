using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShootEmUp
{
    public enum GameLoopStateId
    {
        None = 0,
        Start = 1,
        Pause = 2,
        Playing = 3,
        Resume = 4,
        Finish = 5,
    }

    public sealed class GameLoopService : MonoBehaviour
    {
        private List<IGameListener> _listeners = new();
        private List<IGameListenerAwake> _awakeListeners = new();
        private List<IGameStartListener> _startListeners = new();
        private List<IGameListenerUpdate> _updateListeners = new();
        private List<IGameListenerFixedUpdate> _fixedUpdateListeners = new();
        private List<IGameListenerPause> _pauseListeners = new();
        private List<IGameListenerFinish> _finishListeners = new();

        private GameLoopStateId _currentState = GameLoopStateId.None;

        public GameLoopStateId CurrentState()
        {
            return _currentState;
        }

        public void CollectAllListeners()
        {
            var allMonoBehaviours = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);

            foreach (var monobeh in allMonoBehaviours)
            {
                if (monobeh is IGameListener listener)
                {
                    AddListener(listener);
                }
            }
        }

        public void AwaitGame()
        {
            for (int i = 0; i < _awakeListeners.Count; i++)
            {
                _awakeListeners[i].GameAwake();
            }

            _currentState = GameLoopStateId.Start;
            Debug.Log("Starting game");
        }

        public void StartGame()
        {
            for (int i = 0; i < _startListeners.Count; i++)
            {
                _startListeners[i].StartGame();
            }

            _currentState = GameLoopStateId.Playing;
            Debug.Log("Starting game");
        }

        public void PauseGame()
        {
            foreach (var listener in _pauseListeners)
            {
                listener.PauseGame();
            }

            Time.timeScale = 0;
            _currentState = GameLoopStateId.Pause;
        }

        public void ResumeGame()
        {
            foreach (var listener in _pauseListeners)
            {
                listener.ResumeGame();
            }

            Time.timeScale = 1;
            _currentState = GameLoopStateId.Playing;
        }

        public void Tick(float deltaTime)
        {
            foreach (var listener in _updateListeners)
            {
                listener.TickGame(deltaTime);
            }
        }

        public void FixedTick()
        {
            foreach (var listener in _fixedUpdateListeners)
            {
                listener.FixedTickGame(Time.fixedDeltaTime);
            }
        }

        public void FinishGame()
        {
            Debug.Log("Game over!");
            foreach (var listener in _finishListeners)
            {
                listener.FinishGame();
            }

            Time.timeScale = 0;
            _currentState = GameLoopStateId.Finish;
        }

        private void AddListener(IGameListener listener)
        {
            _listeners.Add(listener);

            if (listener is IGameListenerAwake awakeListener)
            {
                _awakeListeners.Add(awakeListener);
            }

            if (listener is IGameStartListener startListener)
            {
                _startListeners.Add(startListener);
            }

            if (listener is IGameListenerUpdate updateListener)
            {
                _updateListeners.Add(updateListener);
            }

            if (listener is IGameListenerFixedUpdate fixedUpdateListener)
            {
                _fixedUpdateListeners.Add(fixedUpdateListener);
            }

            if (listener is IGameListenerPause pauseListener)
            {
                _pauseListeners.Add(pauseListener);
            }

            if (listener is IGameListenerFinish finishListener)
            {
                _finishListeners.Add(finishListener);
            }
        }
    }
}