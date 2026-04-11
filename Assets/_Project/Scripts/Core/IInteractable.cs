namespace HorrorGame.Interaction
{
    /// <summary>
    /// Контракт для всех интерактивных объектов в игре.
    /// </summary>
    public interface IInteractable
    {
        string HintText { get; }
        bool IsHeavyInteraction { get; }
        float CustomInteractDistance { get; }
        
        /// <summary>
        /// Доступен ли объект для взаимодействия в данный момент.
        /// </summary>
        bool CanInteract { get; } 

        void Interact();
        void OnHoverEnter();
        void OnHoverExit();
        void OnInteractStart();
        void OnInteractCancelled();
    }
}