using UnityEngine;
using UnityEngine.Events;
using HorrorGame.Systems.Events;

namespace HorrorGame.Interaction
{
    /// <summary>
    /// Интерактивная записка в игровом мире.
    /// </summary>
    public class InteractableNote : InteractableBase
    {
        [Header("Note Content")]
        [SerializeField] private string _noteTitle;
        [TextArea(3, 10)] [SerializeField] private string _noteContent;

        [Header("Audio")]
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _rustleSound;

        [Header("Events")]
        public UnityEvent<InteractableNote> OnRead; // Передаем саму себя в UI

        public string NoteTitle => _noteTitle;
        public string NoteContent => _noteContent;

        // Оставляем тактильный отклик - шуршание при начале зажатия кнопки
        public override void OnInteractStart()
        {
            if (_audioSource != null && _rustleSound != null)
                _audioSource.PlayOneShot(_rustleSound);
        }

        // При завершении таймера взаимодействия
        public override void Interact()
        {
            OnRead?.Invoke(this);
            GlobalEventBus.Raise(GlobalEventBus.NoteRead, this);
        }
    }
}