using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ElevatorController : MonoBehaviour
{
    public enum ElevatorState
    {
        IdleAtFloor,
        DoorsOpening,
        DoorsOpen,
        DoorsClosing,
        Moving
    }

    [System.Serializable]
    public struct FloorPoint
    {
        public int floorIndex;
        public Transform stopPoint;
        public ElevatorDoor floorDoor;
        public string sceneName;
    }

    [Header("References")]
    [SerializeField] private Transform cabinRoot;
    [SerializeField] private ElevatorDoor door;
    [SerializeField] private ElevatorPassengerTransport passengerTransport;

    [Header("Floor Setup")]
    [SerializeField] private FloorPoint[] floors;
    [SerializeField] private int initialFloor = 0;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2.2f;
    [SerializeField] private float stopDistance = 0.02f;
    [SerializeField] private float smoothTime = 0.08f;

    [Header("Teleport Mode")]
    [SerializeField] private bool useTeleportMode = true;
    [SerializeField] private float fakeTravelTime = 1.2f;

    [Header("Door Timing")]
    [SerializeField] private float openHoldTime = 2f;

    [Header("Scene Transition")]
    [SerializeField] private bool allowSceneTransition = true;
    [SerializeField] private LoadSceneMode sceneLoadMode = LoadSceneMode.Single;

    [Header("Debug")]
    [SerializeField] private bool verboseLogs;

    private readonly Queue<int> requests = new Queue<int>();
    private int currentFloor;
    private int targetFloor;
    private float doorsOpenUntil;
    private float teleportAtTime;
    private Vector3 moveVelocity;

    public ElevatorState State { get; private set; }
    public int CurrentFloor => currentFloor;

    private void Awake()
    {
        if (cabinRoot == null || door == null || floors == null || floors.Length < 2)
        {
            enabled = false;
            Debug.LogError("ElevatorController is not configured correctly.", this);
            return;
        }

        if (passengerTransport == null && cabinRoot != null)
        {
            passengerTransport = cabinRoot.GetComponentInChildren<ElevatorPassengerTransport>(true);
        }

        currentFloor = initialFloor;
        targetFloor = initialFloor;
        State = ElevatorState.IdleAtFloor;

        var startPos = GetFloorPosition(initialFloor);
        cabinRoot.position = startPos;
    }

    private void Update()
    {
        switch (State)
        {
            case ElevatorState.IdleAtFloor:
                if (TrySetNextTargetFromQueue())
                {
                    State = ElevatorState.DoorsClosing;
                }
                break;

            case ElevatorState.DoorsOpening:
                StepOpenActiveDoors(Time.deltaTime);
                if (AreActiveDoorsOpen())
                {
                    doorsOpenUntil = Time.time + openHoldTime;
                    State = ElevatorState.DoorsOpen;
                }
                break;

            case ElevatorState.DoorsOpen:
                if (Time.time >= doorsOpenUntil)
                {
                    State = ElevatorState.DoorsClosing;
                }
                break;

            case ElevatorState.DoorsClosing:
                if (IsAnyActiveDoorObstructed())
                {
                    State = ElevatorState.DoorsOpening;
                    break;
                }

                StepCloseActiveDoors(Time.deltaTime);
                if (AreActiveDoorsClosed())
                {
                    if (TrySetNextTargetFromQueue())
                    {
                        if (useTeleportMode)
                        {
                            teleportAtTime = Time.time + Mathf.Max(0f, fakeTravelTime);
                        }

                        State = ElevatorState.Moving;
                    }
                    else if (targetFloor == currentFloor)
                    {
                        State = ElevatorState.IdleAtFloor;
                    }
                    else
                    {
                        if (useTeleportMode)
                        {
                            teleportAtTime = Time.time + Mathf.Max(0f, fakeTravelTime);
                        }

                        State = ElevatorState.Moving;
                    }
                }
                break;

            case ElevatorState.Moving:
                if (useTeleportMode)
                {
                    HandleTeleportTravel();
                }
                else
                {
                    MoveCabinTowardsTarget(Time.deltaTime);
                }
                break;
        }
    }

    public void RequestFloor(int floorIndex)
    {
        if (!ContainsFloor(floorIndex))
        {
            if (verboseLogs)
            {
                Debug.LogWarning($"Request ignored. Unknown floor index: {floorIndex}", this);
            }
            return;
        }

        if (floorIndex == currentFloor && (State == ElevatorState.IdleAtFloor || State == ElevatorState.DoorsOpen || State == ElevatorState.DoorsOpening))
        {
            if (verboseLogs)
            {
                Debug.Log($"Request for current floor {floorIndex}. Opening doors.", this);
            }

            doorsOpenUntil = Time.time + openHoldTime;
            State = ElevatorState.DoorsOpening;
            return;
        }

        if (floorIndex == targetFloor)
        {
            if (verboseLogs)
            {
                Debug.Log($"Request ignored. Floor {floorIndex} is already the target.", this);
            }
            return;
        }

        foreach (var queued in requests)
        {
            if (queued == floorIndex)
            {
                if (verboseLogs)
                {
                    Debug.Log($"Request ignored. Floor {floorIndex} is already queued.", this);
                }
                return;
            }
        }

        requests.Enqueue(floorIndex);
        if (verboseLogs)
        {
            Debug.Log($"Request accepted. Floor {floorIndex}", this);
        }
    }

    private void MoveCabinTowardsTarget(float dt)
    {
        var destination = GetFloorPosition(targetFloor);
        var previous = cabinRoot.position;
        cabinRoot.position = Vector3.SmoothDamp(cabinRoot.position, destination, ref moveVelocity, smoothTime, moveSpeed, dt);

        var delta = cabinRoot.position - previous;
        if (delta.sqrMagnitude > 0f)
        {
            passengerTransport?.ApplyInstantDelta(delta);
        }

        if (Vector3.Distance(cabinRoot.position, destination) <= stopDistance)
        {
            cabinRoot.position = destination;
            moveVelocity = Vector3.zero;
            currentFloor = targetFloor;

            if (TryLoadSceneForFloor(currentFloor))
            {
                State = ElevatorState.IdleAtFloor;
                return;
            }

            State = ElevatorState.DoorsOpening;
        }
    }

    private void HandleTeleportTravel()
    {
        if (Time.time < teleportAtTime)
        {
            return;
        }

        var destination = GetFloorPosition(targetFloor);
        var delta = destination - cabinRoot.position;
        passengerTransport?.ApplyInstantDelta(delta);
        cabinRoot.position = destination;
        currentFloor = targetFloor;

        if (TryLoadSceneForFloor(currentFloor))
        {
            State = ElevatorState.IdleAtFloor;
            return;
        }

        State = ElevatorState.DoorsOpening;
    }

    private bool TryLoadSceneForFloor(int floorIndex)
    {
        if (!allowSceneTransition)
        {
            return false;
        }

        if (!TryGetFloorPoint(floorIndex, out var floor))
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(floor.sceneName))
        {
            return false;
        }

        if (!Application.CanStreamedLevelBeLoaded(floor.sceneName))
        {
            Debug.LogWarning($"Scene '{floor.sceneName}' is not available in Build Settings.", this);
            return false;
        }

        if (verboseLogs)
        {
            Debug.Log($"Loading scene '{floor.sceneName}' for floor {floorIndex}", this);
        }

        SceneManager.LoadScene(floor.sceneName, sceneLoadMode);
        return true;
    }

    private Vector3 GetFloorPosition(int floorIndex)
    {
        for (var i = 0; i < floors.Length; i++)
        {
            if (floors[i].floorIndex == floorIndex && floors[i].stopPoint != null)
            {
                return floors[i].stopPoint.position;
            }
        }

        return cabinRoot.position;
    }

    private bool ContainsFloor(int floorIndex)
    {
        return TryGetFloorPoint(floorIndex, out _);
    }

    private bool TryGetFloorPoint(int floorIndex, out FloorPoint floor)
    {
        for (var i = 0; i < floors.Length; i++)
        {
            if (floors[i].floorIndex == floorIndex)
            {
                floor = floors[i];
                return true;
            }
        }

        floor = default;
        return false;
    }

    private bool TrySetNextTargetFromQueue()
    {
        while (requests.Count > 0)
        {
            var next = requests.Dequeue();
            if (next == currentFloor)
            {
                continue;
            }

            targetFloor = next;
            return true;
        }

        return false;
    }

    private void StepOpenActiveDoors(float dt)
    {
        door.StepOpen(dt);

        var floorDoor = GetFloorDoor(currentFloor);
        if (floorDoor != null)
        {
            floorDoor.StepOpen(dt);
        }
    }

    private void StepCloseActiveDoors(float dt)
    {
        door.StepClose(dt);

        var floorDoor = GetFloorDoor(currentFloor);
        if (floorDoor != null)
        {
            floorDoor.StepClose(dt);
        }
    }

    private bool AreActiveDoorsOpen()
    {
        var floorDoor = GetFloorDoor(currentFloor);
        return door.IsOpen && (floorDoor == null || floorDoor.IsOpen);
    }

    private bool AreActiveDoorsClosed()
    {
        var floorDoor = GetFloorDoor(currentFloor);
        return door.IsClosed && (floorDoor == null || floorDoor.IsClosed);
    }

    private bool IsAnyActiveDoorObstructed()
    {
        var floorDoor = GetFloorDoor(currentFloor);
        return door.IsObstructed || (floorDoor != null && floorDoor.IsObstructed);
    }

    private ElevatorDoor GetFloorDoor(int floorIndex)
    {
        if (!TryGetFloorPoint(floorIndex, out var floor))
        {
            return null;
        }

        return floor.floorDoor;
    }
}
