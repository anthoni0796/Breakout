using UnityEngine;

public class Bloque_Madera : Bloque
{
    protected override void Start()
    {
        resistencia = 3;
        base.Start();
    }

    public override void RebotarBola(Collision collision)
    {
        base.RebotarBola(collision);
    }
}