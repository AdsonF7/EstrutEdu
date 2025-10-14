using EstrutEdu.Enums;
using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

namespace EstrutEdu
{ 
    //[Serializable]
    //public class VinculoDict
    //{
    //    public TipoVinculo tipoVinculo;
    //    public GameObject prefab;
    //}

    public class Vinculos : MonoBehaviour
    {
        //public float BaseVinculo { get; set; }
        //public float AlturaVinculo { get; set; }
        public IVinculo VinculoTopo { get; set; }
        public IVinculo VinculoBase { get; set; }
        public float CoeficienteFlambagem => _valoresCoeficienteFlambagem[TipoFlambagem];
        public TipoFlambagem TipoFlambagem { get; set; }

        private GameObject _vinculoBaseAtual;
        private GameObject _vinculoTopoAtual;
        private GameObject _vetorForcaGO;
        private GameObject _vinculoTopoGO;
        private GameObject _vinculoBaseGO;
        private Dictionary<TipoFlambagem, float> _valoresCoeficienteFlambagem;
        private Dictionary<TipoVinculo, IVinculo> _tiposVinculos;
        private App _app;
        private MeshFilter _filtroMalhaVinculoTopo;
        private MeshFilter _filtroMalhaVinculoBase;
        public GameObject _cargaValorGO;
        public GameObject _guias;

        public void Awake()
        {
            _valoresCoeficienteFlambagem = new Dictionary<TipoFlambagem, float>()
            {
                { TipoFlambagem.ARTICULADO_ARTICULADO, 1.0f },
                { TipoFlambagem.ENGASTADO_LIVRE, 2.0f },
                { TipoFlambagem.ENGASTADO_ENGASTADO, 0.5f },
                { TipoFlambagem.ENGASTADO_ARTICULADO, 0.7f },
            };

            _tiposVinculos = new Dictionary<TipoVinculo, IVinculo>()
            {
                { TipoVinculo.ENGASTADO, new VinculoEngastado() },
                { TipoVinculo.LIVRE, new VinculoLivre() },
                { TipoVinculo.ARTICULADO, new VinculoArticulado() },
            };

            _vinculoTopoGO = GameObject.Find("go_VinculoTopo");
            _vinculoBaseGO = GameObject.Find("go_VinculoBase");
            _vetorForcaGO = GameObject.Find("go_VetorForca");
            _guias = GameObject.Find("Guias");
            _cargaValorGO = GameObject.Find("txt_CargaValor");
            _app = GameObject.Find("Camera").GetComponent<App>();
        }

        public void Start()
        {
            Menu_OnVinculosMudaram((
                _app.Menu.VinculoBase, 
                _app.Menu.VinculoTopo, 
                TipoFlambagem.ENGASTADO_ENGASTADO));
            _app.Menu.OnCargaMudou += Menu_OnCargaMudou;
            _app.Menu.OnVinculosMudaram += Menu_OnVinculosMudaram;
        }

        private void Menu_OnVinculosMudaram((IVinculo, IVinculo, TipoFlambagem) vinculos)
        {
            VinculoBase = vinculos.Item1;
            VinculoTopo = vinculos.Item2;

            if (_vinculoBaseAtual != null)
            {
                GameObject.Destroy(_vinculoBaseAtual);
            }

            var prefabBase = Resources.Load<GameObject>($"Prefabs/{VinculoBase.VinculoBase}");
            _vinculoBaseAtual = Instantiate(prefabBase, _vinculoBaseGO.transform);

            if (_vinculoTopoAtual != null)
            {
                GameObject.Destroy(_vinculoTopoAtual);
            }
            var prefabTopo = Resources.Load<GameObject>($"Prefabs/{VinculoTopo.VinculoTopo}");
            _vetorForcaGO.transform.localPosition = new Vector3(0, VinculoTopo.Altura, 0);
            _vinculoTopoAtual = Instantiate(prefabTopo, _vinculoTopoGO.transform);

            TipoFlambagem = vinculos.Item3;
        }

        private void Menu_OnCargaMudou(float valor)
        {
            _cargaValorGO.GetComponent<TextMeshPro>().text = Utils.FormatarForca(valor);
        }

        float angulo = 90;
        private bool rotacionando = true;
        private Vector3 rot;
        public float velocidade = 180f;

        public void AlterarEixoVertical(float y)
        {
            if (_vinculoBaseGO != null && _vinculoTopoGO != null) {
                var posApoioTopo = new Vector3(0, y / 2 + VinculoTopo.Altura / 2, 0);
                var posApoioBase = new Vector3(0, -y / 2 - VinculoBase.Altura / 2, 0);
                _vinculoTopoGO.transform.localPosition = posApoioTopo;
                _vinculoBaseGO.transform.localPosition = posApoioBase;
                _vetorForcaGO.transform.localPosition = new Vector3(0, VinculoTopo.Altura, 0);
            }
        }

        public void Girar(Vector2 direcao)
        {
            rot = new Vector3(
                0, 
                Vector2.Angle(direcao, Vector2.up), 
                0);
            _vinculoBaseGO.transform.eulerAngles = rot;
            _vinculoTopoGO.transform.eulerAngles = rot;
            _guias.transform.eulerAngles = rot;
        }

        public void AlterarSecao(float x, float z)
        {
            Utils.AtualizarChaveForma(_vinculoBaseAtual, 0, z * 100 / 2);
            Utils.AtualizarChaveForma(_vinculoBaseAtual, 1, x * 100 / 2);
            Utils.AtualizarChaveForma(_vinculoTopoAtual, 0, z * 100 / 2);
            Utils.AtualizarChaveForma(_vinculoTopoAtual, 1, x * 100 / 2);
        }
    }
}