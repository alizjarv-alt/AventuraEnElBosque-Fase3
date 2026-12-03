using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

namespace Template2DGamekit
{
    public sealed class AnimalPatrol : MonoBehaviour
    {
        [FormerlySerializedAs("velocidad")]
        public float speed = 2f;

        [FormerlySerializedAs("distanciaRecorrido")]
        public float patrolDistance = 3f;

        [FormerlySerializedAs("tiempoEspera")]
        public float waitDuration = 3f;

        private Rigidbody2D body;
        private SpriteRenderer spriteRenderer;
        private Vector2 startPosition;
        private int direction = 1;
        private bool isWaiting = true;

        private void Start()
        {
            body = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            startPosition = body.position;
            StartCoroutine(Patrol());
        }

        private void FixedUpdate()
        {
            if (body == null || isWaiting)
                return;

            body.velocity = new Vector2(direction * speed, 0f);
        }

        private IEnumerator Patrol()
        {
            while (true)
            {
                isWaiting = true;
                body.velocity = Vector2.zero;
                yield return new WaitForSeconds(waitDuration);

                isWaiting = false;
                direction = 1;
                if (spriteRenderer != null)
                    spriteRenderer.flipX = false;

                while (body.position.x < startPosition.x + patrolDistance)
                    yield return null;

                isWaiting = true;
                body.velocity = Vector2.zero;
                yield return new WaitForSeconds(waitDuration);

                isWaiting = false;
                direction = -1;
                if (spriteRenderer != null)
                    spriteRenderer.flipX = true;

                while (body.position.x > startPosition.x)
                    yield return null;
            }
        }
    }
}
