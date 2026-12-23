using UnityEngine;
using UnityEngine.UI;

public class DropDownDificultad : MonoBehaviour
{
  public Opciones opciones;
  private Dropdown dificultad;

  private void start()
    {
        dificultad = GetComponent<Dropdown>();
        dificultad.onValueChanged.AddListener(delegate { opciones.CambiarDifultad(dificultad.value); });
    }


}
