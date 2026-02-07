using System;
using Assets.Scripts;
using Assets.Scripts.Narrative;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarrierExtraction : MonoBehaviour
{
    public GameObject arriveEffect;
    public GameObject flyAwayEffect;
    [SerializeField] private Transform[] dockPoints;
    public PlayerTrigger waypoint;

    private InputAction useKey;

    private async void Start()
    {
        await ExtractionFlow();
    }

    private async UniTask ExtractionFlow()
    {
        await UniTask.WaitUntil(() => waypoint);
        await waypoint.AsyncWaitForEnter();
        arriveEffect.SetActive(true);
        await Arrive();
        await MovePlayerToDockPoints();
        DestroyObjectsAfterDockDone();
        FlyAway();
        GameEvents.C.EXTRACTION.Invoke();
        await UniTask.Delay(TimeSpan.FromSeconds(1f));
    }

    private async UniTask Arrive()
    {
        var startPoint = Player.Position - Player.Current.transform.forward * 100;
        var endPoint = Player.Position + Player.Current.transform.forward * 20;
        transform.position = startPoint;
        transform.LookAt(endPoint);
        await transform.DOMove(endPoint, 1f).SetEase(Ease.OutQuint).AsyncWaitForCompletion();
    }

    private async UniTask MovePlayerToDockPoints()
    {
        var player = Player.Current;
        if (!player)
        {
            return;
        }

        var rb = player.GetComponent<Rigidbody>();
        player.GetComponent<ShipMovement>().ToggleShipEngines(false);
        rb.linearVelocity = Vector3.zero;
        var point = dockPoints[^1];
        player.transform.DOLookAt(point.position, 0.3f).AsyncWaitForCompletion();
        await player.transform.DOMove(point.position, 1f).AsyncWaitForCompletion();
    }

    private void DestroyObjectsAfterDockDone()
    {
        FindFirstObjectByType<VisibilityField>().enabled = false;
        Destroy(Player.Current);
    }

    private async UniTask FlyAway()
    {
        if (flyAwayEffect)
        {
            flyAwayEffect.SetActive(true);
        }

        await transform.DOMove(transform.position + Vector3.down * 30, 0.7f).SetEase(Ease.Linear).AsyncWaitForCompletion();
        await transform.DOMove(transform.position + transform.forward * 500, 6).SetEase(Ease.OutCirc).AsyncWaitForPosition(0.4f);
    }
}