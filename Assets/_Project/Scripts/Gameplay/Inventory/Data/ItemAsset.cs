using UnityEngine;

namespace HorrorGame.Inventory // Оставляем в пространстве инвентаря
{
    /// <summary>
    /// Данные игрового предмета. Настраивается в редакторе (ScriptableObject).
    /// </summary>
    [CreateAssetMenu(menuName = "HorrorGame/ItemAsset", fileName = "New Item")]
    public class ItemAsset : ScriptableObject
    {
        [Header("Основная информация")]
        [field: SerializeField] public string ItemName { get; private set; }
        [field: SerializeField] public string Description { get; private set; }

        [Header("Визуал")]
        [field: SerializeField] public Sprite Icon { get; private set; }
    }
}