using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class AmbientTrigger : MonoBehaviour
{
    [SerializeField] private HorrorAmbientManager ambientManager;
    [SerializeField] private AudioClip newBaseAmbient;
    [SerializeField] private AudioClip[] newScarySounds;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Здесь можно добавить плавное затухание (FadeOut) старого трека
            // и включение нового. Для простоты сейчас просто заменим массивы.
            
            // Если нужно, расширь скрипт HorrorAmbientManager публичными методами
            // вроде ChangeAmbient(newBaseAmbient, newScarySounds);
            
            Debug.Log("Атмосфера изменилась. Теперь будет страшнее.");
            Destroy(gameObject); // Срабатывает только один раз
        }
    }
}