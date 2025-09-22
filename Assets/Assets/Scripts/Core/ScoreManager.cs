using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager I { get; private set; }
    public int ScoreP1 { get; private set; }
    public int ScoreP2 { get; private set; }

    void Awake(){ if (I!=null){Destroy(gameObject);return;} I=this; DontDestroyOnLoad(gameObject); }

    public void AddScore(int playerIndex, int amount)
    { if(playerIndex==0) ScoreP1+=amount; else ScoreP2+=amount; }

    public int GetScore(int playerIndex)=> playerIndex==0?ScoreP1:ScoreP2;
    public void ResetAll(){ ScoreP1=ScoreP2=0; }
}
