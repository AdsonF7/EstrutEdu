using EstrutEdu;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class SecaoCircular : ISecao
{
    const int DIVISOES = 16;
    public string Nome => "Circular";
    public float Diametro { get; set; }
    
    public double Area => Math.PI * Math.Pow((Diametro * Escala) / 2, 2);
    
    public Vector2[] Pontos
    {
        get
        {
            var pontos = new Vector2[DIVISOES + 1];
            var angulo = Mathf.PI * 2 / DIVISOES;
            for (var i = 0; i <= DIVISOES; i++) {
                var x = Mathf.Cos(angulo * i) * (Diametro / 2);
                var y = Mathf.Sin(angulo * i) * (Diametro / 2);
                pontos[i] = new Vector2(x, y);
            }
            return pontos;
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
    public Vector2 Direcao {
        get
        {
            return new Vector2(1, 0);
        }
    }
    public float Perimetro => 2 * Mathf.PI * (Diametro / 2);
    public string Info => $"Diametro: {(Diametro * 100 * Escala):F6}cm\nArea: {(Area * 10000):F6}cm²";
    public float BaseApoio => Diametro;
    public float AlturaApoio => Diametro;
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

    public float Escala { get; set; } = 1f;

    public double MomentoInerciaY => 0.25 * Math.PI * Math.Pow((Diametro * Escala) / 2, 4);

    public double MomentoInerciaX => 0.25 * Math.PI * Math.Pow((Diametro * Escala) / 2, 4);

    public double MenorMomentoInercia => MomentoInerciaX;

    public float ParamA
    {
        get => Diametro;
        set => Diametro = value;
    }
    public float ParamB { get; set; }
    public float ParamC { get; set; }
    public float ParamD { get; set; }
    public float ParamE { get; set; }

    public SecaoCircular() { }

    public SecaoCircular(
        float paramA, 
        float paramB, 
        float paramC, 
        float paramD, 
        float paramE)
    {
        Diametro = paramA;
    }
}