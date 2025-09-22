using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }   
    public GameConfig config;                           
    public bool IsPaused { get; private set; }

    private void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
    }
}
