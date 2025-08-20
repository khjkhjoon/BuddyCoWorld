using UnityEngine;
using System.Collections;

namespace Benjathemaker
{
    public class ItemAnimation : MonoBehaviour
    {
        private bool isRotating = true;
        [SerializeField] private bool rotateX = true;
        [SerializeField] private bool rotateY = true;
        [SerializeField] private bool rotateZ = false;
        private float rotationSpeed = 90f; // Degrees per second

        private bool isFloating = true;
        private bool useEasingForFloating = true; // Separate toggle for floating ease
        private float floatHeight = 0.2f; // Max height displacement
        private float floatSpeed = 1f;

        private Vector3 initialPosition;
        private float floatTimer;

        private Vector3 initialScale;
        private Vector3 startScale;
        private Vector3 endScale;

        private bool isScaling = false;
        private bool useEasingForScaling = false; // Separate toggle for scaling ease
        private float scaleLerpSpeed = 1f; // Speed of scaling transition
        private float scaleTimer;

        void Start()
        {
            initialScale = transform.localScale;
            initialPosition = transform.position;

            // Adjust start and end scale based on initial scale
            startScale = initialScale;
            endScale = initialScale * (endScale.magnitude / startScale.magnitude);
        }

        void Update()
        {
            if (isRotating)
            {
                Vector3 rotationVector = new Vector3(
                    rotateX ? 1 : 0,
                    rotateY ? 1 : 0,
                    rotateZ ? 1 : 0
                );
                transform.Rotate(rotationVector * rotationSpeed * Time.deltaTime);
            }

            if (isFloating)
            {
                floatTimer += Time.deltaTime * floatSpeed;
                float t = Mathf.PingPong(floatTimer, 1f);
                if (useEasingForFloating) t = EaseInOutQuad(t);

                transform.position = initialPosition + new Vector3(0, t * floatHeight, 0);
            }

            if (isScaling)
            {
                scaleTimer += Time.deltaTime * scaleLerpSpeed;
                float t = Mathf.PingPong(scaleTimer, 1f); // Oscillates between 0 and 1

                if (useEasingForScaling)
                {
                    t = EaseInOutQuad(t);
                }

                transform.localScale = Vector3.Lerp(startScale, endScale, t);
            }
        }

        float EaseInOutQuad(float t)
        {
            return t < 0.5f ? 2 * t * t : 1 - Mathf.Pow(-2 * t + 2, 2) / 2;
        }
    }
}

