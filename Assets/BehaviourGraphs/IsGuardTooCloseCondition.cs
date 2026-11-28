using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsGuardTooClose", story: "[Agent1] is within [distance] of [Agent2]", category: "Conditions", id: "d43f3a89551718d105bb38e4bb9810db")]
public partial class IsGuardTooCloseCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent1;
    [SerializeReference] public BlackboardVariable<float> Distance;
    [SerializeReference] public BlackboardVariable<GameObject> Agent2;

    public override bool IsTrue()
    {
        float dis = Vector3.Distance(Agent1.Value.transform.position, Agent2.Value.transform.position);
        if (dis <= Distance.Value)
            { Debug.Log("Guard is within " + dis + "m of me"); return true; }
        else
            return false;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
