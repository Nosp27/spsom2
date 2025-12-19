using Cysharp.Threading.Tasks;
using UnityEngine;

public class WaitForObjectDisableInstruction : BaseStartupInstruction
{
    [SerializeField] private GameObject refObject;

    public override async UniTask Execute()
    {
        await UniTask.WaitUntil(() => !refObject.activeInHierarchy);
    }
}
