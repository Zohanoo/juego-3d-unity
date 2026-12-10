using UnityEngine;
using TMPro;

// Cuenta el tiempo de juego y lo muestra en pantalla. Se detiene al ganar.
public class Temporizador : MonoBehaviour
{
    public TMP_Text textoTiempo;

    private float tiempo = 0f;
    private bool corriendo = true;

    public float Tiempo => tiempo;

    void Update()
    {
        if (!corriendo) return;

        tiempo += Time.deltaTime;
        textoTiempo.text = Formatear(tiempo);
    }

    public void Detener()
    {
        corriendo = false;
        textoTiempo.text = Formatear(tiempo);
    }

    // Convierte segundos a formato mm:ss.d (ej: 01:23.4)
    public static string Formatear(float segundos)
    {
        int minutos = (int)(segundos / 60f);
        float resto = segundos % 60f;
        return string.Format("{0:00}:{1:00.0}", minutos, resto);
    }
}
