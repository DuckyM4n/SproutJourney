using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject StartBtn;
    public GameObject LevelPicker;
    public GameObject EndGame;
    public TextMeshProUGUI text;

    private void Start()
    {
        if(GameManager.Instance != null)
        {
            Debug.Log("Get event");
            GameManager.Instance.EndGameContent += ShowEndGame;
            GameManager.Instance.UpdateText += UpdateText;
            UpdateText();
        }    
    }
    public void StartGame()
    {
        StartBtn.SetActive(false);
        LevelPicker.SetActive(true);
    }

    public void UpdateText()
    {
        text.text = "Seed: " + GameManager.Instance.GetTotalItems().ToString();
    }    
    public void ShowEndGame()
    {
        Debug.Log("show end game");
        EndGame.SetActive(true);
    }

    public void LoadNextLevel()
    {
        Debug.Log("Next Level coming");
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("No more levels! Back to menu.");
            SceneManager.LoadScene(0);
        }
    }

    public void ReloadLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }    
    private void OnDestroy()
    {
        if(GameManager.Instance != null)
        {
            GameManager.Instance.EndGameContent -= ShowEndGame;
            GameManager.Instance.UpdateText -= UpdateText;
        }    
    }
}
