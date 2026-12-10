using UnityEngine;

// Controla al jugador (la esfera): movimiento con fisicas y recoleccion de monedas.
public class Movimiento : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 10f;

    [Header("Caida")]
    public float alturaMinima = -3f;   // si cae bajo esta altura, vuelve al ultimo checkpoint

    private Rigidbody rb;
    private Vector3 puntoReaparicion;
    private bool puedeMoverse = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        puntoReaparicion = transform.position;
    }

    private void FixedUpdate()
    {
        if (!puedeMoverse) return;

        float movimientoH = Input.GetAxis("Horizontal");
        float movimientoV = Input.GetAxis("Vertical");

        Vector3 dirMovimiento = new Vector3(movimientoH, 0.0f, movimientoV);
        rb.AddForce(dirMovimiento * velocidad);
    }

    private void Update()
    {
        // Red de seguridad: si el jugador se cae del escenario, reaparece
        if (transform.position.y < alturaMinima)
        {
            Reaparecer();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Coleccionable"))
        {
            other.gameObject.SetActive(false);
            GameManager.Instancia.MonedaRecogida(other.gameObject);
        }
    }

    // Lo usa la zona 2 para guardar un nuevo punto de reaparicion
    public void FijarPuntoReaparicion(Vector3 punto)
    {
        puntoReaparicion = punto;
    }

    public void Reaparecer()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = puntoReaparicion;
    }

    // Al ganar, el jugador se detiene y deja de responder al teclado
    public void Detener()
    {
        puedeMoverse = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}
