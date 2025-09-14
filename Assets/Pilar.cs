using EstrutEdu;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

namespace EstrutEdu
{
    public class Pilar : MonoBehaviour
    {
        public const int DIVISOES_MALHA = 20;
        public float ParamA;
        public float ParamB;
        public float ParamC;
        public float ParamD;
        public float ParamE;
        public float AlturaPilar;
        public ISecao Secao;
        public MaterialPropriedades Material;
        public MeshFilter FiltroMalha;
        public MeshRenderer RenderizacaoMalha;
        private Vinculos Vinculos;
        private App App;

        private void Awake()
        {
            
        }
        public void Start()
        {
            FiltroMalha = GetComponent<MeshFilter>();
            RenderizacaoMalha = GetComponent<MeshRenderer>();
            Vinculos = GetComponent<Vinculos>();

            App = GameObject.Find("Camera").GetComponent<App>();
            
            Secao = App.Menu.SecaoPilar;
            Material = App.Menu.MaterialPropriedades;
            AlturaPilar = App.Menu.AlturaPilar;

            Menu_OnParamAMudou(App.Menu.ParamA);
            Menu_OnParamBMudou(App.Menu.ParamB);
            Menu_OnParamCMudou(App.Menu.ParamC);
            Menu_OnParamDMudou(App.Menu.ParamD);
            Menu_OnParamEMudou(App.Menu.ParamE);
            Menu_OnAlturaPilarMudou(App.Menu.AlturaPilar);
            Menu_OnMaterialMudou(App.Menu.MaterialPropriedades);

            App.Menu.OnCargaMudou += Menu_OnCargaMudou;
            App.Menu.OnExageroMudou += Menu_OnExageroMudou;
            App.Menu.OnSecaoPilarMudou += Menu_OnSecaoPilarMudou;
            App.Menu.OnMaterialMudou += Menu_OnMaterialMudou;
            App.Menu.OnAlturaPilarMudou += Menu_OnAlturaPilarMudou;
            App.Menu.OnParamAMudou += Menu_OnParamAMudou;
            App.Menu.OnParamBMudou += Menu_OnParamBMudou;
            App.Menu.OnParamCMudou += Menu_OnParamCMudou;
            App.Menu.OnParamDMudou += Menu_OnParamDMudou;
            App.Menu.OnParamEMudou += Menu_OnParamEMudou;
        }

        private void Menu_OnExageroMudou(float obj)
        {
            Refresh();
        }

        private void Menu_OnCargaMudou(float value)
        {
            Refresh();
        }


        private void Menu_OnAlturaPilarMudou(float value)
        {
            AlturaPilar = value;
            Vinculos.MudarY(value);
            gameObject.transform.position = new Vector3(0, App.Menu.VinculoBase.Altura + (AlturaPilar / 2));
            Refresh();
        }

        public void Refresh()
        {
            Extrude();

            Flambar(
                App.Menu.Carga,
                Vinculos.CoeficienteFlambagem,
                App.Menu.Exagero);
        }

        public double EncurtamentoAxial(
            float carga,
            MaterialPropriedades materialPropriedades)
        {
            var variacao = (carga * AlturaPilar)
                / (Secao.Area * materialPropriedades.ModuloElasticidade);
            return variacao;
        }

        public void Flambar(
            float carga,
            float coeficienteFlambagem,
            float exagero)
        {

            for (var i = 0; i <= DIVISOES_MALHA; i++)
            {
                var deslocamentoMaximo = Formulas.DeslocamentoMaximo(
                    carga,
                    AlturaPilar,
                    Secao,
                    coeficienteFlambagem,
                    Material);

                var deslocamento = Formulas.Deslocamento(
                    i,
                    deslocamentoMaximo,
                    AlturaPilar,
                    Vinculos.TipoFlambagem,
                    DIVISOES_MALHA + 1);

                //Debug.Log($"Deslocamento: {deslocamento}");
                //Debug.Log($"Deslocamento Maximo: {deslocamentoMaximo}");
                MoverDivisao(
                    i,
                    new Vector3(
                        (float)deslocamento * exagero,
                        0,
                        0));
            }
        }

        private void Menu_OnParamAMudou(float value) {
            ParamA = value;
            Secao.ParamA = value;
            Vinculos.Girar(Secao.Direcao);
            Vinculos.AlterarSecao(Secao.BaseApoio, Secao.AlturaApoio);
            Refresh();
        }

        private void Menu_OnParamBMudou(float value) 
        {
            ParamB = value;
            Secao.ParamB = value;
            Vinculos.Girar(Secao.Direcao);
            Vinculos.AlterarSecao(Secao.BaseApoio, Secao.AlturaApoio);
            Refresh();
        }

        private void Menu_OnParamCMudou(float value)
        {
            ParamC = value;
            Secao.ParamC = value;
            Vinculos.Girar(Secao.Direcao);
            Vinculos.AlterarSecao(Secao.BaseApoio, Secao.AlturaApoio);
            Refresh();
        }

        private void Menu_OnParamDMudou(float value)
        {
            ParamD = value;
            Secao.ParamD = value;
            Vinculos.Girar(Secao.Direcao);
            Vinculos.AlterarSecao(Secao.BaseApoio, Secao.AlturaApoio);
            Refresh();
        }

        private void Menu_OnParamEMudou(float value)
        {
            ParamE = value;
            Secao.ParamE = value;
            Vinculos.Girar(Secao.Direcao);
            Vinculos.AlterarSecao(Secao.BaseApoio, Secao.AlturaApoio);
            Refresh();
        }

        private void Menu_OnSecaoPilarMudou(ISecao value)
        {
            Secao = value;
            Secao.ParamA = ParamA;
            Secao.ParamB = ParamB;
            Secao.ParamC = ParamC;
            Secao.ParamD = ParamD;
            Secao.ParamE = ParamE;
            Vinculos.Girar(Secao.Direcao);
            Refresh();
        }

        private void Menu_OnMaterialMudou(MaterialPropriedades materialPropriedades)
        {
            Material = materialPropriedades;
            Material material = Resources.Load<UnityEngine.Material>(
                materialPropriedades.NomeMaterialUnity);
            RenderizacaoMalha.material = material;
        }

        public Mesh Extrude()
        {
            var alturaPasso = AlturaPilar / DIVISOES_MALHA;
            var malha = new Mesh();
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangulos = new List<int>();
            List<float> UVx = new List<float>() { 1, 0 };
            List<Vector2> UV = new List<Vector2>();
            var pontosCopia = Secao.Pontos.ToList();
            Nullable<Vector2> pAtual = null;
            float UVxAcumulado = 0;
            int idx = 0;
            float primeiroSeguimentoTamanho = Vector2.Distance(pontosCopia[0], pontosCopia[1]);
            foreach (var p in pontosCopia)
            {
                var pontoAuxiliar = new Vector2(p.x, p.y);
                if (pAtual.HasValue)
                {
                    UVxAcumulado += Vector2.Distance(pAtual.Value, pontoAuxiliar) / (Secao.Perimetro - primeiroSeguimentoTamanho);
                    UVx.Insert(1, UVxAcumulado);
                }
                idx++;
                pAtual = pontoAuxiliar;
            }
            UVx.Reverse();
            for (var i = 0; i <= DIVISOES_MALHA; i++)
            {
                var j = 0;
                foreach (var p in pontosCopia)
                {
                    var x = p.x;
                    var y = alturaPasso * i - (AlturaPilar / 2);
                    var z = p.y;
                    vertices.Add(new Vector3(x, y, z));
                    UV.Add(new Vector2(UVx[j++], i * (1 / (float)DIVISOES_MALHA)));
                }
            }
            Debug.Log(string.Join("\n", UV));
            int[] Indices(int sectionIndice)
            {
                int[] indices = new int[pontosCopia.Count];
                for (int i = 0; i < pontosCopia.Count; i++)
                {
                    indices[i] = sectionIndice * pontosCopia.Count + i;
                }
                return indices;
            }

            int[] auxiliares = new int[Secao.PontosAuxiliares.Length];
            int pos = 0;
            foreach (var p in Secao.PontosAuxiliares)
            {
                var x = p.x;
                var y = -(AlturaPilar / 2);
                var z = p.y;
                auxiliares[pos++] = vertices.Count();
                vertices.Add(new Vector3(x, y, z));
                UV.Add(new Vector2(0, 0));
            }

            Secao.Triangulos(Indices(0), auxiliares)
                .ToList()
                .ForEach(t => triangulos.Add(t));

            pos = 0;
            auxiliares = new int[Secao.PontosAuxiliares.Length];
            foreach (var p in Secao.PontosAuxiliares)
            {
                var x = p.x;
                var y = (AlturaPilar / 2);
                var z = p.y;
                auxiliares[pos++] = vertices.Count();
                vertices.Add(new Vector3(x, y, z));
                UV.Add(new Vector2(0, 0));
            }

            Secao.Triangulos(Indices(DIVISOES_MALHA), auxiliares, true)
                .ToList()
                .ForEach(t => triangulos.Add(t));

            int quantidadePontos = pontosCopia.Count;

            for (var i = 0; i < DIVISOES_MALHA; i++)
            {
                int pIncialCamada = i * quantidadePontos;
                for (int j = 0; j < quantidadePontos; j++)
                {
                    int pProximo = (j + 1) % quantidadePontos;
                    int a = pIncialCamada + j;
                    int b = pIncialCamada + pProximo;
                    int c = pIncialCamada + j + quantidadePontos;
                    int d = pIncialCamada + pProximo + quantidadePontos;
                    triangulos.Add(a);
                    triangulos.Add(c);
                    triangulos.Add(b);

                    triangulos.Add(b);
                    triangulos.Add(c);
                    triangulos.Add(d);
                }
            }
            
            FiltroMalha.mesh = malha;
            FiltroMalha.mesh.Clear();
            FiltroMalha.mesh.MarkDynamic();
            FiltroMalha.mesh.vertices = vertices.ToArray();
            FiltroMalha.mesh.triangles = triangulos.ToArray();
            FiltroMalha.mesh.uv = UV.ToArray();
            FiltroMalha.mesh.RecalculateNormals();

            return malha;
        }

        public void MoverDivisao(
            int divisao,
            Vector3 direcao)
        {
            int quantidadePontos = Secao.Pontos.Length;
            var vertices = FiltroMalha.mesh.vertices;
            for (int i = 0; i < quantidadePontos; i++)
            {
                vertices[quantidadePontos * divisao + i].x = Secao.Pontos[i].x + direcao.x;
                vertices[quantidadePontos * divisao + i].z = Secao.Pontos[i].y + direcao.z;
            }
            FiltroMalha.mesh.vertices = vertices;
        }
    }
}
