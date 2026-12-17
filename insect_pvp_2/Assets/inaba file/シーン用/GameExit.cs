using UnityEngine;

public class GameExit : MonoBehaviour
{
    void Awake()
    {
        // シーンが切り替わってもオブジェクトを残す
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
}