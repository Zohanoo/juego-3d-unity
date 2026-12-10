using UnityEngine;
using UnityEngine.UI;

public class movimiento : MonoBehaviour
{
    private Rigidbody rb;
    private float velocidad = 10;
    private int contador_coleccionables = 0;
    public Text puntaje;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        float movimientoH = Input.GetAxis("Horizontal");
        float movimientoV = Input.GetAxis("Vertical");

        Vector3 dirMovimiento = new Vector3(movimientoH, 0.0f, movimientoV);
        rb.AddForce(dirMovimiento * velocidad);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Coleccionable"))
        {
            other.gameObject.SetActive(false);
            contador_coleccionables++;
            Debug.Log("Recogidos: " + contador_coleccionables);
            puntaje.text = contador_coleccionables.ToString();
        }
    }
}