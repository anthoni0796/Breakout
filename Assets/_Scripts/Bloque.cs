using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Bloque : MonoBehaviour
{
    public int resistencia = 1;
    public Opciones opciones;
    public UnityEvent AumentarPuntaje;

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Bola")
        {
            RebotarBola(collision);
        }
    }

    public virtual void RebotarBola(Collision collision)
    {
        Vector3 direccion = collision.contacts[0].point - transform.position;
        direccion = direccion.normalized;

        collision.rigidbody.linearVelocity =
            collision.gameObject.GetComponent<Bola>().VelocidadBola * direccion;

        resistencia--;
    }

    protected virtual void Start()
    {
        switch (opciones.NivelDificultad)
        {
            case Opciones.dificultad.facil:
                resistencia += 0;
                break;

            case Opciones.dificultad.medio:
                resistencia += 1;
                break;

            case Opciones.dificultad.dificil:
                resistencia += 2;
                break;
        }
    }

    void Update()
    {
        if (resistencia <= 0)
        {
            AumentarPuntaje.Invoke();
            Destroy(this.gameObject);
        }
    }

    public virtual void RebotarBola()
    {

    }
}