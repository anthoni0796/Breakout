using TMPro;
using UnityEngine;

public class Puntaje : MonoBehaviour
{
    public Transform transformPuntajeAlto;
    public Transform transformPuntajeActual;
    public TMP_Text textoPuntajeAlto;
    public TMP_Text textoActual;
    public PuntajeAlto PuntajeAltoSO;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transformPuntajeActual = GameObject.Find("PuntajeActual").transform;
        transformPuntajeAlto = GameObject.Find("PuntajeAlto").transform;
        textoActual = transformPuntajeActual.GetComponent<TMP_Text>();
        textoPuntajeAlto = transformPuntajeAlto.GetComponent<TMP_Text>();
      //  if (PlayerPrefs.HasKey("PuntajeAlto"))
       // {
            //puntajeAlto = PlayerPrefs.GetInt("PuntajeAlto");
        
       // }
        PuntajeAltoSO.Cargar();
        textoPuntajeAlto.text = $"PuntajeAlto: {PuntajeAltoSO.puntajeAlto}";
        PuntajeAltoSO.puntaje = 0;
    }

    private void FixedUpdate()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        textoActual.text = $"PuntajeActual: {PuntajeAltoSO.puntaje}";
        if (PuntajeAltoSO.puntaje > PuntajeAltoSO.puntajeAlto)
        {
            PuntajeAltoSO.puntajeAlto = PuntajeAltoSO.puntaje;
            textoPuntajeAlto.text = $"PuntajeAlto: {PuntajeAltoSO.puntajeAlto}";
            PuntajeAltoSO.Guardar();
            //PlayerPrefs.SetInt("PuntajeAlto", PuntajeAltoSO.puntaje);
        }
    }

    public void AumentarPuntaje(int puntos)
    {
        PuntajeAltoSO.puntaje += puntos;
    }
}
