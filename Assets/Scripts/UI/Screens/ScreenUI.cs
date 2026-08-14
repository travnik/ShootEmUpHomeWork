using System;
using ShootEmUp;
using UI.Elements;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.Screens
{
    public class ScreenUI : ViewBase
    {
        private const int ScorePointByKillEnemy = 5;

        [SerializeField] private ShowerValueText _hitPointsShowerValueText;
        [SerializeField] private ShowerValueText _scoreShowerValueText;
        [SerializeField] private Button _pauseButton;
        [SerializeField] private GameLoopService _gameLoop;

        private PlayerHitPointsComponent _hitPointsComponent;
        private EnemyManager _enemyManager;
        private int _score;

        private void Awake()
        {
            _hitPointsComponent = FindFirstObjectByType<PlayerHitPointsComponent>();
            _hitPointsComponent.OnChangeHp += SetHitPoints;

            _enemyManager = FindFirstObjectByType<EnemyManager>();
            _enemyManager.OnEnemyDead += EnemyManagerOnEnemyDead;

            _pauseButton.onClick.AddListener(PauseButtonClickHandle);

            SetHitPoints(_hitPointsComponent.HitPoints);
            SetScore(_score);
        }

        private void EnemyManagerOnEnemyDead(Enemy _)
        {
            _score += ScorePointByKillEnemy;
            SetScore(_score);
        }

        public void SetHitPoints(int value)
        {
            _hitPointsShowerValueText.SetText(value.ToString());
        }

        public void SetScore(int value)
        {
            _scoreShowerValueText.SetText(value.ToString());
        }

        private void PauseButtonClickHandle()
        {
            if (_gameLoop.CurrentState() == GameLoopStateId.Playing)
            {
                _gameLoop.PauseGame();
                Debug.Log("Pause game");
            }
            else if (_gameLoop.CurrentState() == GameLoopStateId.Pause)
            {
                Debug.Log("Resume game");
                _gameLoop.ResumeGame();
            }

            UnselectButton();
        }

        public void UnselectButton() =>
            EventSystem.current.SetSelectedGameObject(null);

        private void OnDestroy()
        {
            _pauseButton.onClick.RemoveListener(PauseButtonClickHandle);
            _hitPointsComponent.OnChangeHp -= SetHitPoints;
            _enemyManager.OnEnemyDead -= EnemyManagerOnEnemyDead;
        }
    }
}