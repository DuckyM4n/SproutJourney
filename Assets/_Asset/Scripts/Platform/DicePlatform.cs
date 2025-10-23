using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DicePlatform : MonoBehaviour
{
    public int currentValue = 3;
    public GameObject[] dots;
    private bool playerOnPlatform = false;
    private void Start()
    {
        DeactiveTrap();
        UpdateDiceFace();
    }

    protected void UpdateDiceFace()
    {

        switch (currentValue)
        {
            case 1:
                dots[3].SetActive(true);
                break;
            case 2:
                dots[0].SetActive(true);
                dots[6].SetActive(true);
                break;
            case 3:
                dots[3].SetActive(true);
                dots[0].SetActive(true);
                dots[6].SetActive(true);
                break;
            case 4:
                dots[0].SetActive(true);
                dots[2].SetActive(true);
                dots[6].SetActive(true);
                dots[4].SetActive(true);
                break;
            case 5:
                dots[0].SetActive(true);
                dots[6].SetActive(true);
                dots[2].SetActive(true);
                dots[3].SetActive(true);
                dots[4].SetActive(true);
                break;
            case 6:
                dots[1].SetActive(true);
                dots[2].SetActive(true);
                dots[0].SetActive(true);
                dots[4].SetActive(true);
                dots[5].SetActive(true);
                dots[6].SetActive(true);
                break;
        }
    }

    public virtual void ActiveRule()
    {
        return;
    }    
    protected void DeactiveTrap()
    {
        foreach (var d in dots)
            d.SetActive(false);
    }    
    protected virtual void DestroyPlatform()
        { return; }
    public bool GetPlayerOnPlatform() => playerOnPlatform;
    public bool SetPlayerOnPlatform(bool value) => playerOnPlatform = value;
}
