using System.Collections.Generic;
using UnityEngine;

public class AdministradorDePersistencia : MonoBehaviour
{
    public List<PuntajePersistente> ObjetosGuardar;

    public void OnEnable()
    {
        for (int i = 0; i < ObjetosGuardar.Count; i++)
        {
            var so = ObjetosGuardar[i];
            so.Cargar();
        }
    }

    public void OnDisable()
    {
        for (int i = 0; i < ObjetosGuardar.Count; i++)
        {
            var so = ObjetosGuardar[i];
            so.Guardar();
        }
    }

}
