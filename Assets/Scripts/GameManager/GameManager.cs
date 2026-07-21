using UnityEngine;

namespace ShootEmUp
{
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] 
        private Character _character;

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
            FinishGame();
        }

        public void FinishGame()
        {
            Debug.Log("Game over!");
            Time.timeScale = 0;
        }
    }
}