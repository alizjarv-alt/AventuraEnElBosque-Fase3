using UnityEngine;
using System.Collections;

public class HalconVuelo : MonoBehaviour
{
    public Transform jugador;
    public float distanciaDeteccion = 3f;
    public float velocidadVuelo = 5f;
    public float tiempoDesaparicion = 6f;

    private Animator animator;
    private bool volando = false;

    void Start()
    {
        animator = GetComponent<Animator>();

        StartCoroutine(PrepararVuelo());
    }

    IEnumerator PrepararVuelo()
    {
        yield return new WaitForSeconds(2f);

        animator.SetTrigger("PrepararVuelo");
    }

    void Update()
    {
        if (volando) return;

        if (jugador != null &&
            Vector2.Distance(transform.position, jugador.position) <= distanciaDeteccion)
        {
            volando = true;
            animator.SetTrigger("Volar");

            StartCoroutine(SalirVolando());
        }
    }

    IEnumerator SalirVolando()
    {
        float tiempo = 0f;

        while (tiempo < tiempoDesaparicion)
        {
            transform.Translate(Vector3.right * velocidadVuelo * Time.deltaTime);
            tiempo += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }
}


