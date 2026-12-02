using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    public TextMeshProUGUI text;
    public float floatDistance = 100f;
    public float lifetime = 1.2f;

    private Vector3 startScreenPos;
    private Color originalColor;
    private float elapsed = 0f;

    public void Init(string message, Color color, Vector3 screenPos)
    {
        text.text = message;
        text.color = color;
        originalColor = color;
        startScreenPos = screenPos;
        transform.position = screenPos;
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        float t = elapsed / lifetime;

        if (t >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = startScreenPos + Vector3.up * (floatDistance * t);
        text.color = new Color(originalColor.r, originalColor.g, originalColor.b, 1 - t);
    }
}