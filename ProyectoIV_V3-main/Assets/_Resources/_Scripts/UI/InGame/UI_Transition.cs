using System.Collections;
using UnityEngine;

public class UI_Transition : MonoBehaviour
{
    public Canvas canvas;
    public RectTransform circleUI;
    public Transform worldTarget;

    [Header("Escalas")]
    public float initialScale = 40f;  // Escala inicial (muy grande)
    public float focusScale = 3f;     // Escala al enfocar el objetivo
    public float finalScale = 0f;     // Escala final (cerrarse completamente)

    [Header("Tiempos")]
    public float zoomInDuration = 0.5f;    // Duración del acercamiento inicial
    public float zoomCloseDuration = 0.6f; // Duración del cierre final
    public float waitDuration = 0.2f;      // Espera entre fases

    [Header("Posición Inicial")]
    public Vector2 initialPosition = new Vector2(0, 0); // Posición inicial fuera de pantalla

    [SerializeField]
    GameObject GameOver;

    public void PlayTransition()
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldTarget.position);

        if (screenPos.z <= 0)
        {
            Debug.LogWarning("El objetivo está detrás de la cámara.");
            return;
        }

        // Convertir a posición local del canvas
        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            screenPos,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : Camera.main,
            out localPos
        );

        // Establecer la posición inicial fuera de pantalla y escala muy grande
        circleUI.anchoredPosition = initialPosition;
        circleUI.localScale = Vector3.one * initialScale;
        circleUI.gameObject.SetActive(true);

        StartCoroutine(AnimateZoomInThenClose(localPos));
    }

    private IEnumerator AnimateZoomInThenClose(Vector2 targetPos)
    {
        // Fase 1: El círculo se acerca y reduce su tamaño con Ease-Out (desaceleración)
        float t = 0;
        while (t < zoomInDuration)
        {
            float normalized = t / zoomInDuration;
            float eased = Mathf.Sin(normalized * Mathf.PI * 0.5f); // Ease-Out (lento al principio, rápido al final)

            // Mover y reducir el tamaño del círculo
            circleUI.localScale = Vector3.Lerp(Vector3.one * initialScale, Vector3.one * focusScale, eased);
            circleUI.anchoredPosition = Vector2.Lerp(initialPosition, targetPos, eased);

            t += Time.deltaTime;
            yield return null;
        }
        circleUI.localScale = Vector3.one * focusScale;
        circleUI.anchoredPosition = targetPos;

        // Espera breve
        yield return new WaitForSeconds(waitDuration);

        // Fase 2: El círculo se cierra con Ease-In (aceleración)
        t = 0;
        while (t < zoomCloseDuration)
        {
            float normalized = t / zoomCloseDuration;
            float eased = 1f - Mathf.Cos(normalized * Mathf.PI * 0.5f); // Ease-In (rápido al principio, lento al final)

            // Aumentar el tamaño hasta cerrarse
            circleUI.localScale = Vector3.Lerp(Vector3.one * focusScale, Vector3.one * finalScale, eased);
            t += Time.deltaTime;
            yield return null;
        }

        // El círculo se cierra completamente (escala 0)
        circleUI.localScale = Vector3.one * finalScale;

        // Aquí podrías bloquear input, cambiar de escena, hacer fade, etc.
        GameOver.SetActive(true);
    }
}
