using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MessageLogSpawner : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private float lifetime;
    
    public async UniTask SpawnMessage(string text)
    {
        var go = Instantiate(prefab, transform);
        var ugui = go.GetComponent<TextMeshProUGUI>();
        await TextInterferences.AnimateText(text, x => ugui.SetText(x));
        await UniTask.Delay(TimeSpan.FromSeconds(lifetime));
        await ugui.DOFade(0, 0.3f).AsyncWaitForCompletion();
        Destroy(go);
    }
    
    private void Update()
    {
        if (Keyboard.current.xKey.wasPressedThisFrame)
        {
            SpawnMessage("Следующая цель будет быстрее");
        }
    }
}
