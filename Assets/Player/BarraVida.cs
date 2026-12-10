using UnityEngine;
using UnityEngine.UI;

public class BarraVida : MonoBehaviour
{
    public Image rellenoBarra;
    private TwinBee twinBee;
    private float vidaMaxima;

    private void Start()
    {
        twinBee = GameObject.Find("Player").GetComponent<TwinBee>();
        vidaMaxima = twinBee.vidaPlayer;
    }

    private void Update()
    {
        rellenoBarra.fillAmount = twinBee.vidaPlayer / vidaMaxima;
    }
}
