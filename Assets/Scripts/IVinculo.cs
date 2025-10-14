using UnityEngine;

public interface IVinculo
{
    public string Nome { get; }
    public float Altura { get; }
    public float AlturaSecao { get; set; }
    public float BaseSecao { get; set; }
    public string VinculoTopo { get; }
    public string VinculoBase { get; }
}