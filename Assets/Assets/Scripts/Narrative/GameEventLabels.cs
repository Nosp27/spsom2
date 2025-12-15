using System.Collections.Generic;
using UnityEngine;

public class GameEventLabels : MonoBehaviour
{
    [SerializeField] private string[] labelValues;
    public HashSet<string> labels;
    private static HashSet<string> sentinel = new HashSet<string>();

    private void Awake()
    {
        labels = new HashSet<string>(labelValues);
    }

    public static HashSet<string> CollectFrom(Component comp)
    {
        var gel = comp.GetComponent<GameEventLabels>();
        if (!gel)
            return sentinel;
        return gel.labels;
    }
}
