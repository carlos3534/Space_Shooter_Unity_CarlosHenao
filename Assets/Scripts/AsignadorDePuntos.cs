using UnityEngine;

public class AsignadorDePuntos : MonoBehaviour
{
    [SerializeField] private int puntajeMuerte;

    private PuntuacionControlador puntuacionControlador;

    private void Awake()
    {
        puntuacionControlador = FindAnyObjectByType<PuntuacionControlador>();
    }

    public void contadorPuntuacion()
    {
        Debug.Log("Sumando " + puntajeMuerte);
        puntuacionControlador.addPuntaje(puntajeMuerte);
    }

}
