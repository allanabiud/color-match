using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigator : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string difficultySceneName = "DifficultySelect";
    [SerializeField] private string gameplaySceneName = "GameScene";

    public void LoadDifficultyScene()
    {
        LoadSceneByName(difficultySceneName);
    }

    public void LoadMainMenuScene()
    {
        LoadSceneByName(mainMenuSceneName);
    }

    public void LoadGameplayScene()
    {
        LoadSceneByName(gameplaySceneName);
    }

    public void LoadSceneByName(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("Scene name is empty. Assign a valid scene name in the inspector.", this);
            return;
        }

        SceneManager.LoadScene(sceneName);
    }
}
