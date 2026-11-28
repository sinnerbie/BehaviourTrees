using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsAlarmTriggered", story: "Is [Alarm] Triggered", category: "Conditions", id: "c2f532b092502ccaa7347c10407900b7")]
public partial class IsAlarmTriggeredCondition : Condition
{
    [SerializeReference] public BlackboardVariable<Alarm> Alarm;

    public override bool IsTrue()
    {
        if (Alarm.Value.isAlarmTriggered) Debug.Log("Oh no! The alarm is going off!");
        return Alarm.Value.isAlarmTriggered;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
