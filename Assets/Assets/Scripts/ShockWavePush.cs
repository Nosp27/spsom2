using System;
using Assets.Scripts;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;

public class ShockWavePush : MonoBehaviour
{
    private Rigidbody playerRb;
    public float threshold;
    [FormerlySerializedAs("impulse")] public float accelleration;
    private ShipDetector det;

    private bool isPushing;
    
    async void Start()
    {
        await UniTask.WaitUntil(() => Player.Current);
        playerRb = Player.Current.GetComponent<Rigidbody>();
        det = GetComponent<ShipDetector>();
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
        
        playerRb.AddForce((playerRb.transform.position - transform.position).normalized * accelleration, ForceMode.VelocityChange);
        playerRb.angularVelocity = Vector3.up * accelleration / 2f;
        playerRb.linearDamping = 0.1f;
        await UniTask.Delay(TimeSpan.FromSeconds(0.4f));
        playerRb.linearDamping = 0f;
        
        sm.enabled = true;
        // sm.ToggleShipEngines(true);
        isPushing = false;
    }
}
