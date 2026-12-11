using UnityEngine;

public class EnemySoundController : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip sonidoDisparoEnemigo;
    public AudioClip sonidoMuerteEnemigo;


    public void playDisparoEnemigo()
    {
        audioSource.PlayOneShot(sonidoDisparoEnemigo);
    }

    public void playMuerteEnemigo()
    {
        audioSource.PlayOneShot(sonidoMuerteEnemigo);
    }


}
