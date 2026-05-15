using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData instance;

    public int health = 3;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}