using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishPoint : MonoBehaviour
{
    [SerializeField] private string nextLevelName = "Level2";
    [SerializeField] private int levelToUnlock = 2; // Level number being unlocked

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Get currently unlocked level (default is 1)
            int reachedLevel = PlayerPrefs.GetInt("ReachedLevel", 1);

            // Update only if this unlocks a higher level
            if (levelToUnlock > reachedLevel)
            {
                PlayerPrefs.SetInt("ReachedLevel", levelToUnlock);
                PlayerPrefs.Save();
            }

            SceneManager.LoadScene(nextLevelName);
        }
    }
}