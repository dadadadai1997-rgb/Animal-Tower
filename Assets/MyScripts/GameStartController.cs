using UnityEngine;
using UnityEngine.SceneManagement; // Restart用

public class GameStartController : MonoBehaviour
{
    public GameObject floor;
    public MonoBehaviour cubeSpawnerScript;
    public GameObject startCanvas;
    public GameObject failedCanvas; // 追加！

    public void StartGame()
    {
        floor.SetActive(true);
        if (cubeSpawnerScript != null)
            cubeSpawnerScript.enabled = true;
        startCanvas.SetActive(false);
        failedCanvas.SetActive(false); // 失敗画面も消しておく
    }

    public void FailGame()
    {
        floor.SetActive(false);
        if (cubeSpawnerScript != null)
            cubeSpawnerScript.enabled = false;
        failedCanvas.SetActive(true); // 失敗画面を出す
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // シーンをリロード
    }
}
