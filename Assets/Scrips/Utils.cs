using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.InputSystem.Utilities;

namespace EstrutEdu
{
    public static class Utils
    {
        public static List<ISecao> ListaSecoes = new List<ISecao>()
        {
            new SecaoCircular(),
            new SecaoRetangular()
        };

        public static void AtualizarChaveForma(GameObject objeto, int indice, float valor)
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
            new List<string>() { "Diâmetro" },
            new List<string>() { "Base", "Altura" }
        };

        public static List<MaterialPropriedades> ListaMateriais = new List<MaterialPropriedades>()
        {
            new MaterialPropriedades(
                "Ferro Fundido ASTM A-197",
                172e9f,
                572e6f,
                572e6f,
                0.28f,
                "Ferro"),

            new MaterialPropriedades(
                "Aço Esturural A36",
                200e9f,
                250e6f,
                400e6f,
                0.32f,
                "Aco"),

            new MaterialPropriedades(
                "Concreto Baixa Resistência",
                22.1e9f,
                20e6f,
                20e6f,
                0.15f,
                "Concreto"),

            new MaterialPropriedades(
                "Madeira Abedo Douglas",
                13.1e9f,
                26e6f,
                26e6f,
                0.29f,
                "Madeira"),
            new MaterialPropriedades(
                "Liga de Aluminio Forjado",
                68.9e9f,
                26e6f,
                26e6f,
                0.29f,
                "Aluminio")
        };

        public static List<IVinculo> ListaVinculos = new List<IVinculo>()
        {
            new VinculoEngastado(),
            new VinculoArticulado(),
            new VinculoLivre()
        };

        private static string FormatarValores(string[] unidades, double valor)
        {
            if (Math.Abs(valor) < 1000)
            {
                return $"{valor:F2} {unidades[0]}";
            }

            int indiceUnidade = 0;
            double valorMostrado = valor;

            while (Math.Abs(valorMostrado) >= 1000 && indiceUnidade < unidades.Length - 1)
            {
                valorMostrado /= 1000;
                indiceUnidade++;
            }

            return $"{valorMostrado:F6} {unidades[indiceUnidade]}";
        }

        public static string FormatarForca(double forca)
        {
            string[] unidades = { "N", "kN", "MN", "GN" };
            return FormatarValores(unidades, forca);
        }

        public static string FormatarModElasticidade(double pressao)
        {
            string[] unidades = { "Pa", "kPa", "MPa", "GPa" };
            return FormatarValores(unidades, pressao);
        }

        public static double Distancia(Vector2 p1, Vector2 p2)
        {
            return Math.Sqrt(Math.Pow(p2.x - p1.x, 2) + Math.Pow(p2.y - p1.y, 2));
        }

        public static Material CarregarMaterial(string nome)
        {
            Material material = Resources.Load<UnityEngine.Material>("Materiais/" + nome);
            return material;
        }
    }
}