using System.Collections;
using UnityEngine;

namespace SiWoC.Stackopolis.Rewards
{
    /// <summary>
    /// Scales this object up and back to its starting scale.
    /// </summary>
    public class ScalePulse : MonoBehaviour
    {
        [SerializeField] int pulseCount = 2;
        [SerializeField] float pulseScale = 1.25f;
        [SerializeField] float pulseHalfDuration = 0.121f;

        Vector3 baseScale = Vector3.one;
        Coroutine routine;

        void Awake()
        {
            baseScale = transform.localScale;
        }

        /// <summary>
        /// Plays the bounce from the starting scale. Call after the object is active.
        /// A later call restarts the bounce from the starting scale.
        /// </summary>
        public void Pulse()
        {
            if (routine != null)
                StopCoroutine(routine);

            transform.localScale = baseScale;
            routine = StartCoroutine(PulseRoutine());
        }

        void OnDisable()
        {
            if (routine != null)
            {
                StopCoroutine(routine);
                routine = null;
            }

            transform.localScale = baseScale;
        }

        IEnumerator PulseRoutine()
        {
            for (int i = 0; i < pulseCount; i++)
            {
                yield return Scale(baseScale, baseScale * pulseScale, pulseHalfDuration);
                yield return Scale(baseScale * pulseScale, baseScale, pulseHalfDuration);
            }

            transform.localScale = baseScale;
            routine = null;
        }

        IEnumerator Scale(Vector3 from, Vector3 to, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                transform.localScale = Vector3.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
                yield return null;
            }

            transform.localScale = to;
        }
    }
}
