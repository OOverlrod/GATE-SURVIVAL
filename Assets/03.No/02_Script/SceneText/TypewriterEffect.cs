using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

namespace Seokmin
{
    public class TypewriterEffect : MonoBehaviour
    {
        public TMP_Text textComponent;
        public Button actionButton; // 인스펙터에서 버튼 오브젝트를 연결해주세요.
        private CanvasGroup buttonCanvasGroup;

        public float textSpeed = 0.05f;
        public float fadeDuration = 0.5f;

        void Start()
        {
            buttonCanvasGroup = actionButton.GetComponent<CanvasGroup>();
            if (buttonCanvasGroup == null)
            {
                buttonCanvasGroup = actionButton.gameObject.AddComponent<CanvasGroup>();
            }

            // 초기화: 버튼 투명도를 0으로 설정
            buttonCanvasGroup.alpha = 0f;

            StartCoroutine(PlayStorySequence());
        }

        IEnumerator PlayStorySequence()
        {
            // 1. 텍스트 타자기 효과
            textComponent.maxVisibleCharacters = 0;
            string fullText = textComponent.text;

            for (int i = 0; i <= fullText.Length; i++)
            {
                textComponent.maxVisibleCharacters = i;
                yield return new WaitForSeconds(textSpeed);
            }

            // 2. 버튼 페이드 인(Fade-in) 효과
            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                buttonCanvasGroup.alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
                yield return null;
            }
            buttonCanvasGroup.alpha = 1f;
        }
    }
}
