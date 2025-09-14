using EstrutEdu.Enums;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EstrutEdu
{

    public class App : MonoBehaviour
    {
        public double Amplitude = 0.05f;
        public FlambagemMenu Menu;
        public Pilar Pilar { get; set; }
        public GameObject ForcaVetorGO { get; set; }
        public TextMeshPro txt_CargaValor { get; set; }

        public Vinculos Vinculos { get; set; }

        private void Awake()
        {

        }

        void Start()
        {
            txt_CargaValor = GameObject.Find("txt_CargaValor").GetComponent<TextMeshPro>();
            Vinculos = GameObject.Find("go_Pilar").GetComponent<Vinculos>();
            Pilar = GameObject.Find("go_Pilar").GetComponent<Pilar>();

            txt_CargaValor.text = $"{Utils.FormatarForca(Menu.Carga)}";
        }

        

        void Update()
        {

        }

        public double AlturaVetorForca(
            double alturaPilar, 
            double coeficienteFlambagem)
        {
            return alturaPilar + 0.5f;
        }

        

        
        

        

        

        

        

        

        

        

        //public static bool ChecaResistencia(
        //    double P, double A, double I, double c,
        //    double E, double L, double deltaMax, double gamma,
        //    Func<double, double, double, double, double> vFunc, // vFunc(y,L,deltaMax,...) retorna v(y)
        //    out string mensagem)
        //{
        //    mensagem = "";
        //    double k = 1.0;
        //    double Le = k * L;
        //    double Pcr = Math.PI * Math.PI * E * I / (Le * Le);

        //    if (P >= Pcr)
        //    {
        //        mensagem = $"Carga P = {P:F2} N >= Pcr = {Pcr:F2} N => instabilidade (flambagem).";
        //        return false;
        //    }

        //    // 2) tensao axial media
        //    double sigmaAx = P / A;

        //    // 3) percorre alguns nos y e checa tensoes
        //    int n = 21;
        //    for (int i = 0; i < n; i++)
        //    {
        //        double y = (i / (double)(n - 1)) * L;
        //        double v = vFunc(y, L, deltaMax); // sua função de deslocamento
        //        double M = P * v; // aproximacao
        //        double sigmaFlex = M * c / I;
        //        double sigmaTotPos = sigmaAx + Math.Abs(sigmaFlex); // fibra crítica
        //        double sigmaPerm = (/*sigmaYield*/ 250e6) / gamma; // ajuste sigma_y conforme material
        //        if (sigmaTotPos > sigmaPerm)
        //        {
        //            mensagem = $"Falha em y={y:F3} m: sigma={sigmaTotPos:F2} Pa > sigma_permitido={sigmaPerm:F2} Pa";
        //            return false;
        //        }
        //    }

        //    mensagem = $"Ok: Pcr={Pcr:F2} N; sigmaAx={sigmaAx:F2} Pa. Não foram ultrapassados os limites (com gamma={gamma}).";
        //    return true;
        //}

    }
}
