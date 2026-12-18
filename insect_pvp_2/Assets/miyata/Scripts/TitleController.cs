using UnityEngine;
using JetBrains.Annotations;
using UnityEngine.SceneManagement;

public class TitleController : MonoBehaviour
{

    public AudioClip StartTitl;
    public AudioClip title;
    public AudioClip click;
    public AudioSource play_SE;

    void Start()
    {

        play_SE = GetComponent<AudioSource>();
    }

    private void Awake()
    {
        Application.targetFrameRate = 60;
    }

    public void onClickStertButton()
    {
        
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameMode");
    }

    public void StartTitle()
    {
        
        play_SE.PlayOneShot(title);
    }
}
