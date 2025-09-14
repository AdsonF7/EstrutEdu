using EstrutEdu;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public interface ISecao
{
    public string Nome { get; }
	public double MenorMomentoInercia { get; }
	public Vector2[] Pontos { get; }
	public Vector2[] PontosAuxiliares { get; }
    public Vector2 Direcao { get; }
    public float BaseApoio { get; }
    public float AlturaApoio { get; }

    public float Perimetro { get; }
    public double Area { get; }
    public double RaioGiracao { get; }
    public string Info { get; }
    public float ParamA { get; set; }
    public float ParamB { get; set; }
    public float ParamC { get; set; }
    public float ParamD { get; set; }
    public float ParamE { get; set; }

    public abstract int[] Triangulos(
        int[] indices, 
        int[] auxiliares, 
        bool invert=false);

    

    
}