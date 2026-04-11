using UnityEngine;

public class ElevatorDoor : MonoBehaviour
{
    [SerializeField] private Transform leftPanel;
    [SerializeField] private Transform rightPanel;
    [SerializeField] private Vector3 leftOpenLocalOffset = new Vector3(-0.45f, 0f, 0f);
    [SerializeField] private Vector3 rightOpenLocalOffset = new Vector3(0.45f, 0f, 0f);
    [SerializeField] private float doorSpeed = 2f;

    private Vector3 leftClosedLocalPos;
    private Vector3 rightClosedLocalPos;
    private float openAmount;
    private float obstructionUntilTime;

    public bool IsOpen => openAmount >= 0.99f;
    public bool IsClosed => openAmount <= 0.01f;
    public bool IsObstructed => Time.time < obstructionUntilTime;

    private void Awake()
    {
        if (leftPanel == null || rightPanel == null)
        {
            enabled = false;
            Debug.LogError("ElevatorDoor requires both panels.", this);
            return;
        }

        leftClosedLocalPos = leftPanel.localPosition;
        rightClosedLocalPos = rightPanel.localPosition;
    }

    private void Update()
    {
        ApplyPanelPositions();
    }

    public void StepOpen(float dt)
    {
        openAmount = Mathf.MoveTowards(openAmount, 1f, doorSpeed * dt);
    }

    public void StepClose(float dt)
    {
        openAmount = Mathf.MoveTowards(openAmount, 0f, doorSpeed * dt);
    }

    public void KeepOpenForSeconds(float seconds)
    {
        obstructionUntilTime = Mathf.Max(obstructionUntilTime, Time.time + seconds);
    }

    private void ApplyPanelPositions()
    {
        var leftOpenPos = leftClosedLocalPos + leftOpenLocalOffset;
        var rightOpenPos = rightClosedLocalPos + rightOpenLocalOffset;

        leftPanel.localPosition = Vector3.Lerp(leftClosedLocalPos, leftOpenPos, openAmount);
        rightPanel.localPosition = Vector3.Lerp(rightClosedLocalPos, rightOpenPos, openAmount);
    }
}
