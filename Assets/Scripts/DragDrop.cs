using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragDrop : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    [SerializeField] private Canvas canvas;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    public static GameObject itemBeingDragged;
    private Vector3 startPosition;
    private Transform startParent;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        // Tự động tìm Canvas ở cha nếu chưa kéo thả trong Inspector
        if (canvas == null)
        {
            canvas = GetComponentInParent<Canvas>();
        }

        // Nếu vẫn không tìm thấy, log warning
        if (canvas == null)
        {
            Debug.LogWarning("Canvas not found for DragDrop on " + gameObject.name);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Debug.Log("OnBeginDrag: " + gameObject.name);

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0.6f;
            canvasGroup.blocksRaycasts = false;
        }

        startPosition = transform.position;
        startParent = transform.parent;

        if (canvas != null)
        {
            transform.SetParent(canvas.transform);
        }

        itemBeingDragged = gameObject;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (canvas != null && rectTransform != null)
        {
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }
        else if (rectTransform != null)
        {
            rectTransform.anchoredPosition += eventData.delta;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("OnEndDrag: " + gameObject.name);

        // Kiểm tra canvas != null TRƯỚC khi sử dụng
        if (canvas != null && transform.parent == canvas.transform)
        {
            transform.SetParent(startParent);
            transform.position = startPosition;
        }

        // Khôi phục visual
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
        }

        // Set null ở cuối cùng
        itemBeingDragged = null;
    }
}