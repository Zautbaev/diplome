using HorrorGame.Core;
using HorrorGame.Interaction;
using HorrorGame.WorldObjects;
using UnityEngine;

namespace HorrorGame.Systems.Events
{
    public class StoryEnvironmentEventListener : MonoBehaviour
    {
        private enum DoorAction
        {
            None,
            Open,
            Close,
            Toggle
        }

        [Header("Event Filters")]
        [SerializeField] private bool onlySpecificNote;
        [SerializeField] private Note targetNote;
        [SerializeField] private bool reactToAnyInteraction;
        [SerializeField] private MonoBehaviour specificInteractionSource;

        [Header("When Note Is Read")]
        [SerializeField] private bool applyOutageOnlyOnce = true;
        [SerializeField] private GameObject[] activateOnOutage;
        [SerializeField] private GameObject[] deactivateOnOutage;
        [SerializeField] private Light[] disableLightsOnOutage;
        [SerializeField] private Behaviour[] disableBehavioursOnOutage;
        [SerializeField] private InteractionBlocker[] blockOnOutage;
        [SerializeField] private InteractionBlocker[] unblockOnOutage;
        [SerializeField] private InteractableGroup[] doorsOnOutage;
        [SerializeField] private DoorAction doorActionOnOutage = DoorAction.None;
        [SerializeField] private SlidingDoor[] slidingDoorsOnOutage;
        [SerializeField] private DoorAction slidingDoorActionOnOutage = DoorAction.None;

        [Header("When Wires Are Fixed")]
        [SerializeField] private bool applyRestoreOnlyOnce = true;
        [SerializeField] private GameObject[] activateOnRestore;
        [SerializeField] private GameObject[] deactivateOnRestore;
        [SerializeField] private Light[] enableLightsOnRestore;
        [SerializeField] private Behaviour[] enableBehavioursOnRestore;
        [SerializeField] private InteractionBlocker[] unblockOnRestore;
        [SerializeField] private InteractionBlocker[] blockOnRestore;
        [SerializeField] private InteractableGroup[] doorsOnRestore;
        [SerializeField] private DoorAction doorActionOnRestore = DoorAction.None;
        [SerializeField] private SlidingDoor[] slidingDoorsOnRestore;
        [SerializeField] private DoorAction slidingDoorActionOnRestore = DoorAction.None;

        private bool outageApplied;
        private bool restoreApplied;

        private void OnEnable()
        {
            GlobalEventBus.EventRaised += HandleGlobalEvent;
        }

        private void OnDisable()
        {
            GlobalEventBus.EventRaised -= HandleGlobalEvent;
        }

        private void HandleGlobalEvent(string eventId, Object sender)
        {
            if (eventId == GlobalEventBus.NoteRead)
            {
                if (!IsTargetNote(sender))
                {
                    return;
                }

                ApplyOutageState();
                return;
            }

            if (eventId == GlobalEventBus.InteractionPerformed)
            {
                if (!reactToAnyInteraction || !IsTargetInteractionSource(sender))
                {
                    return;
                }

                ApplyOutageState();
                return;
            }

            if (eventId == GlobalEventBus.ElevatorWiresFixed)
            {
                ApplyRestoreState();
            }
        }

        private bool IsTargetNote(Object sender)
        {
            if (!onlySpecificNote)
            {
                return true;
            }

            return sender == targetNote;
        }

        private bool IsTargetInteractionSource(Object sender)
        {
            if (specificInteractionSource == null)
            {
                return true;
            }

            return sender == specificInteractionSource;
        }

        private void ApplyOutageState()
        {
            if (applyOutageOnlyOnce && outageApplied)
            {
                return;
            }

            outageApplied = true;

            SetObjectsActive(activateOnOutage, true);
            SetObjectsActive(deactivateOnOutage, false);
            SetLightsEnabled(disableLightsOnOutage, false);
            SetBehavioursEnabled(disableBehavioursOnOutage, false);
            SetBlockersState(blockOnOutage, true);
            SetBlockersState(unblockOnOutage, false);
            ApplyDoorAction(doorsOnOutage, doorActionOnOutage);
            ApplySlidingDoorAction(slidingDoorsOnOutage, slidingDoorActionOnOutage);
        }

        private void ApplyRestoreState()
        {
            if (applyRestoreOnlyOnce && restoreApplied)
            {
                return;
            }

            restoreApplied = true;

            SetObjectsActive(activateOnRestore, true);
            SetObjectsActive(deactivateOnRestore, false);
            SetLightsEnabled(enableLightsOnRestore, true);
            SetBehavioursEnabled(enableBehavioursOnRestore, true);
            SetBlockersState(unblockOnRestore, false);
            SetBlockersState(blockOnRestore, true);
            ApplyDoorAction(doorsOnRestore, doorActionOnRestore);
            ApplySlidingDoorAction(slidingDoorsOnRestore, slidingDoorActionOnRestore);
        }

        private static void SetObjectsActive(GameObject[] objects, bool active)
        {
            if (objects == null)
            {
                return;
            }

            for (var i = 0; i < objects.Length; i++)
            {
                if (objects[i] != null)
                {
                    objects[i].SetActive(active);
                }
            }
        }

        private static void SetLightsEnabled(Light[] lights, bool enabled)
        {
            if (lights == null)
            {
                return;
            }

            for (var i = 0; i < lights.Length; i++)
            {
                if (lights[i] != null)
                {
                    lights[i].enabled = enabled;
                }
            }
        }

        private static void SetBehavioursEnabled(Behaviour[] behaviours, bool enabled)
        {
            if (behaviours == null)
            {
                return;
            }

            for (var i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] != null)
                {
                    behaviours[i].enabled = enabled;
                }
            }
        }

        private static void SetBlockersState(InteractionBlocker[] blockers, bool blocked)
        {
            if (blockers == null)
            {
                return;
            }

            for (var i = 0; i < blockers.Length; i++)
            {
                if (blockers[i] != null)
                {
                    blockers[i].SetBlocked(blocked);
                }
            }
        }

        private static void ApplyDoorAction(InteractableGroup[] doors, DoorAction action)
        {
            if (doors == null || action == DoorAction.None)
            {
                return;
            }

            for (var i = 0; i < doors.Length; i++)
            {
                var door = doors[i];
                if (door == null)
                {
                    continue;
                }

                switch (action)
                {
                    case DoorAction.Open:
                        door.Open();
                        break;
                    case DoorAction.Close:
                        door.Close();
                        break;
                    case DoorAction.Toggle:
                        if (door.IsOpen)
                        {
                            door.Close();
                        }
                        else
                        {
                            door.Open();
                        }
                        break;
                }
            }
        }

        private static void ApplySlidingDoorAction(SlidingDoor[] doors, DoorAction action)
        {
            if (doors == null || action == DoorAction.None)
            {
                return;
            }

            for (var i = 0; i < doors.Length; i++)
            {
                var door = doors[i];
                if (door == null)
                {
                    continue;
                }

                switch (action)
                {
                    case DoorAction.Open:
                        door.OpenDoor();
                        break;
                    case DoorAction.Close:
                        door.CloseDoor();
                        break;
                    case DoorAction.Toggle:
                        if (door.IsOpen)
                        {
                            door.CloseDoor();
                        }
                        else
                        {
                            door.OpenDoor();
                        }
                        break;
                }
            }
        }
    }
}