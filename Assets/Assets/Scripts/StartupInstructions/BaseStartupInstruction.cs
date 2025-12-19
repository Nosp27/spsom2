using Cysharp.Threading.Tasks;
using UnityEngine;

public abstract class BaseStartupInstruction : MonoBehaviour
{
    public abstract UniTask Execute();
}
