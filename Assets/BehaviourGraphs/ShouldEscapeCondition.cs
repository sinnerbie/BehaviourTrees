using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "shouldEscape", story: "[Alarm] is triggered", category: "Conditions", id: "ea601f6071ba5721b1f4374cdaa603d2")]
public partial class ShouldEscapeCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Alarm;

    public override bool IsTrue()
    {
        return Alarm.Value.GetComponent<Alarm>().isAlarmTriggered;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
