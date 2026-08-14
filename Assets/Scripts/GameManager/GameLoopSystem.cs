using System;
using UnityEngine;

namespace ShootEmUp
{
    public class GameLoopSystem : MonoBehaviour
    {
        [SerializeField] 
        private GameLoopService _gameLoop;

        [SerializeField]
        private Character _character;

        private void Awake()
        {
            _gameLoop.CollectAllListeners();
            _gameLoop.AwaitGame();
        }

        private void Update()
        {
            if (_gameLoop.CurrentState() == GameLoopStateId.Playing)
            {
                _gameLoop.Tick(Time.deltaTime);
            }
        }

        private void FixedUpdate()
        {
            if (_gameLoop.CurrentState() == GameLoopStateId.Playing)
            {
                _gameLoop.FixedTick();
            }
        }

        private void OnEnable()
        {
            _character.OnDead += OnCharacterDeath;
        }

        private void OnDisable()
        {
            _character.OnDead -= OnCharacterDeath;
        }

        private void OnCharacterDeath(Character _)
        {
            _gameLoop.FinishGame();
        }
    }
}