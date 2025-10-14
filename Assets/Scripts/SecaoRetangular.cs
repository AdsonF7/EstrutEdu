using EstrutEdu;
using System;
using UnityEngine;
using UnityEngine.UIElements;

public class SecaoRetangular : ISecao
{
    public string Nome => "Retangular";
    public float BaseSecao { get; set; }
    public float AlturaSecao { get; set; }
    public double Area => BaseSecao * AlturaSecao * Escala * Escala;

    public Vector2[] Pontos {
        get
        {
            return new Vector2[8]
            {
                new Vector2(-BaseSecao/2, -AlturaSecao/2),
                new Vector2(BaseSecao/2, -AlturaSecao/2),
                new Vector2(BaseSecao/2, -AlturaSecao/2),
                new Vector2(BaseSecao/2, AlturaSecao/2),
                new Vector2(BaseSecao/2, AlturaSecao/2),
                new Vector2(-BaseSecao/2, AlturaSecao/2),
                new Vector2(-BaseSecao/2, AlturaSecao/2),
                new Vector2(-BaseSecao/2, -AlturaSecao/2),
            };
        }
    }

    public float Escala { get; set; } = 1f;
    public double MomentoInerciaX => ((AlturaSecao * Escala) 
        * Math.Pow((BaseSecao * Escala), 3)) / 12.0;

    public double MomentoInerciaY => ((BaseSecao * Escala) 
        * Math.Pow((AlturaSecao * Escala), 3)) / 12.0;

    public double MenorMomentoInercia => (BaseSecao >= AlturaSecao)
        ? MomentoInerciaX
        : MomentoInerciaY;

    public Vector2[] PontosAuxiliares
    {
        get
        {
            return new Vector2[1] {
                new Vector2(
                0,
                0) };
        }
    }

    public Vector2 Direcao => (BaseSecao > AlturaSecao) 
        ? new Vector2(0, 1) 
        : new Vector2(1, 0);

    public string Info => $"BaseSecao: {(BaseSecao * 100 * Escala):F6}cm; AlturaSecao: {(AlturaSecao * 100 * Escala):F6}cm\nArea: {(Area * 10000):F6}cm²";
    public float BaseApoio => (BaseSecao > AlturaSecao)
        ? AlturaSecao
        : BaseSecao;
    public float AlturaApoio => (BaseSecao > AlturaSecao)
        ? BaseSecao
        : AlturaSecao;
    public float Perimetro => (BaseSecao * 2) + (AlturaSecao * 2);
    public int[] Triangulos(
        int[] indices, 
        int[] auxiliares, 
        bool invert)
    {
        int[] triangulos = new int[indices.Length * 3];
        for (int i = 0; i < indices.Length; i++)
        {
            triangulos[i * 3] = auxiliares[0];
            if (invert)
            {
                triangulos[(i * 3) + 2] = indices[i];
                triangulos[(i * 3) + 1] = indices[(i + 1) % indices.Length];
            }
            else
            {
                triangulos[(i * 3) + 1] = indices[i];
                triangulos[(i * 3) + 2] = indices[(i + 1) % indices.Length];
            }
        }
        return triangulos;
    }


    public float ParamA
    {
        get => BaseSecao;
        set => BaseSecao = value;
    }
    public float ParamB
    {
        get => AlturaSecao;
        set => AlturaSecao = value;
    }
    public float ParamC { get; set; }
    public float ParamD { get; set; }
    public float ParamE { get; set; }
    public SecaoRetangular() { }
    public SecaoRetangular(
        float paramA,
        float paramB,
        float paramC,
        float paramD,
        float paramE)
    {
        BaseSecao = paramA;
        AlturaSecao = paramB;
    }

}