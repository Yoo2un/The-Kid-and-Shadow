using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] GameObject gameOverPanel;
    [SerializeField] TMP_Text roomText;
    [SerializeField] RoomManager roomManager;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;              // 다시 시작할 때 시간 되살리기
        gameOverPanel.SetActive(false);   // 처음엔 숨기기
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        roomText.text = $"{roomManager.Room}번 방에서 잡혔다!";
        gameOverPanel.SetActive(true);
    }

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);   // 씬 다시 열기
    }
}