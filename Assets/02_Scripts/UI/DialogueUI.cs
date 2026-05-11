using UnityEngine;
using TMPro;
using System.Collections;

namespace AI.UI
{
    public class DialogueUI : MonoBehaviour
    {
        public static DialogueUI Instance { get; private set; }

        public GameObject panel;
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI contentText;
        public float typingSpeed = 0.05f;

        private Coroutine typingCoroutine;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            panel.SetActive(false);
        }

        public void ShowMessage(string sender, string message, Color color)
        {
            panel.SetActive(true);
            nameText.text = sender;
            nameText.color = color;
            
            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            typingCoroutine = StartCoroutine(TypeText(message));
        }

        private IEnumerator TypeText(string message)
        {
            contentText.text = "";
            foreach (char c in message.ToCharArray())
            {
                contentText.text += c;
                yield return new WaitForSeconds(typingSpeed);
            }
            
            yield return new WaitForSeconds(3f);
            panel.SetActive(false);
        }
    }
}
