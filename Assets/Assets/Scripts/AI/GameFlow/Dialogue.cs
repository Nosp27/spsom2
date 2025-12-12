using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Serialization;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Dialogue",
    description: "Stop game and print Dialogue. Resume after dialogue finished",
    category: "Action/GameFlow",
    id: "9D63A930-6E53-47F2-8D92-F4D3CED9663F")]
public class Dialogue : Action
{
    [SerializeReference] public BlackboardVariable<DialogueData> Texts;
    private InputAction clickAction;
    private float frameStartTime;
    private bool firstFrameSpawned;

    private int currentTextIdx;
    
    protected override Status OnStart()
    {
        currentTextIdx = 0;
        firstFrameSpawned = false;
        clickAction = InputSystem.actions.FindAction("Click");
        var lc = GameObject.FindAnyObjectByType<LevelController>();
        lc.SetDialogueMode(true);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!firstFrameSpawned || (clickAction.WasPerformedThisFrame() && Time.unscaledTime - frameStartTime > 1f))
        {
            firstFrameSpawned = true;
            if (currentTextIdx >= Texts.Value.TextFrames.Count)
            {
                return Status.Success;
            }
            
            frameStartTime = Time.unscaledTime;
            UIController.TypeDialogue(Texts.Value.TextFrames[currentTextIdx]);
            currentTextIdx++;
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