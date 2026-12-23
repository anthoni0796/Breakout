using UnityEngine;

public class MuestraSuscriptor : MonoBehaviour
{
    MuestraEventos subscriptor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        subscriptor = GetComponent<MuestraEventos>();
        subscriptor.EnCasoDeEspacioPresionado += MensajeEscuchadoPorElSubscritor;
    }

    private void MensajeEscuchadoPorElSubscritor(object sender, System.EventArgs e)
    {
        Debug.Log("El evento fue escuchado por el subscritor");
        subscriptor.EnCasoDeEspacioPresionado -= MensajeEscuchadoPorElSubscritor;
    }
}
