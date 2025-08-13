using UnityEngine;
using UnityEngine.UI;

public class CanvasCode : MonoBehaviour
{
    public GameObject brushPrefab;
    public RectTransform canvasRect;
    public float brushSize = 20f;
    public float colorChangeSpeed = 0.001f;
    private float hue;
    public bool canPaint = false;

    void Update()
    {
        if (!canPaint)
        {
            return;
        }

        hue += Time.deltaTime * colorChangeSpeed;
        if (hue > 1f) hue -= 1f;
        Color currentColor = Color.HSVToRGB(hue, 1f, 1f);
        Vector2 pos;
        if (Input.touchCount > 0)
        {
            pos = Input.GetTouch(0).position;
        }
        else
        {
            pos = Input.mousePosition;
        }
        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, pos, null, out localPos);
        localPos.x = Mathf.Clamp(localPos.x, canvasRect.rect.xMin, canvasRect.rect.xMax);
        localPos.y = Mathf.Clamp(localPos.y, canvasRect.rect.yMin, canvasRect.rect.yMax);
        if (Input.GetMouseButton(0) || Input.touchCount > 0)
        {
            GameObject brushMark = Instantiate(brushPrefab, canvasRect);
            RectTransform rt = brushMark.GetComponent<RectTransform>();
            rt.anchoredPosition = localPos;
            rt.sizeDelta = new Vector2(brushSize, brushSize);
            Image img = brushMark.GetComponent<Image>();
            img.color = currentColor;
        }
    }
    public void ClearCanvas()
    {
        for (int i = canvasRect.childCount - 1; i >= 0; i--)
        {
            Destroy(canvasRect.GetChild(i).gameObject);
        }
    }
    public void TogglePainting()
    {
        canPaint = !canPaint;
    }
}