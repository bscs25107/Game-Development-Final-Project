using UnityEngine;

public class MenuButtons : MonoBehaviour
{
    public GameObject[] screens;
    public CRTOverlay crt;

    public void Open(GameObject screen)
    {
        foreach (var s in screens) s.SetActive(s == screen);
        crt.Burst();
    }

    public void Quit() => Application.Quit();   // only works in a build
}