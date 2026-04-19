using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HorrorGame.Narrative
{
    public class VNPrologueController : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private VNPrologueData prologueData;
        [SerializeField] private string fallbackGameplayScene = "Level_1";

        [Header("UI")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TextMeshProUGUI speakerLabel;
        [SerializeField] private TextMeshProUGUI contentLabel;
        [SerializeField] private Button continueButton;
        [SerializeField] private Transform choicesRoot;
        [SerializeField] private VNChoiceButtonView choiceButtonPrefab;

        [Header("Typing")]
        [SerializeField, Min(1f)] private float charactersPerSecond = 45f;
        [SerializeField] private bool allowSkipTyping = true;

        [Header("Audio")]
        [SerializeField] private AudioSource oneShotSource;

        [Header("Save")]
        [SerializeField] private bool saveProgressOnFinish = true;

        private readonly Dictionary<string, VNNode> _nodesById = new();
        private readonly List<VNChoiceButtonView> _spawnedChoices = new();

        private VNNode _currentNode;
        private Coroutine _typingRoutine;
        private bool _isTyping;

        private void Awake()
        {
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(OnContinuePressed);
            }

            BuildNodeLookup();
        }

        private void Start()
        {
            if (prologueData == null)
            {
                Debug.LogError("[VNPrologueController] Prologue data is not assigned.");
                return;
            }

            if (_nodesById.Count == 0)
            {
                Debug.LogError("[VNPrologueController] Prologue has no valid nodes.");
                return;
            }

            if (!TryGetNode(prologueData.StartNodeId, out var startNode))
            {
                Debug.LogError($"[VNPrologueController] Start node '{prologueData.StartNodeId}' not found.");
                return;
            }

            ShowNode(startNode);
        }

        private void OnDestroy()
        {
            if (continueButton != null)
            {
                continueButton.onClick.RemoveListener(OnContinuePressed);
            }
        }

        private void BuildNodeLookup()
        {
            _nodesById.Clear();

            if (prologueData == null || prologueData.Nodes == null)
            {
                return;
            }

            for (int i = 0; i < prologueData.Nodes.Count; i++)
            {
                var node = prologueData.Nodes[i];
                if (node == null || string.IsNullOrWhiteSpace(node.id))
                {
                    continue;
                }

                if (_nodesById.ContainsKey(node.id))
                {
                    Debug.LogWarning($"[VNPrologueController] Duplicate node id '{node.id}' ignored.");
                    continue;
                }

                _nodesById.Add(node.id, node);
            }
        }

        private bool TryGetNode(string nodeId, out VNNode node)
        {
            if (string.IsNullOrWhiteSpace(nodeId))
            {
                node = null;
                return false;
            }

            return _nodesById.TryGetValue(nodeId, out node);
        }

        private void ShowNode(VNNode node)
        {
            _currentNode = node;
            ClearChoices();

            if (speakerLabel != null)
            {
                speakerLabel.text = node.speaker;
            }

            if (backgroundImage != null && node.background != null)
            {
                backgroundImage.sprite = node.background;
            }

            if (oneShotSource != null && node.voice != null)
            {
                oneShotSource.PlayOneShot(node.voice);
            }

            if (_typingRoutine != null)
            {
                StopCoroutine(_typingRoutine);
            }

            _typingRoutine = StartCoroutine(TypeTextRoutine(node.text ?? string.Empty));
        }

        private IEnumerator TypeTextRoutine(string fullText)
        {
            _isTyping = true;
            SetContinueInteractable(true);

            if (contentLabel != null)
            {
                contentLabel.text = string.Empty;
            }

            if (string.IsNullOrEmpty(fullText))
            {
                _isTyping = false;
                OnTextFullyShown();
                yield break;
            }

            float delay = 1f / charactersPerSecond;
            for (int i = 0; i < fullText.Length; i++)
            {
                if (contentLabel != null)
                {
                    contentLabel.text += fullText[i];
                }

                yield return new WaitForSeconds(delay);
            }

            _isTyping = false;
            OnTextFullyShown();
        }

        private void OnTextFullyShown()
        {
            if (_currentNode == null)
            {
                return;
            }

            if (_currentNode.choices != null && _currentNode.choices.Count > 0)
            {
                SpawnChoices(_currentNode.choices);
            }
        }

        private void OnContinuePressed()
        {
            if (_currentNode == null)
            {
                return;
            }

            if (_isTyping)
            {
                if (allowSkipTyping)
                {
                    SkipTyping();
                }

                return;
            }

            if (_currentNode.choices != null && _currentNode.choices.Count > 0)
            {
                return;
            }

            if (_currentNode.isEndingNode)
            {
                FinishPrologue(_currentNode.endingSceneName);
                return;
            }

            if (TryGetNode(_currentNode.nextNodeId, out var nextNode))
            {
                ShowNode(nextNode);
                return;
            }

            Debug.LogWarning($"[VNPrologueController] Missing next node id '{_currentNode.nextNodeId}'. Finishing prologue.");
            FinishPrologue(_currentNode.endingSceneName);
        }

        private void SkipTyping()
        {
            if (_currentNode == null)
            {
                return;
            }

            if (_typingRoutine != null)
            {
                StopCoroutine(_typingRoutine);
                _typingRoutine = null;
            }

            if (contentLabel != null)
            {
                contentLabel.text = _currentNode.text ?? string.Empty;
            }

            _isTyping = false;
            OnTextFullyShown();
        }

        private void SpawnChoices(List<VNChoice> choices)
        {
            if (choiceButtonPrefab == null || choicesRoot == null)
            {
                Debug.LogWarning("[VNPrologueController] Choice UI is not assigned.");
                return;
            }

            for (int i = 0; i < choices.Count; i++)
            {
                var choice = choices[i];
                if (choice == null || string.IsNullOrWhiteSpace(choice.text))
                {
                    continue;
                }

                var choiceView = Instantiate(choiceButtonPrefab, choicesRoot);
                _spawnedChoices.Add(choiceView);

                string nextId = choice.nextNodeId;
                choiceView.Setup(choice.text, () => OnChoiceSelected(nextId));
            }
        }

        private void OnChoiceSelected(string nextNodeId)
        {
            if (TryGetNode(nextNodeId, out var nextNode))
            {
                ShowNode(nextNode);
                return;
            }

            Debug.LogWarning($"[VNPrologueController] Missing choice target '{nextNodeId}'. Finishing prologue.");
            FinishPrologue(string.Empty);
        }

        private void ClearChoices()
        {
            for (int i = 0; i < _spawnedChoices.Count; i++)
            {
                var view = _spawnedChoices[i];
                if (view != null)
                {
                    Destroy(view.gameObject);
                }
            }

            _spawnedChoices.Clear();
        }

        private void SetContinueInteractable(bool isInteractable)
        {
            if (continueButton != null)
            {
                continueButton.interactable = isInteractable;
            }
        }

        private void FinishPrologue(string endingSceneOverride)
        {
            string sceneToLoad = string.IsNullOrWhiteSpace(endingSceneOverride)
                ? fallbackGameplayScene
                : endingSceneOverride;

            if (saveProgressOnFinish)
            {
                GameProgressManager.Data.savedSceneName = sceneToLoad;
                GameProgressManager.Save();
            }

            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
