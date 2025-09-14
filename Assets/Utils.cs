using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace EstrutEdu
{
    public static class Utils
    {
        public static List<ISecao> ListaSecoes = new List<ISecao>()
        {
            new SecaoCircular(),
            new SecaoRetangular()
        };

        public static void AtualizarShape(GameObject objeto, int indice, float valor)
        {
            if (objeto == null) return;

            var skinned = objeto.GetComponent<SkinnedMeshRenderer>();
            if (skinned == null) return;

            int blendCount = skinned.sharedMesh.blendShapeCount;

            if (blendCount > indice)
                skinned.SetBlendShapeWeight(indice, valor);
        }

        public static List<List<string>> ListaNomesParametros = new List<List<string>>()
        {
            new List<string>() { "Diametro" },
            new List<string>() { "Base", "Altura" }
        };

        public static List<MaterialPropriedades> ListaMateriais = new List<MaterialPropriedades>()
        {
            new MaterialPropriedades(
                "Aço Estrutural",
                200e9f,
                250f,
                0.30f,
                "Aco"),
            new MaterialPropriedades(
                "Aço Inox 304",
                193e9f,
                290f,
                0.30f,
                "Aco"),
            new MaterialPropriedades(
                "Aço Inox 440A",
                200e9f,
                290f,
                0.30f,
                "Aco"),
            new MaterialPropriedades(
                "Aço H13",
                215e9f,
                450f,
                0.30f,
                "Aco"),
            new MaterialPropriedades(
                "Concreto",
                30e9f,
                30,
                0.2f,
                "Concreto"),
            new MaterialPropriedades(
                "Alumínio (Genérico)",
                69e9f,
                100,
                0.33f,
                "Aluminio"),
            new MaterialPropriedades(
                "Ipê",
                18e9f,
                100f,
                0.40f,
                "Madeira"),
            new MaterialPropriedades(
                "Jatobá",
                23.6e9f,
                120f,
                0.40f,
                "Madeira"),
            new MaterialPropriedades(
                "Freijó (seco)",
                11.101e9f,
                95f,
                0.40f,
                "Madeira"),
            new MaterialPropriedades(
                "Pinus elliottii (seco)",
                8.846e9f,
                70f,
                0.40f,
                "Madeira")
        };

        public static List<IVinculo> ListaVinculos = new List<IVinculo>()
        {
            new VinculoEngastado(),
            new VinculoArticulado(),
            new VinculoLivre()
        };

        public static string FormatarForca(double forca)
        {
            if (Math.Abs(forca) < 1000)
            {
                return $"{forca:F2} N";
            }

            string[] unidades = { "N", "kN", "MN", "GN" };
            int indiceUnidade = 0;
            double valorMostrado = forca;

            while (Math.Abs(valorMostrado) >= 1000 && indiceUnidade < unidades.Length - 1)
            {
                valorMostrado /= 1000;
                indiceUnidade++;
            }

            return $"{valorMostrado:F2} {unidades[indiceUnidade]}";
        }

        public static double Distancia(Vector2 p1, Vector2 p2)
        {
            return Math.Sqrt(Math.Pow(p2.x - p1.x, 2) + Math.Pow(p2.y - p1.y, 2));
        }
    }
}