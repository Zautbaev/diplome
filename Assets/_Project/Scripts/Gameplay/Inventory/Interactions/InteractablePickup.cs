using HorrorGame.Inventory;
using UnityEngine;

namespace HorrorGame.Interaction
{
    /// <summary>
    /// Физический предмет в мире, который можно подобрать в инвентарь.
    /// </summary>
    public class InteractablePickup : InteractableBase
    {
        [Header("Pickup Settings")]
        [SerializeField] private ItemAsset _itemAsset;

        [Header("Audio")]
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _pickupSound;

        // Переопределяем только то, что нужно при нажатии
        public override void Interact()
        {
            if (_itemAsset == null) return;

            InventoryManager.Instance.AddItem(_itemAsset);
            
            if (_audioSource != null && _pickupSound != null)
            {
                // PlayClipAtPoint позволяет проиграть звук даже после уничтожения/отключения объекта
                AudioSource.PlayClipAtPoint(_pickupSound, transform.position); 
            }

            // Отключаем объект со сцены
            gameObject.SetActive(false); 
        }
    }
}