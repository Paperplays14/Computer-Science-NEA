using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;

    public void Awake()
    {
        Instance = this;
    }
}
