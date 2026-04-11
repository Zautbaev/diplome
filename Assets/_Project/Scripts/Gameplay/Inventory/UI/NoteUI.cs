using HorrorGame.Interaction; // Меняем using
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HorrorGame.Core // UI можно оставить в Core или вынести в отдельный namespace
{
    public class NoteUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private GameObject _notePanel;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _contentText;

        [Header("Input")]
        [SerializeField] private PlayerInput _playerInput;

        private InputAction _closeAction;
        private bool _isOpen;

        private void Awake()
        {
            _notePanel.SetActive(false);
            _closeAction = _playerInput.actions["Interact"];
        }

        private void OnEnable() => _closeAction.performed += OnClose;
        private void OnDisable() => _closeAction.performed -= OnClose;

        // Меняем тип параметра на InteractableNote
        public void Open(InteractableNote note) 
        {
            if (note == null) return;

            _titleText.text = note.NoteTitle;
            _contentText.text = note.NoteContent;
            _notePanel.SetActive(true);

            _isOpen = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Close()
        {
            if (!_isOpen) return;

            _notePanel.SetActive(false);

            _isOpen = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnClose(InputAction.CallbackContext ctx)
        {
            if (_isOpen) Close();
        }
    }
}