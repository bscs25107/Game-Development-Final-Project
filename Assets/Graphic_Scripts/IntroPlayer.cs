using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Video;

public class IntroPlayer : MonoBehaviour
{
    public VideoPlayer video;
    public AudioSource music;
    public GameObject intro, opening, mainMenu;
    public CRTOverlay crt;
    int stage;   // 0 = video, 1 = opening, 2 = menu

    void Start()
    {
        intro.SetActive(true);
        opening.SetActive(false);
        mainMenu.SetActive(false);
        video.loopPointReached += _ => ShowOpening();
        video.errorReceived += (_, msg) => { Debug.LogWarning(msg); ShowOpening(); };
        music.Play();
    }

    void Update()
    {
        if (Time.timeSinceLevelLoad < 1f) return;
        bool tap = Pointer.current != null && Pointer.current.press.wasPressedThisFrame;
        bool key = Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;
        if (!tap && !key) return;

        if (stage == 0) ShowOpening();
        else if (stage == 1) ShowMenu();
    }

    void ShowOpening()
    {
        if (stage != 0) return;
        stage = 1;
        video.Stop();
        intro.SetActive(false);
        opening.SetActive(true);
        crt.Burst();
    }

    void ShowMenu()
    {
        stage = 2;
        opening.SetActive(false);
        mainMenu.SetActive(true);
        crt.Burst();
    }
}