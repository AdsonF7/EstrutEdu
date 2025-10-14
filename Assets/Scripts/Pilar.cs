using EstrutEdu;
using EstrutEdu.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

namespace EstrutEdu
{
    public class Pilar : MonoBehaviour
    {
        public const int DIVISOES_MALHA = 50;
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
        private double _cargaCritica;
        private App _app;

        public void Start()
        {
            FiltroMalha = GetComponent<MeshFilter>();
            RenderizacaoMalha = GetComponent<MeshRenderer>();
            Vinculos = GetComponent<Vinculos>();

            _app = GameObject.Find("Camera").GetComponent<App>();
            
            Secao = _app.Menu.SecaoPilar;
            Material = _app.Menu.MaterialPropriedades;
            AlturaPilar = _app.Menu.AlturaPilar;

            Menu_OnParamAMudou(_app.Menu.ParamA);
            Menu_OnParamBMudou(_app.Menu.ParamB);
            Menu_OnParamCMudou(_app.Menu.ParamC);
            Menu_OnParamDMudou(_app.Menu.ParamD);
            Menu_OnParamEMudou(_app.Menu.ParamE);
            Menu_OnAlturaPilarMudou(_app.Menu.AlturaPilar);
            Menu_OnMaterialMudou(_app.Menu.MaterialPropriedades);
            Menu_OnModuloElasticidadeMudou(_app.Menu.ModuloElasticidade);
            _app.Menu.OnCargaMudou += Menu_OnCargaMudou;
            _app.Menu.OnExageroMudou += Menu_OnExageroMudou;
            _app.Menu.OnSecaoPilarMudou += Menu_OnSecaoPilarMudou;
            _app.Menu.OnMaterialMudou += Menu_OnMaterialMudou;
            _app.Menu.OnAlturaPilarMudou += Menu_OnAlturaPilarMudou;
            _app.Menu.OnParamAMudou += Menu_OnParamAMudou;
            _app.Menu.OnParamBMudou += Menu_OnParamBMudou;
            _app.Menu.OnParamCMudou += Menu_OnParamCMudou;
            _app.Menu.OnParamDMudou += Menu_OnParamDMudou;
            _app.Menu.OnParamEMudou += Menu_OnParamEMudou;
            _app.Menu.OnVinculosMudaram += Menu_OnVinculosMudaram;
            _app.Menu.OnEscalaMudou += Menu_OnEscalaMudou;
            _app.Menu.OnModuloElasticidadeMudou += Menu_OnModuloElasticidadeMudou;
            CargaCriticaMudou();
            PilarMudou();
        }

        private void Menu_OnModuloElasticidadeMudou(float valor)
        {
            CargaCriticaMudou();
        }

        private void Menu_OnEscalaMudou(float valor)
        {
            Secao.Escala = valor;
        }

        private void Menu_OnVinculosMudaram((IVinculo, IVinculo, TipoFlambagem) obj)
        {
            Vinculos.AlterarSecao(Secao.BaseApoio, Secao.AlturaApoio);
            PilarMudou();
            CargaCriticaMudou();
        }

        private void Menu_OnExageroMudou(float obj)
        {
            PilarMudou();
        }

        private void Menu_OnCargaMudou(float value)
        {
            PilarMudou();
        }

        private void Menu_OnAlturaPilarMudou(float value)
        {
            AlturaPilar = value;
            gameObject.transform.position = new Vector3(0, _app.Menu.VinculoBase.Altura + (AlturaPilar / 2));
            Vinculos.AlterarEixoVertical(value);
            PilarMudou();
            CargaCriticaMudou();
        }

        public void CargaMaximaMudou()
        {
            _app.Menu.sld_Carga.maxValue = Material.TensaoUltimaCompressao * (float)Secao.Area;
        }

        public void CargaCriticaMudou()
        {
            _cargaCritica = Formulas.CargaCriticaEuler(
                _app.Menu.ModuloElasticidade,
                Secao,
                AlturaPilar * _app.Menu.Escala,
                Vinculos.CoeficienteFlambagem);

            _app.Menu.txt_CargaCriticaInfo.text = $"Carga Crítica: {Utils.FormatarForca(_cargaCritica)}";
        }
        public void PilarMudou()
        {
            //var deslocamentoMaximo = Formulas.DeslocamentoMaximo(
            //    _app.Menu.Carga,
            //    AlturaPilar,
            //    Secao,
            //    Vinculos.CoeficienteFlambagem,
            //    Material);

            Extrude();

            if (_app.Menu.Carga > _cargaCritica)
            {
                Flambar(
                _app.Menu.Carga,
                Vinculos.CoeficienteFlambagem,
                _app.Menu.Exagero);
            }

            var _esbeltez = Formulas.IndiceEsbeltez(
                Vinculos.CoeficienteFlambagem, 
                AlturaPilar, 
                Secao, 
                _app.Menu.Escala);

            //_app.Menu.txt_DeslocamentoMaximoInfo.text = $"Deslocamento Máximo: {(deslocamentoMaximo * 1000):F2}mm";
            _app.Menu.txt_MomentoInerciaInfo.text = $"Menor Momento de Inércia: {(Secao.MenorMomentoInercia * 10e12):F6}mm4";
            _app.Menu.txt_EsbeltezInfo.text = $"Esbeltez: {_esbeltez}";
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
                    AlturaPilar * _app.Menu.Escala,
                    Secao,
                    coeficienteFlambagem,
                    Material);

                var deslocamento = Formulas.Deslocamento(
                    i,
                    exagero,
                    AlturaPilar * _app.Menu.Escala,
                    Vinculos.TipoFlambagem,
                    DIVISOES_MALHA + 1);

                MoverSecao(
                    i,
                    new Vector3(
                        (float)deslocamento * Secao.Direcao.x,
                        0,
                        (float)deslocamento * Secao.Direcao.y));
            }
        }

        private void Menu_OnParamAMudou(float value) {
            ParamA = value;
            Secao.ParamA = value;
            Vinculos.Girar(Secao.Direcao);
            Vinculos.AlterarSecao(Secao.BaseApoio, Secao.AlturaApoio);
            _app.Menu.txt_AreaInfo.text = Secao.Info;
            CargaCriticaMudou();
            PilarMudou();
            CargaMaximaMudou();
        }

        private void Menu_OnParamBMudou(float value) 
        {
            ParamB = value;
            Secao.ParamB = value;
            Vinculos.Girar(Secao.Direcao);
            Vinculos.AlterarSecao(Secao.BaseApoio, Secao.AlturaApoio);
            _app.Menu.txt_AreaInfo.text = Secao.Info;
            CargaCriticaMudou();
            PilarMudou();
            CargaMaximaMudou();
        }

        private void Menu_OnParamCMudou(float value)
        {
            ParamC = value;
            Secao.ParamC = value;
            Vinculos.Girar(Secao.Direcao);
            Vinculos.AlterarSecao(Secao.BaseApoio, Secao.AlturaApoio);
            _app.Menu.txt_AreaInfo.text = Secao.Info;
            CargaCriticaMudou();
            PilarMudou();
            CargaMaximaMudou();
        }

        private void Menu_OnParamDMudou(float value)
        {
            ParamD = value;
            Secao.ParamD = value;
            Vinculos.Girar(Secao.Direcao);
            Vinculos.AlterarSecao(Secao.BaseApoio, Secao.AlturaApoio);
            _app.Menu.txt_AreaInfo.text = Secao.Info;
            CargaCriticaMudou();
            PilarMudou();
            CargaMaximaMudou();
        }

        private void Menu_OnParamEMudou(float value)
        {
            ParamE = value;
            Secao.ParamE = value;
            Vinculos.Girar(Secao.Direcao);
            Vinculos.AlterarSecao(Secao.BaseApoio, Secao.AlturaApoio);
            _app.Menu.txt_AreaInfo.text = Secao.Info;
            CargaCriticaMudou();
            PilarMudou();
            CargaMaximaMudou();
        }

        private void Menu_OnSecaoPilarMudou(ISecao value)
        {
            Secao = value;
            Secao.ParamA = ParamA;
            Secao.ParamB = ParamB;
            Secao.ParamC = ParamC;
            Secao.ParamD = ParamD;
            Secao.ParamE = ParamE;
            Secao.Escala = _app.Menu.Escala;
            Vinculos.Girar(Secao.Direcao);
            Vinculos.AlterarSecao(Secao.BaseApoio, Secao.AlturaApoio);
            CargaCriticaMudou();
            PilarMudou();
            CargaMaximaMudou();
        }

        private void Menu_OnMaterialMudou(MaterialPropriedades materialPropriedades)
        {
            Material = materialPropriedades;
            var material = Utils.CarregarMaterial(materialPropriedades.NomeMaterialUnity);
            RenderizacaoMalha.material = material;
            CargaCriticaMudou();
            CargaMaximaMudou();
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

        public void MoverSecao(
            int divisao,
            Vector3 direcao)
        {
            int quantidadePontos = Secao.Pontos.Length;
            var quantidadePontos2 = quantidadePontos;
            var vertices = FiltroMalha.mesh.vertices;
            var pontos = Secao.Pontos;
            if (divisao == DIVISOES_MALHA)
            {
                var a = vertices
                    .Skip(vertices.Length - 1 - Secao.PontosAuxiliares.Length)
                    .Take(Secao.PontosAuxiliares.Length)
                    .Select(p => new Vector2(p.x, p.z));
                pontos = pontos.Union<Vector2>(a).ToArray();
                //Debug.Log(" ".Join(pontos.Select(x => x.x));
                quantidadePontos2 = pontos.Length;
            }

            for (int i = 0; i < quantidadePontos2; i++)
            {
                
                vertices[quantidadePontos * divisao + i].x = pontos[i].x + direcao.x;
                vertices[quantidadePontos * divisao + i].z = pontos[i].y + direcao.z;
            }
            FiltroMalha.mesh.vertices = vertices;
        }
    }
}
