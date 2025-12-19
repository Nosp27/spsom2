using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Unity.Behavior;
using UnityEngine;

public class SpawnShipInstruction : BaseStartupInstruction
{
    public GameObject prefab;

    public Transform location;
    public List<GameObject> PatrolPath;

    public override async UniTask Execute()
    {
        var enemy = Instantiate(prefab, location.position, location.rotation);
        enemy.name = $"(enemy) {enemy.name}";

        if (PatrolPath != null && PatrolPath.Count > 1)
        {
            var behaviour = enemy.GetComponent<BehaviorGraphAgent>();
            BlackboardVariable<List<GameObject>> patrolPointsVar;
            if (behaviour && behaviour.GetVariable("PatrolPoints", out patrolPointsVar))
            {
                patrolPointsVar.Value = PatrolPath;
            }
            else
            {
                Debug.LogError("FAILED TO ASSIGN PATROL");
            }
        }
        await UniTask.Yield();
    }
}
