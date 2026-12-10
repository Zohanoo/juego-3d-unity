using System.Collections;
using UnityEngine;

// Puerta que bloquea el paso a la zona 2. Al abrirse baja hasta quedar bajo el suelo.
public class Puerta : MonoBehaviour
{
    public float distanciaBajada = 2.2f;
    public float duracion = 1.5f;
    public Color colorAbierta = new Color(0.2f, 1f, 0.4f);

    private bool abierta = false;

    public void Abrir()
    {
        if (abierta) return;
        abierta = true;
        StartCoroutine(AnimarApertura());
    }

    private IEnumerator AnimarApertura()
    {
        // Cambia a verde para indicar que ya se puede pasar
        Renderer rend = GetComponent<Renderer>();
        rend.material.SetColor("_BaseColor", colorAbierta);
        rend.material.SetColor("_EmissionColor", colorAbierta * 2f);

        Vector3 inicio = transform.position;
        Vector3 fin = inicio + Vector3.down * distanciaBajada;
        float t = 0f;

        while (t < duracion)
        {
            t += Time.deltaTime;
            float progreso = Mathf.SmoothStep(0f, 1f, t / duracion);
            transform.position = Vector3.Lerp(inicio, fin, progreso);
            yield return null;
        }

        // Ya no estorba: se apaga el collider y se oculta
        GetComponent<Collider>().enabled = false;
        gameObject.SetActive(false);
    }
}
