using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Soulcast.Tutorial
{
    public class TutorialUIManager : MonoBehaviour
    {
        public static TutorialUIManager Instance { get; private set; }
        
        [Header("UI References")]
        [SerializeField] private Canvas tutorialCanvas;
        [SerializeField] private GameObject arrowPrefab;
        [SerializeField] private GameObject highlightPrefab;
        
        [Header("Animation Settings")]
        [SerializeField] private float pulseSpeed = 2f;
        [SerializeField] private float pulseScale = 1.2f;
        [SerializeField] private float arrowBounceHeight = 20f;
        [SerializeField] private float arrowBounceSpeed = 2f;
        
        private Dictionary<string, TutorialUIHighlightInstance> activeHighlights = new Dictionary<string, TutorialUIHighlightInstance>();
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            
            if (tutorialCanvas == null)
            {
                tutorialCanvas = GetComponentInParent<Canvas>();
                
                if (tutorialCanvas == null)
                {
                    Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
                    if (canvases.Length > 0)
                    {
                        tutorialCanvas = canvases[0];
                        Debug.LogWarning($"[TutorialUIManager] Tutorial Canvas niet toegewezen. Automatisch '{tutorialCanvas.gameObject.name}' gebruikt.");
                    }
                    else
                    {
                        Debug.LogError("[TutorialUIManager] Geen Canvas gevonden in scene! Tutorial UI zal niet werken.");
                        return;
                    }
                }
            }
            
            CreatePrefabsIfNeeded();
        }
        
        private void CreatePrefabsIfNeeded()
        {
            if (arrowPrefab == null)
            {
                arrowPrefab = CreateArrowPrefab();
            }
            
            if (highlightPrefab == null)
            {
                highlightPrefab = CreateHighlightPrefab();
            }
        }
        
        private GameObject CreateArrowPrefab()
        {
            GameObject arrow = new GameObject("TutorialArrow");
            arrow.transform.SetParent(transform, false);
            
            RectTransform rectTransform = arrow.AddComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(100, 100);
            
            TextMeshProUGUI arrowText = arrow.AddComponent<TextMeshProUGUI>();
            arrowText.text = "▼";
            arrowText.fontSize = 72;
            arrowText.color = Color.yellow;
            arrowText.alignment = TextAlignmentOptions.Center;
            
            CanvasGroup canvasGroup = arrow.AddComponent<CanvasGroup>();
            
            arrow.SetActive(false);
            
            return arrow;
        }
        
        private GameObject CreateHighlightPrefab()
        {
            GameObject highlight = new GameObject("TutorialHighlight");
            highlight.transform.SetParent(transform, false);
            
            RectTransform rectTransform = highlight.AddComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(200, 200);
            
            Image image = highlight.AddComponent<Image>();
            image.color = new Color(1f, 1f, 0f, 0.3f);
            image.raycastTarget = false;
            
            Outline outline = highlight.AddComponent<Outline>();
            outline.effectColor = Color.yellow;
            outline.effectDistance = new Vector2(3, 3);
            
            highlight.SetActive(false);
            
            return highlight;
        }
        
        public void ShowHighlight(TutorialUIHighlight highlightData)
        {
            if (string.IsNullOrEmpty(highlightData.uiElementPath))
            {
                Debug.LogWarning("[TutorialUIManager] UI element path is leeg!");
                return;
            }
            
            GameObject targetUI = FindUIElement(highlightData.uiElementPath);
            
            if (targetUI == null)
            {
                Debug.LogWarning($"[TutorialUIManager] UI element niet gevonden: {highlightData.uiElementPath}");
                return;
            }
            
            RectTransform targetRect = targetUI.GetComponent<RectTransform>();
            if (targetRect == null)
            {
                Debug.LogWarning($"[TutorialUIManager] UI element heeft geen RectTransform: {highlightData.uiElementPath}");
                return;
            }
            
            HideHighlight(highlightData.uiElementPath);
            
            TutorialUIHighlightInstance instance = new TutorialUIHighlightInstance
            {
                data = highlightData,
                targetRect = targetRect
            };
            
            if (highlightData.highlightType == TutorialHighlightType.Arrow || 
                highlightData.highlightType == TutorialHighlightType.ArrowAndPulse)
            {
                instance.arrowObject = Instantiate(arrowPrefab, tutorialCanvas.transform);
                instance.arrowObject.SetActive(true);
                
                if (!string.IsNullOrEmpty(highlightData.customText))
                {
                    TextMeshProUGUI text = instance.arrowObject.GetComponent<TextMeshProUGUI>();
                    if (text != null)
                    {
                        text.text = highlightData.customText;
                    }
                }
                
                StartCoroutine(AnimateArrow(instance));
            }
            
            if (highlightData.highlightType == TutorialHighlightType.Outline || 
                highlightData.highlightType == TutorialHighlightType.ArrowAndPulse)
            {
                instance.highlightObject = Instantiate(highlightPrefab, tutorialCanvas.transform);
                instance.highlightObject.SetActive(true);
                
                RectTransform highlightRect = instance.highlightObject.GetComponent<RectTransform>();
                highlightRect.position = targetRect.position;
                highlightRect.sizeDelta = targetRect.sizeDelta;
            }
            
            if (highlightData.pulseEffect)
            {
                StartCoroutine(AnimatePulse(instance));
            }
            
            if (highlightData.disableAfterClick && targetUI.GetComponent<Button>() != null)
            {
                Button button = targetUI.GetComponent<Button>();
                button.onClick.AddListener(() => HideHighlight(highlightData.uiElementPath));
            }
            
            activeHighlights[highlightData.uiElementPath] = instance;
            
            Debug.Log($"[TutorialUIManager] Highlight getoond voor: {highlightData.uiElementPath}");
        }
        
        public void HideHighlight(string uiElementPath)
        {
            if (activeHighlights.TryGetValue(uiElementPath, out TutorialUIHighlightInstance instance))
            {
                if (instance.arrowObject != null)
                {
                    Destroy(instance.arrowObject);
                }
                
                if (instance.highlightObject != null)
                {
                    Destroy(instance.highlightObject);
                }
                
                activeHighlights.Remove(uiElementPath);
                
                Debug.Log($"[TutorialUIManager] Highlight verwijderd voor: {uiElementPath}");
            }
        }
        
        public void HideAllHighlights()
        {
            foreach (var instance in activeHighlights.Values)
            {
                if (instance.arrowObject != null)
                {
                    Destroy(instance.arrowObject);
                }
                
                if (instance.highlightObject != null)
                {
                    Destroy(instance.highlightObject);
                }
            }
            
            activeHighlights.Clear();
            Debug.Log("[TutorialUIManager] Alle highlights verwijderd");
        }
        
        private IEnumerator AnimateArrow(TutorialUIHighlightInstance instance)
        {
            RectTransform arrowRect = instance.arrowObject.GetComponent<RectTransform>();
            Vector3 baseOffset = new Vector3(instance.data.arrowOffset.x, instance.data.arrowOffset.y, 0);
            
            while (instance.arrowObject != null && instance.targetRect != null)
            {
                float bounce = Mathf.Sin(Time.time * arrowBounceSpeed) * arrowBounceHeight;
                arrowRect.position = instance.targetRect.position + baseOffset + new Vector3(0, bounce, 0);
                
                yield return null;
            }
        }
        
        private IEnumerator AnimatePulse(TutorialUIHighlightInstance instance)
        {
            GameObject pulseTarget = instance.highlightObject != null ? instance.highlightObject : instance.arrowObject;
            
            if (pulseTarget == null)
                yield break;
            
            Vector3 originalScale = Vector3.one;
            
            while (pulseTarget != null)
            {
                float scale = 1f + (Mathf.Sin(Time.time * pulseSpeed) * 0.5f + 0.5f) * (pulseScale - 1f);
                pulseTarget.transform.localScale = originalScale * scale;
                
                yield return null;
            }
        }
        
        private GameObject FindUIElement(string path)
        {
            string[] pathParts = path.Split('/');
            GameObject current = null;
            
            foreach (Canvas canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (canvas.name == pathParts[0])
                {
                    current = canvas.gameObject;
                    break;
                }
            }
            
            if (current == null)
                return null;
            
            for (int i = 1; i < pathParts.Length; i++)
            {
                Transform child = current.transform.Find(pathParts[i]);
                if (child == null)
                    return null;
                
                current = child.gameObject;
            }
            
            return current;
        }
        
        private void OnDestroy()
        {
            HideAllHighlights();
        }
    }
    
    internal class TutorialUIHighlightInstance
    {
        public TutorialUIHighlight data;
        public RectTransform targetRect;
        public GameObject arrowObject;
        public GameObject highlightObject;
    }
}
