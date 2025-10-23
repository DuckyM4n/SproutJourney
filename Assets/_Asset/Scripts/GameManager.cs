using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public UnityAction EndGameContent;
    public UnityAction UpdateText;

    [SerializeField]
    private int totalItems = 10;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        //DontDestroyOnLoad(gameObject);
    }

    public void CollectItem()
    {
        totalItems--;
        UpdateText.Invoke();
        Debug.Log("Collected");
        CheckWin();
    }    

    void CheckWin()
    {
        Debug.Log("check win");
        if(totalItems == 0)
        {
            Debug.Log("Win");
            EndGameContent.Invoke();
        }    
    }

    public int GetTotalItems() => totalItems;

/*    private void LoadNextLevel()
    {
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
    }*/
}
