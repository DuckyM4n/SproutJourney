using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckingPlayer : MonoBehaviour
{
    public DicePlatform plat;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player") && !plat.GetPlayerOnPlatform())
        {
            plat.SetPlayerOnPlatform(true);
            Debug.Log("Player In");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && plat.GetPlayerOnPlatform())
        {
            plat.SetPlayerOnPlatform(false);
            Debug.Log("Player Out");
            plat.ActiveRule();
        }
    }
}
