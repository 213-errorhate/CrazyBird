using UnityEngine;

namespace CrazyBird 
{
    public class GameManager : MonoSingleton<GameManager>
    {
        [SerializeField]
        private int score = 0;
        public int Score { get { return score; } }
        [SerializeField]
        private int best = 0;
        public int Best { get { return best; } }
        [SerializeField]
        private int currentLevelId = 1;

        public PipelineGenerator pipelineGenerator;
        public Player player;
        public LevelManager levelManager;
        public enum GameState
        {
            Ready,
            Game,
            Over
        }
        public GameState gameState = GameState.Ready;


        protected override void OnStart()
        {
            if (PlayerPrefs.HasKey("BestScore")) best = PlayerPrefs.GetInt("BestScore");

            player.OnDeath += Player_OnDeath;
        }

        private void Player_OnDeath()
        {
            gameState = GameState.Over;
            pipelineGenerator.StopCreate();
            pipelineGenerator.Stop();
            PlayerPrefs.SetInt("BestScore", Mathf.Max(best, score));
            HUD.Instance.GameOverUI();
        }

        public void GameStart() 
        {
            if (gameState == GameState.Ready) gameState = GameState.Game;
            pipelineGenerator.StartCreate();
            levelManager.LoadLevel(currentLevelId);
        }

        public void LoadScene()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(2);
        }

        public void ScorePlus(int num)
        {
            score += num;
        }
    }

}