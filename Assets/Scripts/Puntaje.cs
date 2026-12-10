using TMPro;
using UnityEngine;

public class Puntaje : MonoBehaviour
{
    [SerializeField] private PuntuacionControlador controlador;
    [SerializeField] private TextMeshProUGUI texto;

    private void OnEnable() { controlador.cambioPuntaje.AddListener(Actualizar); }
    private void OnDisable() { controlador.cambioPuntaje.RemoveListener(Actualizar); }

    private void Actualizar()
    {
        Debug.Log("Actualizando texto: " + controlador.puntaje);
        texto.text = "Puntos: " + controlador.puntaje;
    }

    private void Start()
    {
        Actualizar();
    }
}
