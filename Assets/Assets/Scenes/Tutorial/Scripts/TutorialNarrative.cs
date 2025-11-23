using System.Collections;
using UnityEngine;

public class TutorialNarrative : MonoBehaviour
{
    private LevelController lc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    IEnumerator Start()
    {
        lc = FindAnyObjectByType<LevelController>();
        lc.SpawnPlayerShip(false);
        yield return null;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
