using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Stolen All Treasures", story: "All [tresures] have been stolen", category: "Conditions", id: "6fa09f121eeb05a00fd5354b4311df41")]
public partial class StolenAllTreasuresCondition : Condition
{
    [SerializeReference] public BlackboardVariable<List<bool>> Tresures;

    public override bool IsTrue()
    {
        int collected = 0;
        for (int i = 0; i < Tresures.Value.Count; i++)
            if (Tresures.Value[i]) collected++;

        if (collected == Tresures.Value.Count)
            { Debug.Log("Collected all " + collected + " treasures"); return true; }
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
