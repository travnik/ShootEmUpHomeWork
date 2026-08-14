namespace ShootEmUp
{
    public interface IGameListenerPause : IGameListener
    {
        void PauseGame();
        void ResumeGame();
    }
}