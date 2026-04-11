using HorrorGame.Core;
using HorrorGame.Interaction;
using HorrorGame.Systems.Events;
using HorrorGame.WorldObjects;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class ElevatorWiresInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string prompt = "Панель проводки";
    [SerializeField] private bool isHeavyInteraction;
    [SerializeField] private float customInteractDistance = -1f;
    [SerializeField] private WiresLock wiresLock;

    [Header("Quick Actions After Unlock")]
    [SerializeField] private bool applyQuickActions = true;
    [SerializeField] private GameObject[] activateObjects;
    [SerializeField] private GameObject[] deactivateObjects;
    [SerializeField] private Light[] enableLights;
    [SerializeField] private Behaviour[] enableBehaviours;
    [SerializeField] private Behaviour[] disableBehaviours;
    [SerializeField] private WiresLock[] forceUnlockWiresLocks;
    [SerializeField] private InteractionBlocker[] unblockInteractionBlockers;

    [Header("Advanced Events")]
    [SerializeField] private UnityEvent onUnlocked;
    [SerializeField] private bool invokeOnUnlockedOnce = true;

    private OutlineHighlighter highlighter;
    private bool unlockedEventInvoked;

    private void Awake()
    {
        TryGetComponent(out highlighter);
    }

    public string HintText => wiresLock != null ? wiresLock.ResolveHint(prompt) : prompt;
    public bool IsHeavyInteraction => isHeavyInteraction;
    public float CustomInteractDistance => customInteractDistance;
    public bool CanInteract => true;

    public void OnInteractStart()
    {
    }

    public void OnInteractCancelled()
    {
    }

    public void Interact()
    {
        if (wiresLock == null)
        {
            Debug.LogWarning($"{name}: WiresLock reference is missing.", this);
            return;
        }

        if (wiresLock.TryBeginUnlock(HandleUnlocked))
        {
            return;
        }

        HandleUnlocked();
    }

    public void OnHoverEnter()
    {
        highlighter?.SetHighlight(true);
    }

    public void OnHoverExit()
    {
        highlighter?.SetHighlight(false);
    }

    private void HandleUnlocked()
    {
        if (invokeOnUnlockedOnce && unlockedEventInvoked)
        {
            return;
        }

        unlockedEventInvoked = true;

        if (applyQuickActions)
        {
            ApplyQuickActions();
        }

        onUnlocked?.Invoke();
        GlobalEventBus.Raise(GlobalEventBus.ElevatorWiresFixed, this);
    }

    private void ApplyQuickActions()
    {
        SetObjectsActive(activateObjects, true);
        SetObjectsActive(deactivateObjects, false);
        SetLightsEnabled(enableLights, true);
        SetBehavioursEnabled(enableBehaviours, true);
        SetBehavioursEnabled(disableBehaviours, false);
        ForceUnlockLocks(forceUnlockWiresLocks);
        UnblockInteractionBlockers(unblockInteractionBlockers);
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

    private static void ForceUnlockLocks(WiresLock[] locks)
    {
        if (locks == null)
        {
            return;
        }

        for (var i = 0; i < locks.Length; i++)
        {
            if (locks[i] != null)
            {
                locks[i].ForceUnlock();
            }
        }
    }

    private static void UnblockInteractionBlockers(InteractionBlocker[] blockers)
    {
        if (blockers == null)
        {
            return;
        }

        for (var i = 0; i < blockers.Length; i++)
        {
            if (blockers[i] != null)
            {
                blockers[i].Unblock();
            }
        }
    }
}