using System;
using UnityEngine;

namespace HorrorGame.Systems.Events
{
    public static class GlobalEventBus
    {
        public const string InteractionPerformed = "interaction.performed";
        public const string NoteRead = "story.note.read";
        public const string ElevatorWiresFixed = "story.elevator.wires.fixed";

        public static event Action<string, UnityEngine.Object> EventRaised;

        public static void Raise(string eventId, UnityEngine.Object sender = null)
        {
            if (string.IsNullOrWhiteSpace(eventId))
            {
                Debug.LogWarning("GlobalEventBus.Raise called with an empty event id.");
                return;
            }

            EventRaised?.Invoke(eventId, sender);
        }
    }
}