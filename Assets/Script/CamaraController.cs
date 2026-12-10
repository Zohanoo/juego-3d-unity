using UnityEngine;

public class CamaraController : MonoBehaviour
{
    public GameObject jugador;
    private Vector3 offset;

    void Start()
    {
        // Distancia inicial entre la cámara y el jugador
        offset = transform.position - jugador.transform.position;
    }

    private void LateUpdate()
    {
        // La cámara siempre mantiene esa distancia
        transform.position = jugador.transform.position + offset;
    }
}