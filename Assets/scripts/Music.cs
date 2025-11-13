using UnityEngine;

public class Music : MonoBehaviour
{
    public GameObject btnMusicOn;

    public void MusicOff ()
    {
        btnMusicOn.SetActive(false);
        Main.Music -= 1;
    }
    public void MusicOn()
    {
        btnMusicOn.SetActive(true);
        Main.Music += 1;
    }
    void Start()
    {
        if(Main.Music == 0) { btnMusicOn.SetActive(true); }
        else { btnMusicOn.SetActive(false); }
    }   
}
