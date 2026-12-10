using UnityEngine;

// Trigger invisible que detecta cuando el jugador entra a la zona 2.
public class ZonaTrigger : MonoBehaviour
{
    public int numeroZona = 2;
    public Transform puntoReaparicion;

    private bool activado = false;

    private void OnTriggerEnter(Collider other)
    {
        if (activado) return;

        Movimiento jugador = other.GetComponent<Movimiento>();
        if (jugador == null) return;

        activado = true;
        jugador.FijarPuntoReaparicion(puntoReaparicion.position);
        GameManager.Instancia.EntrarZona(numeroZona);
    }
}
