using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelectManager : MonoBehaviour
{
    [Header("Level Buttons in Order")]
    [SerializeField] private Button[] levelButtons;

    [Header("Exact Scene Names in Order (Match your Assets/Scenes folder)")]
    [SerializeField] private string[] levelSceneNames = { "Level1", "climb2sky_level2", "Climb2sky level3" };

    private void Start()
    {
        UpdateLevelButtons();
    }

    public void UpdateLevelButtons()
    {
        int reachedLevel = PlayerPrefs.GetInt("ReachedLevel", 1);

        if (levelButtons == null || levelButtons.Length == 0)
        {
            Debug.LogError("LevelSelectManager: No level buttons assigned!");
            return;
        }

        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (levelButtons[i] == null) continue;

            int levelIndex = i + 1;
            bool isUnlocked = levelIndex <= reachedLevel;

            levelButtons[i].interactable = isUnlocked;
            levelButtons[i].onClick.RemoveAllListeners();

            if (isUnlocked && i < levelSceneNames.Length)
            {
                string targetScene = levelSceneNames[i];
                levelButtons[i].onClick.AddListener(() => SceneManager.LoadScene(targetScene));
            }
        }
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey("ReachedLevel");
        PlayerPrefs.Save();
        UpdateLevelButtons();
    }
}