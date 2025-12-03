using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Panels")]
    public GameObject startPanel;
    public GameObject onWinPanel;

    private int piecesPlaced = 0;
    public int totalPieces;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }
    void Start()
    {
        ShowStartPanel();
    }
    public void PiecePlaced()
    {
        piecesPlaced++;
        if (piecesPlaced >= totalPieces)
        {
            ShowVictoryPanel();
        }
    }
    public void ShowStartPanel()
    {
        startPanel.SetActive(true);
        onWinPanel.SetActive(false);
        piecesPlaced = 0;
    }
    public void StartGame()
    {
        startPanel.SetActive(false);
        onWinPanel.SetActive(false);
        piecesPlaced = 0;
    }
    public void ShowVictoryPanel()
    {
        onWinPanel.SetActive(true);
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void QuitGame()
    {
        Debug.Log("Ha salido del programa");
        Application.Quit();
    }
}