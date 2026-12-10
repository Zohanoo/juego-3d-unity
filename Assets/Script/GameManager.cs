using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Cerebro del juego: cuenta monedas, abre la puerta, controla la UI y la victoria.
public class GameManager : MonoBehaviour
{
    public static GameManager Instancia;

    [Header("Monedas por zona")]
    public Transform monedasZona1;
    public Transform monedasZona2;

    [Header("Referencias")]
    public Movimiento jugador;
    public Puerta puerta;
    public Temporizador temporizador;

    [Header("UI")]
    public TMP_Text textoMonedas;
    public TMP_Text textoObjetivo;
    public TMP_Text textoAviso;
    public CanvasGroup grupoAviso;
    public GameObject panelVictoria;
    public TMP_Text textoVictoria;
    public TMP_Text textoDetalleVictoria;

    private int totalZona1;
    private int totalZona2;
    private int recogidasZona1 = 0;
    private int recogidasZona2 = 0;
    private int zonaActual = 1;
    private bool juegoTerminado = false;
    private Coroutine avisoActual;

    private int TotalMonedas => totalZona1 + totalZona2;
    private int MonedasRecogidas => recogidasZona1 + recogidasZona2;

    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        totalZona1 = monedasZona1.childCount;
        totalZona2 = monedasZona2.childCount;

        panelVictoria.SetActive(false);
        grupoAviso.alpha = 0f;

        ActualizarUI();
        MostrarAviso("Recoge todas las monedas de la Zona 1 para abrir la puerta");
    }

    void Update()
    {
        // Reiniciar el nivel en cualquier momento con R
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void MonedaRecogida(GameObject moneda)
    {
        if (juegoTerminado) return;

        if (moneda.transform.IsChildOf(monedasZona1))
        {
            recogidasZona1++;
            if (recogidasZona1 == totalZona1)
            {
                puerta.Abrir();
                MostrarAviso("¡Puerta abierta! Cruza la pasarela");
            }
        }
        else
        {
            recogidasZona2++;
        }

        ActualizarUI();

        // Condicion de victoria: todas las monedas del juego recogidas
        if (MonedasRecogidas == TotalMonedas)
        {
            Ganar();
        }
    }

    public void EntrarZona(int zona)
    {
        zonaActual = zona;
        ActualizarUI();
        MostrarAviso("Zona " + zona + ": ¡cuidado con los obstaculos moviles!");
    }

    private void Ganar()
    {
        juegoTerminado = true;
        temporizador.Detener();
        jugador.Detener();

        // Activacion programada del mensaje de victoria
        textoVictoria.text = "¡Ganaste! Monedas recolectadas: " + MonedasRecogidas;
        textoDetalleVictoria.text = "Tiempo: " + Temporizador.Formatear(temporizador.Tiempo)
                                  + "\n<size=70%>Presiona R para jugar de nuevo</size>";
        panelVictoria.SetActive(true);
    }

    private void ActualizarUI()
    {
        textoMonedas.text = MonedasRecogidas + " / " + TotalMonedas;

        if (zonaActual == 1)
        {
            if (recogidasZona1 < totalZona1)
                textoObjetivo.text = "ZONA 1  ·  Monedas para abrir la puerta: " + (totalZona1 - recogidasZona1);
            else
                textoObjetivo.text = "ZONA 1  ·  ¡Puerta abierta! Avanza al norte";
        }
        else
        {
            textoObjetivo.text = "ZONA 2  ·  Monedas restantes: " + (totalZona2 - recogidasZona2);
        }
    }

    private void MostrarAviso(string mensaje)
    {
        if (avisoActual != null) StopCoroutine(avisoActual);
        avisoActual = StartCoroutine(AvisoTemporal(mensaje));
    }

    // Muestra un mensaje al centro, lo mantiene y luego lo desvanece
    private IEnumerator AvisoTemporal(string mensaje)
    {
        textoAviso.text = mensaje;
        grupoAviso.alpha = 1f;
        yield return new WaitForSeconds(2.5f);

        float t = 0f;
        while (t < 0.6f)
        {
            t += Time.deltaTime;
            grupoAviso.alpha = 1f - t / 0.6f;
            yield return null;
        }
        grupoAviso.alpha = 0f;
    }
}
