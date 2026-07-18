using UnityEngine;

namespace ShootEmUp
{
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private GameObject _character;
        private PlayerHitPointsComponent _playerHitPointsComponent;

        private void Awake()
        {
            _playerHitPointsComponent = _character.GetComponent<PlayerHitPointsComponent>();
        }

        private void OnEnable()
        {
            _playerHitPointsComponent.OnHpEmpty += OnCharacterDeath;
        }

        private void OnDisable()
        {
            _playerHitPointsComponent.OnHpEmpty -= OnCharacterDeath;
        }

        private void OnCharacterDeath(GameObject _)
        {
            FinishGame();
        }

        public void FinishGame()
        {
            Debug.Log("Game over!");
            Time.timeScale = 0;
        }
    }
}