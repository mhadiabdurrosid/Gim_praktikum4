using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [Header("Panel UI")]
    public GameObject menuPanel;
    public GameObject infoPanel;

    void Start()
    {
        // Default tampilan
        if (menuPanel != null) menuPanel.SetActive(true);
        if (infoPanel != null) infoPanel.SetActive(false);
    }

    // Tombol START (pindah scene)
    public void StartButton(string sceneName)
    {
        SceneManager.LoadScene("Game");
    }

    // Tombol INFO
    public void InfoButton()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (infoPanel != null) infoPanel.SetActive(true);
    }

    // Tombol BACK
    public void BackButton()
    {
        if (menuPanel != null) menuPanel.SetActive(true);
        if (infoPanel != null) infoPanel.SetActive(false);
    }

    // Tombol EXIT
    public void QuitButton()
    {
        Debug.Log("Keluar dari game...");
        Application.Quit();
    }
}