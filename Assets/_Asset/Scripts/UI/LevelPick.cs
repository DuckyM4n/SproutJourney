using System.Collections;
using System.Collections.Generic;
using System.Xml;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPick : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI text;
    private int levelIndex = 0;

    private void Start()
    {
        string textValue = text.text;

        if (int.TryParse(textValue, out levelIndex))
        {
            Debug.Log("Int value: " + levelIndex);
        }
        else
        {
            Debug.LogWarning("Can't convert: " + textValue);
        }
    }
    public void PickLevel()
    {
        SceneManager.LoadScene(levelIndex);
    }
}
