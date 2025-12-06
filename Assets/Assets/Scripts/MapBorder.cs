using System;
using UnityEngine;

public class MapBorder : MonoBehaviour
{
    
    private void Start()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.transform.IsChildOf(LevelController.player.transform))
        {
            LevelController.Gameover();
        }
    }
}
