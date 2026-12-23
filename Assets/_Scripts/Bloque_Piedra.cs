using UnityEngine;

public class Bloque_Piedra : Bloque
{
    protected override void Start()
    {
        resistencia = 5;
        base.Start();
    }

    public override void RebotarBola(Collision collision)
    {
        base.RebotarBola(collision);
    }
}