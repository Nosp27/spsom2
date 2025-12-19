using UnityEngine;
using UnityEngine.SceneManagement;

public class TotalGameManager : MonoBehaviour
{
    private static TotalGameManager C;

    private void Awake()
    {
        C = this;
        DontDestroyOnLoad(this);
    }

    public void LoadScene(string name)
    {
        SceneManager.LoadScene(name);
    }
}
