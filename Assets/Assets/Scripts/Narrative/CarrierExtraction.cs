using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarrierExtraction : MonoBehaviour
{
    public GameObject arriveEffect;
    public GameObject dockEffect;
    public GameObject flyAwayEffect;
    [SerializeField] private Transform[] dockPoints;
    [SerializeField] private PlayerTrigger waypoint;

    private InputAction useKey;

    private async void Start()
    {
        await ExtractionFlow();
    }

    private async UniTask ExtractionFlow()
    {
        await waypoint.AsyncWaitForEnter();
        arriveEffect.SetActive(true);
        await Arrive();
        await StopPlayer();
        await MovePlayerToDockPoints();
        DestroyObjectsAfterDockDone();
        FlyAway();
        await UniTask.Delay(TimeSpan.FromSeconds(1f));
        LevelController.SuccessfulExtraction();
    }

    private async UniTask Arrive()
    {
        var arrivePoint = LevelController.player.transform;
        transform.position = arrivePoint.position - arrivePoint.forward * 100;
        transform.LookAt(arrivePoint.position);
        await transform.DOMove(arrivePoint.position, 1f).SetEase(Ease.OutExpo).AsyncWaitForCompletion();
    }

    private async UniTask StopPlayer()
    {
        var player = LevelController.player;
        if (!player)
        {
            return;
        }

        player.GetComponent<ShipMovement>().enabled = false;
        player.GetComponentsInChildren<Collider>().Select(x => x.enabled = false).ToArray();

        var rb = player.GetComponent<Rigidbody>();
        rb.linearDamping = 15f;
        await UniTask.WaitUntil(() => rb.linearVelocity.magnitude < 0.05f);
        rb.linearVelocity = Vector3.zero;
    }

    private async UniTask MovePlayerToDockPoints()
    {
        var player = LevelController.player;
        if (!player)
        {
            return;
        }
        
        foreach (var point in dockPoints)
        {
            if (!player)
                return;

            await player.transform.DOLookAt(point.position, 0.3f).AsyncWaitForCompletion();
            await player.transform.DOMove(point.position, 1f).AsyncWaitForCompletion();
        }
    }

    private void DestroyObjectsAfterDockDone()
    {
        FindFirstObjectByType<VisibilityField>().enabled = false;
        Destroy(LevelController.player);
    }

    private async UniTask FlyAway()
    {
        if (flyAwayEffect)
        {
            flyAwayEffect.SetActive(true);
        }
        await transform.DOMove(Vector3.down * 30, 2).SetEase(Ease.InOutQuint).AsyncWaitForCompletion();
        await transform.DOMove(transform.forward * 500, 6).AsyncWaitForCompletion();
    }
}