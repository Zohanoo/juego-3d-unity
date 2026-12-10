using UnityEngine;

// Obstaculo que va y viene entre su posicion inicial y un desplazamiento.
// Usa un Rigidbody cinematico para empujar correctamente al jugador.
[RequireComponent(typeof(Rigidbody))]
public class ObstaculoMovil : MonoBehaviour
{
    public Vector3 desplazamiento = new Vector3(6f, 0f, 0f);
    public float velocidad = 1f;   // ciclos de ida y vuelta (mas alto = mas rapido)

    private Rigidbody rb;
    private Vector3 puntoA;
    private Vector3 puntoB;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        puntoA = transform.position - desplazamiento;
        puntoB = transform.position + desplazamiento;
    }

    void FixedUpdate()
    {
        // PingPong va de 0 a 1 y vuelve; SmoothStep suaviza los extremos
        float t = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(Time.time * velocidad, 1f));
        rb.MovePosition(Vector3.Lerp(puntoA, puntoB, t));
    }
}
