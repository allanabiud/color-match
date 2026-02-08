using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class DifficultySliderUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider difficultySlider;
    [SerializeField] private TMP_Text difficultyText;
    [SerializeField] private Image fillImage;

    [Header("Colors")]
    [SerializeField] private Color easyColor = Color.green;
    [SerializeField] private Color mediumColor = new Color(1f, 0.55f, 0f);
    [SerializeField] private Color hardColor = Color.red;

    [Header("Scene")]
    [SerializeField] private string gameplaySceneName = "GameScene";

    private void OnEnable()
    {
        if (difficultySlider != null)
        {
            difficultySlider.wholeNumbers = true;
            difficultySlider.onValueChanged.AddListener(HandleSliderChanged);
            HandleSliderChanged(difficultySlider.value);
        }
    }

    private void OnDisable()
    {
        if (difficultySlider != null)
        {
            difficultySlider.onValueChanged.RemoveListener(HandleSliderChanged);
        }
    }

    private void HandleSliderChanged(float value)
    {
        AiDifficulty difficulty = GetDifficultyFromValue(value);
        UpdateUI(GetDifficultyLabel(difficulty), GetDifficultyColor(difficulty));
    }

    public void StartGame()
    {
        AiDifficulty difficulty = GetDifficultyFromValue(difficultySlider != null ? difficultySlider.value : 1f);
        GameSettings.SetDifficulty(difficulty);

        if (string.IsNullOrWhiteSpace(gameplaySceneName))
        {
            Debug.LogError("Gameplay scene name is empty. Assign a valid scene name in the inspector.", this);
            return;
        }

        SceneManager.LoadScene(gameplaySceneName);
    }

    private void UpdateUI(string label, Color color)
    {
        if (difficultyText != null)
        {
            difficultyText.text = label;
        }

        if (fillImage != null)
        {
            fillImage.color = color;
        }
    }

    private AiDifficulty GetDifficultyFromValue(float value)
    {
        int step = Mathf.RoundToInt(value);
        switch (step)
        {
            case 0:
                return AiDifficulty.Easy;
            case 2:
                return AiDifficulty.Hard;
            default:
                return AiDifficulty.Medium;
        }
    }

    private string GetDifficultyLabel(AiDifficulty difficulty)
    {
        switch (difficulty)
        {
            case AiDifficulty.Easy:
                return "Easy";
            case AiDifficulty.Hard:
                return "Hard";
            default:
                return "Medium";
        }
    }

    private Color GetDifficultyColor(AiDifficulty difficulty)
    {
        switch (difficulty)
        {
            case AiDifficulty.Easy:
                return easyColor;
            case AiDifficulty.Hard:
                return hardColor;
            default:
                return mediumColor;
        }
    }
}
