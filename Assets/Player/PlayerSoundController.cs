using UnityEngine;

public class PlayerSoundController : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip sonidoDisparo;
    public AudioClip sonidoMuerte;
    public AudioClip sonidoDaño;

    public void playDisparo()
    {
        audioSource.PlayOneShot(sonidoDisparo);
    }

    public void playMuerte()
    {
        audioSource.PlayOneShot(sonidoMuerte);
    }

    public void playDaño()
    {
        audioSource.PlayOneShot(sonidoDaño);
    }

}
