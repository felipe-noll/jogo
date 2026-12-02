using UnityEngine;

public class FloatingTextManager : MonoBehaviour
{
    public static FloatingTextManager Instance;

    public GameObject floatingTextPrefab;
    public Canvas canvas;

    void Awake()
    {
        Instance = this;
    }

    public void Show(string message, Color color, Vector3 worldPos)
    {
        if (Camera.main == null || canvas == null || floatingTextPrefab == null) return;

        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);
        if (screenPos.z < 0) return; // atrás da câmera

        GameObject go = Instantiate(floatingTextPrefab, canvas.transform);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.position = screenPos;

        FloatingText ft = go.GetComponent<FloatingText>();
        ft.Init(message, color, screenPos);
    }
}