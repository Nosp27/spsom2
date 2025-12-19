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
    public Transform arrivePoint;
    [SerializeField] private Transform[] dockPoints;
    [SerializeField] private PlayerTrigger waypoint;
    [SerializeField] private PlayerTrigger extractionTrigger;

    private InputAction useKey;

    private async void Start()
    {
        useKey = InputSystem.actions.FindAction("Use");
        extractionTrigger.onEnter.AddListener(_ => UIController.HighlightFKey(true));
        extractionTrigger.onExit.AddListener(_ => UIController.HighlightFKey(false));
        await ExtractionFlow();
    }

    private async UniTask ExtractionFlow()
    {
        await waypoint.AsyncWaitForEnter();
        arriveEffect.SetActive(true);
        await Arrive();
        await UniTask.WaitUntil(() => extractionTrigger.Entered && useKey.WasPressedThisFrame());
        UIController.HighlightFKey(false);
        Destroy(dockEffect);
        await MovePlayerToDockPoints();
        DestroyObjectsAfterDockDone();
        FlyAway();
        await UniTask.Delay(TimeSpan.FromSeconds(1f));
        LevelController.SuccessfulExtraction();
    }

    private async UniTask Arrive()
    {
        transform.position = arrivePoint.position - arrivePoint.forward * 100;
        transform.LookAt(arrivePoint.position);
        await transform.DOMove(arrivePoint.position, 1f).SetEase(Ease.OutExpo).AsyncWaitForCompletion();
    }

    private async UniTask MovePlayerToDockPoints()
    {
        var player = LevelController.player;
        if (!player)
        {
            return;
        }

        player.GetComponent<ShipMovement>().enabled = false;
        player.GetComponentsInChildren<Collider>().Select(x => x.enabled = false).ToArray();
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
        await transform.DOMove(transform.forward * 500, 6).SetEase(Ease.InOutQuint).AsyncWaitForCompletion();
    }
}