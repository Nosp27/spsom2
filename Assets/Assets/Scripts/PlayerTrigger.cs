using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class PlayerTrigger : MonoBehaviour
{
    public UnityEvent<Collider> onEnter { get; private set; }
    public UnityEvent<Collider> onExit { get; private set; }
    public bool Entered { get; private set; }

    private LayerMask playerLayerMask;

    public async UniTask AsyncWaitForEnter()
    {
        await UniTask.WaitUntil(() => Entered);
    }
    
    private void Awake()
    {
        playerLayerMask = LayerMask.GetMask("Player");
        onEnter = new UnityEvent<Collider>();
        onExit = new UnityEvent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other))
        {
            return;
        }
        Entered = true;
        print($"{other.name} in {name}");
        onEnter.Invoke(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsPlayer(other))
        {
            return;
        }
        Entered = false;
        onExit.Invoke(other);
    }

    private bool IsPlayer(Collider col)
    {
        return U.FitsMask(col.gameObject, playerLayerMask);
    }
}
