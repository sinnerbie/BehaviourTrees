using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Patrol", story: "[Agent] navigates to [current] [waypoint]", category: "Action", id: "a2d99939ff19c536499e7f7c278663b9")]
public partial class PatrolAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<int> Current;
    [SerializeReference] public BlackboardVariable<List<GameObject>> Waypoint;

    private NavMeshAgent _NMA;

    protected override Status OnStart()
    {
        _NMA = Agent.Value.GetComponent<NavMeshAgent>();
        _NMA.SetDestination(Waypoint.Value[Current.Value].transform.position);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Vector3.Distance(Agent.Value.transform.position, _NMA.destination) <= 0.5f)
        {
            Current.Value++;
            if (Current.Value >= Waypoint.Value.Count)
                Current.Value *= 0;
            _NMA.SetDestination(Waypoint.Value[Current.Value].transform.position);
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

