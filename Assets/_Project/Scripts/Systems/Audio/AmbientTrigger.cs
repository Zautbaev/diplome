using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class AmbientTrigger : MonoBehaviour
{
    [SerializeField] private HorrorAmbientManager ambientManager;
    [SerializeField] private AdaptiveMusicController adaptiveMusicController;
    [SerializeField] private string locationId;
    [SerializeField] private bool consumeAfterEnter = true;
    [SerializeField] private AudioClip newBaseAmbient;
    [SerializeField] private AudioClip[] newScarySounds;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (ambientManager != null)
            {
                ambientManager.ChangeAmbient(newBaseAmbient, newScarySounds);
            }

            if (adaptiveMusicController != null)
            {
                adaptiveMusicController.OnLocationEntered(locationId);
            }

            if (consumeAfterEnter)
            {
                Destroy(gameObject);
            }
        }
    }
}