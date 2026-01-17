using System;
using Assets.Scripts;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ShockWavePush : MonoBehaviour
{
    private Rigidbody playerRb;
    public float threshold;
    public float accelleration;
    private ShipDetector det;

    private GameObject effect;

    private bool isPushing;

    async void Start()
    {
        await UniTask.WaitUntil(() => Player.Current);
        playerRb = Player.Current.GetComponent<Rigidbody>();
        det = GetComponent<ShipDetector>();

        effect = Resources.Load<GameObject>("Effects/ShockwavePush");
    }

    void FixedUpdate()
    {
        if (!playerRb || !det.HasViewOnTarget)
        {
            return;
        }

        if (!isPushing && Vector3.Distance(playerRb.transform.position, transform.position) < threshold)
        {
            Push();
        }
    }

    async void Push()
    {
        if (isPushing)
        {
            return;
        }

        var sm = playerRb.GetComponent<ShipMovement>();
        isPushing = true;
        sm.ToggleShipEngines(false);
        sm.enabled = false;

        var toPlayerDirection = playerRb.transform.position - transform.position;
        SpawnEffect(toPlayerDirection, 2f);
        playerRb.AddForce(toPlayerDirection.normalized * accelleration, ForceMode.VelocityChange);
        playerRb.angularVelocity = Vector3.up * accelleration / 2f;
        playerRb.linearDamping = 0.1f;
        await UniTask.Delay(TimeSpan.FromSeconds(0.4f));
        if (playerRb && sm)
        {
            playerRb.angularVelocity = Vector3.zero;
            playerRb.linearDamping = 0f;
            sm.enabled = true;
        }
        // sm.ToggleShipEngines(true);
        isPushing = false;
    }

    void SpawnEffect(Vector3 direction, float duration)
    {
        if (!effect)
        {
            return;
        }

        var effectInstance = Instantiate(
            effect,
            transform.position,
            Quaternion.LookRotation(direction, Vector3.up)
        );
        Destroy(effectInstance, duration);
    }
}