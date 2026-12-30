using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CakePuzzleGame : MonoBehaviour
{
    public static CakePuzzleGame Instance;

    [Header("Gameplay")]
    public int movesLeft = 10;
    public int score = 0;
    public int targetScore = 500;

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text movesText;
    public Button rewardMoveButton;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateUI();
        if (rewardMoveButton != null)
            rewardMoveButton.onClick.AddListener(() => CakeAdsManager.Instance?.ShowRewardedAd());
    }

    public void OnCakeMatch(int cakePoints)
    {
        if (movesLeft <= 0) return;

        score += cakePoints;
        movesLeft--;
        UpdateUI();

        if (score >= targetScore)
        {
            targetScore += 500;
            movesLeft += 6;
            CakeAdsManager.Instance?.ShowInterstitialAd();
            UpdateUI();
        }
    }

    public void GrantRewardMoves(int extraMoves)
    {
        movesLeft += extraMoves;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null) scoreText.text = $"Score: {score}";
        if (movesText != null) movesText.text = $"Moves: {movesLeft}";
    }
}
