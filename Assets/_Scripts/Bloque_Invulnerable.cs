using UnityEngine;

public class Bloque_Invulnerable : Bloque
{
    public bool esInvulnerable = true;

    protected override void Start()
    {
        resistencia = 1;
    }

    void Update()
    {
        if (esInvulnerable)
        {
            resistencia = 1;
        }
    }
}