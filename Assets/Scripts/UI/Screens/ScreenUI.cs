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
      [SerializeField] private ShowerValueText _hitPointsShowerValueText;
      [SerializeField] private ShowerValueText _scoreShowerValueText;
      [SerializeField] private Button _pauseButton;
      [SerializeField] private GameLoopService _gameLoop;

      private void Awake()
      {
         _pauseButton.onClick.AddListener(PauseButtonClickHandle);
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
         else if  (_gameLoop.CurrentState() == GameLoopStateId.Pause)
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
      }
   }
}