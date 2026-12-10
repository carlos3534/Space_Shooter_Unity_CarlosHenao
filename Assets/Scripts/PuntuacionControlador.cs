using UnityEngine;
using UnityEngine.Events;

public class PuntuacionControlador : MonoBehaviour
{
    public UnityEvent cambioPuntaje;
    public int puntaje { get; private set; }

    public void addPuntaje(int cantidad)
    {
        puntaje += cantidad;
        cambioPuntaje.Invoke();
    }
}
