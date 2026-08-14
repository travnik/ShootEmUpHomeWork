using System;
using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using ShootEmUp;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Screens
{
    public class ScreenMenuStart : ViewBase
    {
        [SerializeField] private Button _startButton;
        [SerializeField] private TMPro.TextMeshProUGUI _timeRemainText;
        [SerializeField] private GameLoopService _gameLoop;
        
        private void Start()
        {
            _startButton.onClick.AddListener(() =>
            {

                WaitAndStartAsync(this.GetCancellationTokenOnDestroy())
                    .Forget();
            });
        }

        private async UniTask WaitAndStartAsync(CancellationToken cancellationToken)
        {
            _startButton.gameObject.SetActive(false);
            for (var i = 3; i > 0; i--)
            {
                _timeRemainText.text = i.ToString();
                await UniTask.Delay(
                    delayTimeSpan: TimeSpan.FromSeconds(1),
                    cancellationToken: cancellationToken
                );
            }
            _timeRemainText.text = "Go";
            await UniTask.Delay(
                delayTimeSpan: TimeSpan.FromSeconds(1),
                cancellationToken: cancellationToken
            );

            //new SetStatusGameLoopCommand(GameLoopStatus.GamePlay).Execute();
            _gameLoop.StartGame();
            
            Hide();
            _startButton.gameObject.SetActive(true);
        }
    }
}