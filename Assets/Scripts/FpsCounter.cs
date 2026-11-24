using UnityEngine;
using UnityEngine.InputSystem;

// Muestra los FPS en una esquina. SOLO PARA PROBAR.
// En el editor, F1 limita el juego a 10 FPS para simular un ordenador lento.
public class FpsCounter : MonoBehaviour
{
    float fps;        // FPS suavizados
    GUIStyle style;

    void Update()
    {
        if (Time.unscaledDeltaTime > 0f)
            fps = Mathf.Lerp(fps, 1f / Time.unscaledDeltaTime, 0.1f); // media para que no salte

        Keyboard kb = Keyboard.current;
        if (kb != null && kb.f1Key.wasPressedThisFrame)
            Application.targetFrameRate = (Application.targetFrameRate == 10) ? -1 : 10;
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontSize = 28;
            style.normal.textColor = Color.yellow;
        }
        GUI.Label(new Rect(10, Screen.height - 50, 300, 40), Mathf.RoundToInt(fps) + " FPS", style);
    }
}