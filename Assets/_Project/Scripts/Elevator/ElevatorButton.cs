using UnityEngine;
using HorrorGame.Core;
using HorrorGame.Interaction;
using HorrorGame.WorldObjects;

[RequireComponent(typeof(Collider))]
public class ElevatorButton : MonoBehaviour, IInteractable
{
    [SerializeField] private ElevatorController elevator;
    [SerializeField] private int floorIndex;
    [SerializeField] private string prompt = "Press E";
    [SerializeField] private bool isHeavyInteraction;
    [SerializeField] private float customInteractDistance = -1f;
    [SerializeField] private bool verboseLogs;
    [SerializeField] private InteractionBlocker interactionBlocker;

    private OutlineHighlighter highlighter;

    private void Awake()
    {
        TryGetComponent(out highlighter);

        if (elevator == null)
        {
            elevator = FindFirstObjectByType<ElevatorController>();
        }
    }

    public string HintText => interactionBlocker != null ? interactionBlocker.ResolveHint(prompt) : prompt;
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
        if (interactionBlocker != null && interactionBlocker.IsBlocked)
        {
            return;
        }

        if (elevator == null)
        {
            Debug.LogWarning($"{name}: Elevator reference is missing.", this);
            return;
        }

        if (verboseLogs)
        {
            Debug.Log($"{name}: request floor {floorIndex}", this);
        }

        elevator.RequestFloor(floorIndex);
    }

    public void OnHoverEnter()
    {
        highlighter?.SetHighlight(true);
    }

    public void OnHoverExit()
    {
        highlighter?.SetHighlight(false);
    }
}
