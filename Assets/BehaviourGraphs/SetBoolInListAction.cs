using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetBoolInList", story: "Set [Bool] in [List] to [Value]", category: "Action", id: "0825f55e1c5cbbb9a889294e3b43e30d")]
public partial class SetBoolInListAction : Action
{
    [SerializeReference] public BlackboardVariable<int> Bool;
    [SerializeReference] public BlackboardVariable<List<bool>> List;
    [SerializeReference] public BlackboardVariable<bool> Value;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        List.Value[Bool.Value] = Value.Value;
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

