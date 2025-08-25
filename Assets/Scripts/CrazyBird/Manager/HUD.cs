using UnityEngine;
using UnityEngine.UI;
using TMPro;
using FlyBird;

namespace CrazyBird 
{
    public class HUD : MonoSingleton<HUD>
    {
        private Button startButton;
        private Button restartButton;
        private TextMeshProUGUI scoreTexe;
        private TextMeshProUGUI overScoreText;
        private TextMeshProUGUI overBestText;
        private Slider playerHealthSlider;

        private Animator groundAnimator;
        private GameObject gameReadyPanel;
        private GameObject gamePanel;
        private GameObject gameOverPanel;


        protected override void OnStart()
        {
            groundAnimator = GameObject.Find("ground").GetComponent<Animator>();
            startButton = GameObject.Find("GameReadyPanel/StartButton").GetComponent<Button>();
            restartButton = GameObject.Find("GameOverPanel/RestartButton").GetComponent<Button>();
            scoreTexe = GameObject.Find("GamePanel/Score Text").GetComponent<TextMeshProUGUI>();
            overScoreText = GameObject.Find("GameOverPanel/Score/Score Text").GetComponent<TextMeshProUGUI>();
            overBestText = GameObject.Find("GameOverPanel/Best/Best Text").GetComponent<TextMeshProUGUI>();
            playerHealthSlider = GameObject.Find("GamePanel/PlayerHealthSlider").GetComponent<Slider>();
            gameReadyPanel = GameObject.Find("GameReadyPanel");
            gamePanel = GameObject.Find("GamePanel");
            gameOverPanel = GameObject.Find("GameOverPanel");

            scoreTexe.text = GameManager.Instance.Score.ToString();
            overScoreText.text = "0";
            overBestText.text = GameManager.Instance.Best.ToString();

            playerHealthSlider.maxValue = GameManager.Instance.player.maxHealth;
            playerHealthSlider.value = GameManager.Instance.player.Health;

            startButton.onClick.AddListener(OnClickStartButton);
            restartButton.onClick.AddListener(GameManager.Instance.LoadScene);

            UiUpdate();
        }
        private void Update()
        {
            GameUi();
        }

        private void GameUi() 
        {
            if (GameManager.Instance.gameState == GameManager.GameState.Game)
            {
                scoreTexe.text = GameManager.Instance.Score.ToString();
            }

            playerHealthSlider.value = Mathf.Lerp(playerHealthSlider.value, GameManager.Instance.player.Health,0.2f);
        }

        private void UiUpdate()
        {
            gameReadyPanel.SetActive(GameManager.Instance.gameState == GameManager.GameState.Ready);
            gamePanel.SetActive(GameManager.Instance.gameState == GameManager.GameState.Game);
            gameOverPanel.SetActive(GameManager.Instance.gameState == GameManager.GameState.Over);
        }

        public void GameOverUI() 
        {
            groundAnimator.enabled = false;
            UiUpdate();
            overScoreText.text = GameManager.Instance.Score.ToString();
            overBestText.text = GameManager.Instance.Best.ToString();
        }

        private void OnClickStartButton()
        {
            GameManager.Instance.GameStart();
            gameReadyPanel.SetActive(false);
            gamePanel.SetActive(true);
        }
    }
}