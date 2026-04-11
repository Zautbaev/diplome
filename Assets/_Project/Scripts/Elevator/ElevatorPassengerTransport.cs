using System.Collections.Generic;
using UnityEngine;

public class ElevatorPassengerTransport : MonoBehaviour
{
    [SerializeField] private Transform elevatorRoot;
    [SerializeField] private Collider triggerVolume;

    private readonly HashSet<CharacterController> passengers = new HashSet<CharacterController>();
    private Vector3 lastRootPosition;

    private void Awake()
    {
        if (elevatorRoot == null)
        {
            elevatorRoot = transform;
        }

        if (triggerVolume == null)
        {
            triggerVolume = GetComponent<Collider>();
        }

        lastRootPosition = elevatorRoot.position;
    }

    private void LateUpdate()
    {
        RefreshPassengersInVolume();

        var delta = elevatorRoot.position - lastRootPosition;
        if (delta.sqrMagnitude > 0f)
        {
            MovePassengers(delta);
        }

        lastRootPosition = elevatorRoot.position;
    }

    public void ApplyInstantDelta(Vector3 delta)
    {
        // Do not refresh here: during teleport the trigger is already at the destination,
        // while passengers are still at the source position.
        TeleportPassengers(delta);
        lastRootPosition = elevatorRoot.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        var cc = other.GetComponentInParent<CharacterController>();
        if (cc != null)
        {
            passengers.Add(cc);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var cc = other.GetComponentInParent<CharacterController>();
        if (cc != null)
        {
            passengers.Remove(cc);
        }
    }

    private void MovePassengers(Vector3 delta)
    {
        foreach (var passenger in passengers)
        {
            if (passenger != null && passenger.enabled)
            {
                passenger.Move(delta);
            }
        }
    }

    private void TeleportPassengers(Vector3 delta)
    {
        foreach (var passenger in passengers)
        {
            if (passenger == null)
            {
                continue;
            }

            bool wasEnabled = passenger.enabled;
            if (wasEnabled)
            {
                passenger.enabled = false;
            }

            passenger.transform.position += delta;

            if (wasEnabled)
            {
                passenger.enabled = true;
            }
        }
    }

    private void RefreshPassengersInVolume()
    {
        if (triggerVolume == null)
        {
            return;
        }

        var center = triggerVolume.bounds.center;
        var halfExtents = triggerVolume.bounds.extents;
        var hits = Physics.OverlapBox(center, halfExtents, triggerVolume.transform.rotation, ~0, QueryTriggerInteraction.Ignore);

        var current = new HashSet<CharacterController>();
        for (var i = 0; i < hits.Length; i++)
        {
            var cc = hits[i].GetComponentInParent<CharacterController>();
            if (cc != null)
            {
                current.Add(cc);
                passengers.Add(cc);
            }
        }

        passengers.RemoveWhere(cc => cc == null || !current.Contains(cc));
    }
}
