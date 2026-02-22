using Assets.Scripts;
using Assets.Scripts.Configuration;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class RaidManager : MonoBehaviour
{
    private void Update()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            RaidNewShip("ship_enemy", Player.Current.transform, 5);
        }
    }

    private static GameObject Ship(string s)
    {
        return ConfigOpts.LoadConf<ShipConf>(s).Build(enableAI:false);
    }

    public void RaidNewShip(string raiderConfPath, Transform target, int n)
    {
        Vector3 randomDirection = Random.insideUnitCircle.normalized;
        randomDirection = new Vector3(randomDirection.x, 0, randomDirection.y);
        var distance = 120;
        var spawnPoint = target.position + randomDirection * distance;
        var rot = Quaternion.LookRotation(-randomDirection, Vector3.up);

        var padding = Vector3.Cross(randomDirection, Vector3.up) * 7;
        var paddingI = padding;
        for (int i = 0; i < n; i++)
        {
            var raiderPrefab = Ship(raiderConfPath);
            var obj = Instantiate(raiderPrefab, spawnPoint, rot);
            obj.GetComponent<ShipMovement>().SetTarget(spawnPoint - randomDirection * distance * 2.5f);
            
            if (i % 2 == 0 && i > 0)
            {
                paddingI += padding;
            }
            
            spawnPoint += new Vector3(padding.x, 0, padding.y);
            paddingI *= -1;
        }
        
    }
}
