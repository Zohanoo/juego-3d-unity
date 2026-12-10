using UnityEngine;

// Hace girar la moneda sobre su eje vertical y la hace "flotar" suavemente.
public class Rotador : MonoBehaviour
{
    public float velocidadGiro = 120f;     // grados por segundo
    public float alturaFlotacion = 0.15f;  // cuanto sube y baja
    public float velocidadFlotacion = 2f;

    private Vector3 posicionInicial;
    private float desfase;

    void Start()
    {
        posicionInicial = transform.position;
        desfase = Random.Range(0f, 2f * Mathf.PI); // para que no floten todas sincronizadas
    }

    void Update()
    {
        // Giro alrededor del eje Y del mundo (como una moneda girando de canto)
        transform.Rotate(Vector3.up, velocidadGiro * Time.deltaTime, Space.World);

        // Flotacion con una onda seno
        float y = Mathf.Sin(Time.time * velocidadFlotacion + desfase) * alturaFlotacion;
        transform.position = posicionInicial + new Vector3(0f, y, 0f);
    }
}
