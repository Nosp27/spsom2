using UnityEngine;

public class DropLoot : MonoBehaviour
{
    public GameObject lootPrefab;

    private void Start()
    {
        var damageable = GetComponent<Damageable>();
        if (!damageable)
        {
            return;
        }
        damageable.onKilled.AddListener(SpawnLoot);
    }

    private void SpawnLoot()
    {
        if (lootPrefab)
        {
            Instantiate(lootPrefab, transform.position, Quaternion.identity);
        }
        else
        {
            Debug.LogWarning($"No loot prefab for {gameObject.name}");
        }
    }
}
