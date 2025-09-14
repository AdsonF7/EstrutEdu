using EstrutEdu;
using System;
using UnityEngine;

public class SecaoRetangular : ISecao
{
    public string Nome => "Retangular";
    public float BaseSecao { get; set; }
    public float AlturaSecao { get; set; }
    public double Area => BaseSecao * AlturaSecao;
    public double RaioGiracao => Math.Sqrt(MenorMomentoInercia / Area);
    public double MenorMomentoInercia => (BaseSecao > AlturaSecao) 
        ? (BaseSecao * Math.Pow(AlturaSecao, 3)) / 12.0
        : (AlturaSecao * Math.Pow(BaseSecao, 3)) / 12.0;
    public Vector2[] Pontos {
        get
        {
            return new Vector2[4]
            {
                new Vector2(-BaseSecao/2, -AlturaSecao/2),
                new Vector2(BaseSecao/2, -AlturaSecao/2),
                new Vector2(BaseSecao/2, AlturaSecao/2),
                new Vector2(-BaseSecao/2, AlturaSecao/2),
            };
        }
    }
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
        ? new Vector2(1, 0) 
        : new Vector2(0, 1);
    public string Info => $"BaseSecao: {BaseSecao}; AlturaSecao: {AlturaSecao}";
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