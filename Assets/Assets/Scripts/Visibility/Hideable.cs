using System;
using UnityEngine;

public class Hideable : MonoBehaviour
{
    private MeshRenderer[] renderers;
    void Start()
    {
        LevelController.C.player.GetComponent<VisibilityController>().hidables.Add(this);
        renderers = GetComponentsInChildren<MeshRenderer>();
    }

    private void OnDestroy()
    {
        LevelController.C.player.GetComponent<VisibilityController>().hidables.Remove(this);
    }

    public void SetVisible(bool visibility)
    {
        foreach (var mr in renderers)
        {
            mr.enabled = visibility;
        }
    }
}
