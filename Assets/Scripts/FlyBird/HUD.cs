using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace FlyBird 
{
    public class HUD : MonoSingleton<HUD>
    {
        private Animator groundAnimator;
        private Button startButton;
        private Button restartButton;
        private TextMeshProUGUI scoreTexe;
        private TextMeshProUGUI overScoreText;
        private TextMeshProUGUI overBestText;
        private GameObject gameReadyPanel;
        private GameObject gamePanel;
        private GameObject gameOverPanel;
        public Player player;

        [SerializeField]
        private int score = 0;
        [SerializeField]
        private int best = 0;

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
            groundAnimator = GameObject.Find("ground").GetComponent<Animator>();
            startButton = GameObject.Find("GameReadyPanel/StartButton").GetComponent<Button>();
            restartButton = GameObject.Find("GameOverPanel/RestartButton").GetComponent<Button>();
            scoreTexe = GameObject.Find("GamePanel/Score Text").GetComponent<TextMeshProUGUI>();
            overScoreText = GameObject.Find("GameOverPanel/Score/Score Text").GetComponent<TextMeshProUGUI>();
            overBestText = GameObject.Find("GameOverPanel/Best/Best Text").GetComponent<TextMeshProUGUI>();
            gameReadyPanel = GameObject.Find("GameReadyPanel");
            gamePanel = GameObject.Find("GamePanel");
            gameOverPanel = GameObject.Find("GameOverPanel");

            scoreTexe.text = score.ToString();
            overScoreText.text = "0";
            overBestText.text = best.ToString();

            startButton.onClick.AddListener(OnClickStartButton);
            restartButton.onClick.AddListener(LoadScene);

            player.OnDeath += Player_OnDeath;

            UiUpdate();
        }
        private void Update()
        {
            if (gameState == GameState.Game)
            {
                scoreTexe.text = score.ToString();
            }
        }

        private void UiUpdate()
        {
            gameReadyPanel.SetActive(gameState == GameState.Ready);
            gamePanel.SetActive(gameState == GameState.Game);
            gameOverPanel.SetActive(gameState == GameState.Over);
        }

        private void Player_OnDeath()
        {
            gameState = GameState.Over;
            groundAnimator.enabled = false;
            PipeiineGenerator.pipeiineGeneratorInstance.StopCreate();
            PipeiineGenerator.pipeiineGeneratorInstance.Stop();
            UiUpdate();
            overScoreText.text = score.ToString();
            overBestText.text = best.ToString();
            PlayerPrefs.SetInt("BestScore", Mathf.Max(best, score));
        }

        private void OnClickStartButton()
        {
            if (gameState == GameState.Ready) gameState = GameState.Game;
            gameReadyPanel.SetActive(false);
            gamePanel.SetActive(true);
            PipeiineGenerator.pipeiineGeneratorInstance.StartCreate();
        }

        public void LoadScene()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(1);
        }

        public void ScorePlus(int num)
        {
            score += num;
        }
    }
}
