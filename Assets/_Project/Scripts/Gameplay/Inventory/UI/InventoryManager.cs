using System.Collections.Generic;
using UnityEngine;

namespace HorrorGame.Inventory
{
    /// <summary>
    /// Глобальный менеджер инвентаря игрока. Постоянный синглтон.
    /// </summary>
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }

        // ЗАМЕНИЛИ ItemData на ItemAsset
        private readonly HashSet<ItemAsset> _items = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            var go = new GameObject("[InventoryManager]");
            go.AddComponent<InventoryManager>();
            DontDestroyOnLoad(go);
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        // ЗАМЕНИЛИ ItemData на ItemAsset
        public void AddItem(ItemAsset item)
        {
            if (item != null && _items.Add(item))
                Debug.Log($"[Inventory] Добавлен: {item.ItemName}");
        }

        // ЗАМЕНИЛИ ItemData на ItemAsset
        public bool RemoveItem(ItemAsset item)
        {
            if (item != null && _items.Remove(item))
            {
                Debug.Log($"[Inventory] Удалён: {item.ItemName}");
                return true;
            }

            return false;
        }

        // ЗАМЕНИЛИ ItemData на ItemAsset
        public bool HasItem(ItemAsset item) => item != null && _items.Contains(item);

        public void Clear() => _items.Clear();
    }
}