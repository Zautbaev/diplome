using UnityEngine;

public class ElevatorDoorObstruction : MonoBehaviour
{
    [SerializeField] private ElevatorDoor door;
    [SerializeField] private float holdOpenSeconds = 1.2f;
    [SerializeField] private bool onlyBlockByCharacterController = true;

    private void OnTriggerStay(Collider other)
    {
        if (other.isTrigger)
        {
            return;
        }

        if (onlyBlockByCharacterController && other.GetComponent<CharacterController>() == null)
        {
            return;
        }

        if (door != null)
        {
            door.KeepOpenForSeconds(holdOpenSeconds);
        }
    }
}
