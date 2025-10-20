using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gamemanager : MonoBehaviour
{
    public static Gamemanager Instance;
    public GameObject gameOverPanel; // Reference to the Game Over panel
    public GameObject winPanel; // Reference to the Win panel
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
    }
    
    public void RestartGame()
    {
        // Reload the current scene to restart the game
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    
    public void ShowGameOverPanel()
    {
        gameOverPanel.SetActive(true);
    }
    
    public void ShowWinPanel()
    {
        winPanel.SetActive(true);
        Invoke(nameof(SceneChange), 2f); // Change scene after 2 seconds
    }
    
    private void SceneChange()
    {
        // Load the next scene or main menu
        UnityEngine.SceneManagement.SceneManager.LoadScene("Cookie Clicker"); // Replace with your main menu scene name
    }
}
