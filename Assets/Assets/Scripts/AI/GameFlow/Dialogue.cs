using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.InputSystem;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Dialogue",
    description: "Stop game and print Dialogue. Resume after dialogue finished",
    category: "Action/GameFlow",
    id: "9D63A930-6E53-47F2-8D92-F4D3CED9663F")]
public class Dialogue : Action
{
    [SerializeReference] public BlackboardVariable<String> Text;
    private InputAction clickAction;
    private float startTime;
    
    protected override Status OnStart()
    {
        startTime = Time.unscaledTime;
        clickAction = InputSystem.actions.FindAction("Click");
        var lc = GameObject.FindAnyObjectByType<LevelController>();
        lc.SetDialogueMode(true);
        UIController.TypeDialogue(Text.Value);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (clickAction.WasPerformedThisFrame() && Time.unscaledTime - startTime > 1f)
        {
            return Status.Success;
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
        var lc = GameObject.FindAnyObjectByType<LevelController>();
        if (lc)
        {
            lc.SetDialogueMode(false);
        }
    }
}