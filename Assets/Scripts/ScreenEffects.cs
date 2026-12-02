using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenEffects : MonoBehaviour
{
    public static ScreenEffects Instance;

    [Header("Flash Vermelho")]
    public Image redFlashImage;
    public float flashDuration = 0.4f;
    public float flashMaxAlpha = 0.6f;

    [Header("Shake da Câmera")]
    public Transform cameraTransform;
    public float shakeDuration = 0.35f;
    public float shakeMagnitude = 0.05f;

    [Header("Som de Dor")]
    public AudioSource painAudio;

    private Vector3 cameraOriginalPos;
    private Coroutine flashCoroutine;
    private Coroutine shakeCoroutine;

    void Awake()
    {
        Instance = this;
        if (cameraTransform != null)
            cameraOriginalPos = cameraTransform.localPosition;
    }

    public void OnPlayerHurt()
    {
        if (redFlashImage != null)
        {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(FlashRoutine());
        }

        if (cameraTransform != null)
        {
            if (shakeCoroutine != null) StopCoroutine(shakeCoroutine);
            shakeCoroutine = StartCoroutine(ShakeRoutine());
        }

        if (painAudio != null) painAudio.Play();
    }

    IEnumerator FlashRoutine()
    {
        float elapsed = 0f;
        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / flashDuration;
            float alpha = Mathf.Lerp(flashMaxAlpha, 0, t);
            redFlashImage.color = new Color(1, 0, 0, alpha);
            yield return null;
        }
        redFlashImage.color = new Color(1, 0, 0, 0);
    }

    IEnumerator ShakeRoutine()
    {
        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;
            float t = 1 - (elapsed / shakeDuration);
            Vector3 offset = Random.insideUnitSphere * shakeMagnitude * t;
            cameraTransform.localPosition = cameraOriginalPos + offset;
            yield return null;
        }
        cameraTransform.localPosition = cameraOriginalPos;
    }
}