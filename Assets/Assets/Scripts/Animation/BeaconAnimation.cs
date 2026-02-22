using Assets.Scripts;
using Assets.Scripts.Narrative;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BeaconAnimation : MonoBehaviour
{
    public GameObject batteryRed;
    public GameObject batteryGreen;
    public GameObject energyPart;
    private int currentEnergy;
    private int pendingEnergy;

    public GameObject extractionPrefab;
    public PlayerTrigger waypoint;

    private async void Start()
    {
        currentEnergy = 0;
        pendingEnergy = 0;
        transform.position = new Vector3(0, 1000, 0);

        GameEvents.C.PLAYER_COLLECTS_ITEM.AddListener(labels => pendingEnergy += labels.type == "energy_jar" ? 1 : 0);
        await UniTask.WaitUntil(() => pendingEnergy == 3);

        var endPos = Player.Position + (Vector3)Random.insideUnitCircle.normalized * 15f;
        endPos.y = 0;
        transform.position = endPos;
        foreach (
            var x in Physics.OverlapSphere(
                transform.position,
                5,
                LayerMask.GetMask("Default"),
                QueryTriggerInteraction.Ignore
            )
        )
        {
            if (!x.transform.IsChildOf(transform))
            {
                Destroy(x.gameObject);
            }
        }

        transform.DOScale(0, 1f).SetEase(Ease.InOutExpo).From();
        transform.DOMoveY(3, 1f).From();
        batteryRed.GetComponent<Image>().DOFade(0, 2f).SetLoops(-1);

        TransferEnergy();

        await UniTask.WaitUntil(() => currentEnergy == 3);

        if (!Player.Current)
            return;

        batteryRed.SetActive(false);
        batteryGreen.SetActive(true);
        batteryGreen.GetComponent<Image>().DOFade(0.8f, 2f).SetLoops(-1);
        waypoint.gameObject.SetActive(true);
        waypoint.transform.parent = null;
        var instance = Instantiate(extractionPrefab);
        instance.GetComponent<CarrierExtraction>().waypoint = waypoint;
        instance.transform.position = new Vector3(0, 0, 500);
        await waypoint.AsyncWaitForEnter();
        transform.DOMoveY(-100, 1f);
        Destroy(gameObject, 0.8f);
    }

    private async UniTask TransferEnergy()
    {
        while (true)
        {
            if (!Player.Current)
                await UniTask.Yield();

            if (currentEnergy == 3)
                break;

            await UniTask.WaitUntil(() => pendingEnergy > 0);
            await UniTask.WaitUntil(
                () => Player.Current && Vector3.Distance(Player.Position, transform.position) < 20
            );
            pendingEnergy -= 1;
            energyPart.SetActive(true);
            energyPart.transform.position = Player.Position;
            await energyPart
                .transform
                .DOMove(transform.position, 0.7f)
                .SetEase(Ease.InOutQuad)
                .AsyncWaitForCompletion();
            energyPart.SetActive(false);
            currentEnergy += 1;
        }
    }
}