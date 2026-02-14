using UnityEngine;
using UnityEngine.UI;

public class DebugPanel : MonoBehaviour
{
    public static DebugPanel Instance { get; private set; }
    public Text debugText;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            DontDestroyOnLoad(transform.parent.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Log(string message)
    {
        if (debugText != null)
        {
            debugText.text += message + "\n";
        }
    }
}
