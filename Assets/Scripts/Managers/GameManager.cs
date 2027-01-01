using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    const string BestKey = "BestRoom";
    static bool skipStart;   // 다시 하기를 누르면 시작 화면 건너뛰기

    [SerializeField] GameObject startPanel;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] TMP_Text bestText;
    [SerializeField] TMP_Text roomText;
    [SerializeField] RoomManager roomManager;
    [SerializeField] TMP_Text gameOverBestText;

    void Awake()
    {
        Instance = this;
        gameOverPanel.SetActive(false);
        startPanel.SetActive(!skipStart);
        Time.timeScale = skipStart ? 1f : 0f;

        int best = PlayerPrefs.GetInt(BestKey, 0);
        bestText.text = best == 0 ? "아직 기록이 없어" : $"최고 기록 {best}번 방";
    }

    public void StartGame()
    {
        startPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        Time.timeScale = 0f;

        int best = Mathf.Max(roomManager.Room, PlayerPrefs.GetInt(BestKey, 0));
        PlayerPrefs.SetInt(BestKey, best);
        PlayerPrefs.Save();

        roomText.text = $"{roomManager.Room}번 방에서 잡혔다!";
        gameOverBestText.text = $"최고 기록 {best}번 방";
        gameOverPanel.SetActive(true);
    }

    public void Retry()
    {
        skipStart = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}