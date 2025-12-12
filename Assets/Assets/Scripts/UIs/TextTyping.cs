using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;

public class TextTyping : MonoBehaviour
{
    private TextMeshProUGUI textUI;

    private IEnumerator CurrentTypeCoro;
    
    
    void Awake()
    {
        textUI = GetComponent<TextMeshProUGUI>();
    }

    public void Type(string text)
    {
        if (CurrentTypeCoro != default)
        {
            StopCoroutine(CurrentTypeCoro);
        }
        
        CurrentTypeCoro = TypeCoro(text);
        StartCoroutine(CurrentTypeCoro);
    }

    private IEnumerator TypeCoro(string text)
    {
        StringBuilder sb = new StringBuilder(text.Length);
        textUI.text = "";
        
        bool maintBlock = false;
        int chIdx = 0;
        while (chIdx < text.Length)
        {
            var ch = text[chIdx];
            if (ch == '<')
            {
                maintBlock = true;
            }
            else if (ch == '>')
            {
                maintBlock = false;
            }
            
            sb.Append(ch);
            textUI.text = sb.ToString();
            chIdx++;
            
            if (maintBlock)
            {
                yield return 0;
            } else
            {
                var sleepTime = Mathf.Lerp(0, 0.06f, Random.value);
                yield return new WaitForSecondsRealtime(sleepTime);
            }
        }
    }
}
