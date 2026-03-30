using UnityEngine;
using System.Collections;

namespace FitRogue.Level
{
    public class LevelThemeApplier : MonoBehaviour
    {
        private UnityEngine.Camera targetCamera;
        private Color currentBackgroundColor;
        private Coroutine transitionCoroutine;

        private void Awake()
        {
            targetCamera = GetComponent<UnityEngine.Camera>();
            if (targetCamera == null)
                targetCamera = UnityEngine.Camera.main;
        }

        public void Apply(LevelTheme theme)
        {
            if (theme == null) return;

            if (transitionCoroutine != null)
                StopCoroutine(transitionCoroutine);

            transitionCoroutine = StartCoroutine(TransitionColors(theme));
        }

        private IEnumerator TransitionColors(LevelTheme theme)
        {
            float duration = 0.5f;
            float elapsed = 0f;

            Color startBg = targetCamera != null ? targetCamera.backgroundColor : Color.black;
            Color targetBg = theme.backgroundColor;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                if (targetCamera != null)
                {
                    targetCamera.backgroundColor = Color.Lerp(startBg, targetBg, t);
                }

                currentBackgroundColor = Color.Lerp(startBg, targetBg, t);
                yield return null;
            }

            if (targetCamera != null)
            {
                targetCamera.backgroundColor = targetBg;
            }
            currentBackgroundColor = targetBg;
            transitionCoroutine = null;
        }
    }
}
