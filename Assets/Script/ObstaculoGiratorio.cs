using UnityEngine;

// Barra que gira sobre su eje vertical (tipo molinete). Rigidbody cinematico.
[RequireComponent(typeof(Rigidbody))]
public class ObstaculoGiratorio : MonoBehaviour
{
    public float gradosPorSegundo = 60f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    void FixedUpdate()
    {
        Quaternion giro = Quaternion.Euler(0f, gradosPorSegundo * Time.fixedDeltaTime, 0f);
        rb.MoveRotation(rb.rotation * giro);
    }
}
