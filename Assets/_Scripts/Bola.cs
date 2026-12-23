using System;
using UnityEngine;
using UnityEngine.Events;

public class Bola : MonoBehaviour
{
    bool isGameStarted;
    [SerializeField] public float VelocidadBola = 10.0f;
    public Opciones opciones;
    Vector3 ultimaPosicion = Vector3.zero;
    Vector3 direccion = Vector3.zero;
    Rigidbody rigidBody;
    private ControlBordes control;
    public UnityEvent BolaDestruida;

    private void Awake()
    {
        control = GetComponent < ControlBordes>();
    }
    void Start()
    {
        isGameStarted = false;

        switch (opciones.NivelDificultad)
        {
            case Opciones.dificultad.facil:
                VelocidadBola = opciones.velocidadBola;
                break;

            case Opciones.dificultad.medio:
                VelocidadBola = opciones.velocidadBola * 1.25f;
                break;

            case Opciones.dificultad.dificil:
                VelocidadBola = opciones.velocidadBola * 1.5f;
                break;
        }

        Vector3 posicionInicial =
            GameObject.FindGameObjectsWithTag("Jugador")[0].transform.position;

        posicionInicial.y += 3;

        this.transform.position = posicionInicial;

        this.transform.SetParent(
            GameObject.FindGameObjectsWithTag("Jugador")[0].transform
        );

        rigidBody = this.gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (control.salioAbajo)
        {
            BolaDestruida.Invoke();
            Destroy(this.gameObject);
        }
        if (control.salioArriba)
        {
            direccion = transform.position - ultimaPosicion;
            Debug.Log("La bola toco el borde superior");
            direccion.y *= -1;
            direccion = direccion.normalized;
            rigidBody.linearVelocity = VelocidadBola * direccion;
            control.salioArriba = false;
            control.enabled = false;
            Invoke("HabilitarControl", 0.5f);
        }
        if (control.salioDerecha)
        {
            direccion = transform.position - ultimaPosicion;
            Debug.Log("La bola toco el borde derecho");
            direccion.x *= -1;
            direccion = direccion.normalized;
            rigidBody.linearVelocity = VelocidadBola * direccion;
            control.salioDerecha = false;
            control.enabled = false;
            Invoke("HabilitarControl", 0.5f);
        }
        if (control.salioIzquierda)
        {
            direccion = transform.position - ultimaPosicion;
            Debug.Log("La bola toco el borde izquierdo");
            direccion.x *= -1;
            direccion = direccion.normalized;
            rigidBody.linearVelocity = VelocidadBola * direccion;
            control.salioIzquierda = false;
            control.enabled = false;
            Invoke("HabilitarControl", 0.5f);
        }

        if (Input.GetKey(KeyCode.Space) || Input.GetButton("Submit"))


        {
            if (!isGameStarted)
            {
                isGameStarted = true;
                this.transform.SetParent(null);
                GetComponent<Rigidbody>().linearVelocity = VelocidadBola * Vector3.up;
            }
        }
    }

    private void HabilitarControl()
    {
        control.enabled = true;
    }

    private void FixedUpdate()
    {
        ultimaPosicion = transform.position;
    }

    public void LateUpdate()
    {
        if (direccion != Vector3.zero) direccion = Vector3.zero;

    }
}
