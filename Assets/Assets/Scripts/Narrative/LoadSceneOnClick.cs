using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class LoadSceneOnClick : MonoBehaviour
{
    [SerializeField] private string sceneName;
    private Button b;
    void Start()
    {
        b = GetComponent<Button>();
        b.onClick.AddListener(() => SceneManager.LoadScene(sceneName));
    }
}
