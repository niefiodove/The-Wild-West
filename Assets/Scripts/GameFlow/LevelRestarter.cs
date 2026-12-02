using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelRestarter : MonoBehaviour
{
    private const float NormalTimeScale = 1f;
    private const float DefaultFixedDeltaTime = 0.02f;

    public void RestartLevel()
    {
        Time.timeScale = NormalTimeScale;
        Time.fixedDeltaTime = DefaultFixedDeltaTime;

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }
}