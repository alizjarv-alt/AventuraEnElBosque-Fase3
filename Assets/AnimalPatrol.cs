using UnityEngine;

public class AnimalPatrol : MonoBehaviour
{
    public float velocidad = 2f;
    public float distanciaPatrulla = 3f;
    public bool mirarDerechaAlInicio = true;

    private Vector3 puntoInicial;
    private int direccion = 1;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        puntoInicial = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        transform.Translate(Vector2.right * direccion * velocidad * Time.deltaTime);

        if (transform.position.x >= puntoInicial.x + distanciaPatrulla)
        {
            direccion = -1;
            if (spriteRenderer != null) spriteRenderer.flipX = mirarDerechaAlInicio;
        }
        else if (transform.position.x <= puntoInicial.x - distanciaPatrulla)
        {
            direccion = 1;
            if (spriteRenderer != null) spriteRenderer.flipX = !mirarDerechaAlInicio;
        }
    }
}
