using EstrutEdu;
using EstrutEdu.Enums;
using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;


namespace EstrutEdu
{
    public class Menu : MonoBehaviour
    {
        public float _exagero = 1f;
        public float Exagero
        {
            get => _exagero;
            set
            {
                _exagero = value;
                OnExageroMudou?.Invoke(_exagero);
            }
        }

        private float _carga = 1f;
        public float Carga
        {
            get => _carga;
            set
            {
                _carga = value;
                OnCargaMudou?.Invoke(_carga);
            }
        }

        private float _fatorSeguranca = 1.5f;
        public float FatorSeguranca
        {
            get => _fatorSeguranca;
            set
            {
                _fatorSeguranca = value;
                OnFatorSegurancaMudou?.Invoke(_fatorSeguranca);
            }
        }

        private float _moduloElasticidade = 0f;
        public float ModuloElasticidade
        {
            get => _moduloElasticidade;
            set
            {
                _moduloElasticidade = value;
                OnModuloElasticidadeMudou?.Invoke(_moduloElasticidade);
            }
        }
        private float _alturaPilar = 3f;
        public float AlturaPilar
        {
            get => _alturaPilar;
            set
            {
                _alturaPilar = value;
                OnAlturaPilarMudou?.Invoke(_alturaPilar);
            }
        }

        private IVinculo _vinculoTopo;
        public IVinculo VinculoTopo
        {
            get => _vinculoTopo;
            set
            {
                _vinculoTopo = value;
                OnVinculoTopoMudou?.Invoke(_vinculoTopo);
            }
        }

        private IVinculo _vinculoBase;
        public IVinculo VinculoBase
        {
            get => _vinculoBase;
            set
            {
                _vinculoBase = value;
                OnVinculoBaseMudou?.Invoke(_vinculoBase);
            }
        }

        private LocalVinculo _localVinculo = LocalVinculo.BASE;
        public LocalVinculo LocalVinculo
        {
            get => _localVinculo;
            set
            {
                _localVinculo = value;
                OnLocalVinculoMudou?.Invoke(_localVinculo);
            }
        }

        private MaterialPropriedades _materialPropriedades;
        public MaterialPropriedades MaterialPropriedades
        {
            get => _materialPropriedades;
            set
            {
                _materialPropriedades = value;
                OnMaterialMudou?.Invoke(_materialPropriedades);
            }
        }

        private ISecao _secaoPilar;
        public ISecao SecaoPilar
        {
            get => _secaoPilar;
            set
            {
                _secaoPilar = value;
                OnSecaoPilarMudou?.Invoke(_secaoPilar);
            }
        }

        private float _escala = 1f;
        public float Escala
        {
            get => _escala;
            set
            {
                _escala = value;
                OnEscalaMudou?.Invoke(_escala);
            }
        }


        #region PARAMETROS_SECAO
        private float _paramA = 0.1f;
        public float ParamA
        {
            get => _paramA;
            set
            {
                _paramA = value;
                OnParamAMudou?.Invoke(_paramA);
            }
        }

        private float _paramB = 0.1f;
        public float ParamB
        {
            get => _paramB;
            set
            {
                _paramB = value;
                OnParamBMudou?.Invoke(_paramB);
            }
        }

        private float _paramC = 0.1f;
        public float ParamC
        {
            get => _paramC;
            set
            {
                _paramC = value;
                OnParamCMudou?.Invoke(_paramC);
            }
        }

        private float _paramD = 0.1f;
        public float ParamD
        {
            get => _paramD;
            set
            {
                _paramD = value;
                OnParamDMudou?.Invoke(_paramD);
            }
        }

        private float _paramE = 0.1f;
        public float ParamE
        {
            get => _paramE;
            set
            {
                _paramE = value;
                OnParamEMudou?.Invoke(_paramE);
            }
        }

        #endregion

        #region EVENTOS
        public event Action<float> OnParamAMudou;
        public event Action<float> OnParamBMudou;
        public event Action<float> OnParamCMudou;
        public event Action<float> OnParamDMudou;
        public event Action<float> OnParamEMudou;
        public event Action<float> OnFatorSegurancaMudou;
        public event Action<MaterialPropriedades> OnMaterialMudou;
        public event Action<float> OnModuloElasticidadeMudou;
        public event Action<ISecao> OnSecaoPilarMudou;
        public event Action<float> OnCargaMudou;
        public event Action<float> OnExageroMudou;
        public event Action<float> OnAlturaPilarMudou;
        public event Action<IVinculo> OnVinculoTopoMudou;
        public event Action<IVinculo> OnVinculoBaseMudou;
        public event Action<LocalVinculo> OnLocalVinculoMudou;
        public event Action<(IVinculo, IVinculo, TipoFlambagem)> OnVinculosMudaram;
        public event Action<float> OnEscalaMudou;
        #endregion

        #region COMPONENTES
        public TMP_Dropdown dd_SecaoPilar;
        public TMP_Dropdown dd_Material;
        public TMP_Dropdown dd_TipoVinculo;
        public TMP_Dropdown dd_Escala;
        public Slider sld_ParamA;
        public Slider sld_ParamB;
        public Slider sld_ParamC;
        public Slider sld_ParamD;
        public Slider sld_ParamE;
        public Slider sld_AlturaPilar;
        public Slider sld_Exagero;
        public Slider sld_Carga;
        public Slider sld_FatorSeguranca;
        public Slider sld_ModuloElasticidade;
        public TextMeshProUGUI txt_EsbeltezInfo;
        public TextMeshProUGUI txt_SecaoInfo;
        public TextMeshProUGUI txt_CargaInfo;
        public TextMeshProUGUI txt_CargaCriticaInfo;
        public TextMeshProUGUI txt_CoeficienteFlambagemInfo;
        public TextMeshProUGUI txt_AreaInfo;
        public TextMeshProUGUI txt_AlturaPilarInfo;
        public TextMeshProUGUI txt_ModElasticidadeInfo;
        public TextMeshProUGUI txt_SecaoPilarInfo;
        public TextMeshProUGUI txt_ParamA;
        public TextMeshProUGUI txt_ParamB;
        public TextMeshProUGUI txt_ParamC;
        public TextMeshProUGUI txt_ParamD;
        public TextMeshProUGUI txt_ParamE;
        public TextMeshProUGUI txt_MomentoInerciaInfo;
        public TextMeshProUGUI txt_DeslocamentoMaximoInfo;
        public TextMeshProUGUI txt_FatorSegurancaInfo;
        public Toggle tg_SecaoMultiplicador;
        public Button btn_EngastadoLivre;
        public Button btn_EngastadoEngastado;
        public Button btn_EngastadoArticulado;
        public Button btn_ArticuladoArticulado;
       
        GameObject cenario;
        GameObject guias;
        #endregion

        private float[] _escalas = new float[3] { 1, 0.1f, 0.01f };
        private void Start()
        {
            cenario = GameObject.Find("Cenario");
            guias = GameObject.Find("Guias");
            Carga = sld_Carga.value;
            Exagero = sld_Exagero.value;

            foreach (var materialPropriedades in Utils.ListaMateriais)
            {
                dd_Material.options.Add(
                    new TMP_Dropdown.OptionData(materialPropriedades.Nome));
            }

            foreach (var secao in Utils.ListaSecoes)
            {
                dd_SecaoPilar.options.Add(
                    new TMP_Dropdown.OptionData(secao.Nome));
            }

            foreach (var tipoVinculo in Utils.ListaVinculos)
            {
                dd_TipoVinculo.options.Add(
                    new TMP_Dropdown.OptionData(tipoVinculo.Nome));
            }

            dd_SecaoPilar.RefreshShownValue();
            dd_Material.RefreshShownValue();
            dd_TipoVinculo.RefreshShownValue();
            
            AtualizarOpcoes(dd_SecaoPilar.value);

            
            //OnAlturaPilarMudado(sld_AlturaPilar.value);
            OnSecaoPilarMudado(dd_SecaoPilar.value);
            OnMaterialMudado(dd_Material.value);
            OnCargaMudado(sld_Carga.value);
            OnVinculosMudado(
                Utils.ListaVinculos[0],
                Utils.ListaVinculos[0],
                1f);

            dd_Material.onValueChanged.AddListener(OnMaterialMudado);
            dd_SecaoPilar.onValueChanged.AddListener(OnSecaoPilarMudado);
            dd_TipoVinculo.onValueChanged.AddListener(OnTipoVinculoMudado);
            dd_Escala.onValueChanged.AddListener(x => Escala = _escalas[x] );
            sld_AlturaPilar.onValueChanged.AddListener(x => AlturaPilar = x / 100f);
            sld_Carga.onValueChanged.AddListener(x => Carga = x);
            sld_FatorSeguranca.onValueChanged.AddListener(x => FatorSeguranca = x / 100f);
            sld_ModuloElasticidade.onValueChanged.AddListener(x => ModuloElasticidade = x);
            sld_Exagero.onValueChanged.AddListener(x => Exagero = x);
            sld_ParamA.onValueChanged.AddListener(x => ParamA = x / 1000f);
            sld_ParamB.onValueChanged.AddListener(x => ParamB = x / 1000f);
            sld_ParamC.onValueChanged.AddListener(x => ParamC = x / 1000f);
            sld_ParamD.onValueChanged.AddListener(x => ParamD = x / 1000f);
            sld_ParamE.onValueChanged.AddListener(x => ParamE = x / 1000f);
            btn_EngastadoLivre.onClick.AddListener(OnEngastadoLivre);
            btn_EngastadoEngastado.onClick.AddListener(OnEngastadoEngastado);
            btn_EngastadoArticulado.onClick.AddListener(OnEngastadoArticulado);
            btn_ArticuladoArticulado.onClick.AddListener(OnArticuladoArticulado);

            OnAlturaPilarMudou += Menu_OnAlturaPilarMudou;
            OnCargaMudou += Menu_OnCargaMudou;
            OnModuloElasticidadeMudou += Menu_OnModuloElasticidadeMudou;
            OnEscalaMudou += Menu_OnEscalaMudou;
            OnFatorSegurancaMudou += Menu_OnFatorSegurancaMudou;

            ParamA = sld_ParamA.value / 1000f;
            ParamB = sld_ParamB.value / 1000f;
            ParamC = sld_ParamC.value / 1000f;
            ParamD = sld_ParamD.value / 1000f;
            ParamE = sld_ParamE.value / 1000f;
            AlturaPilar = sld_AlturaPilar.value / 100f;
            FatorSeguranca = 1;
        }

        private void Menu_OnFatorSegurancaMudou(float valor)
        {
            txt_FatorSegurancaInfo.text = $"FS: {valor:F2}";
        }

        private void Menu_OnEscalaMudou(float valor)
        {
            if (valor == 0.01f)
            {
                cenario.transform.localScale = new Vector3(100, 100, 100);
                guias.transform.localScale = new Vector3(1, 100, 1);
                sld_AlturaPilar.maxValue = 100000;
            }
            else if (valor == 0.1f)
            {
                cenario.transform.localScale = new Vector3(10, 10, z: 10);
                guias.transform.localScale = new Vector3(1, 10, 1);
                sld_AlturaPilar.maxValue = 10000;
            }
            else
            {
                cenario.transform.localScale = new Vector3(1, 1, 1);
                guias.transform.localScale = new Vector3(1, 1, 1);
                sld_AlturaPilar.maxValue = 1000;
            }
            
        }

        private void Menu_OnModuloElasticidadeMudou(float valor)
        {
            txt_ModElasticidadeInfo.text = $"Modulo Elasticidade: {Utils.FormatarModElasticidade(valor)}";
        }

        private void Menu_OnCargaMudou(float valor)
        {
            txt_CargaInfo.text = $"Carga: {Utils.FormatarForca(valor)}";
        }

        
        private void Menu_OnAlturaPilarMudou(float valor)
        {
            txt_AlturaPilarInfo.text = $"Altura Pìlar: {(valor * Escala):F4}m";
        }

        void OnVinculosMudado(
            IVinculo vinculoBase, 
            IVinculo vinculoTopo, 
            float coeficienteFlambagem)
        {
            VinculoBase = vinculoBase;
            VinculoTopo = vinculoTopo;
            txt_CoeficienteFlambagemInfo.text = $"K: {coeficienteFlambagem}";
        }

        void OnEngastadoLivre()
        {
            txt_CoeficienteFlambagemInfo.text = $"K: {2f}";
            OnVinculosMudaram?.Invoke((
                Utils.ListaVinculos[0], 
                Utils.ListaVinculos[2],
                TipoFlambagem.ENGASTADO_LIVRE));
        }

        void OnEngastadoEngastado()
        {
            txt_CoeficienteFlambagemInfo.text = $"K: {0.5f}";
            OnVinculosMudaram?.Invoke((
                Utils.ListaVinculos[0], 
                Utils.ListaVinculos[0],
                TipoFlambagem.ENGASTADO_ENGASTADO));
        }

        void OnEngastadoArticulado()
        {
            txt_CoeficienteFlambagemInfo.text = $"K: {0.7f}";
            OnVinculosMudaram?.Invoke((
                Utils.ListaVinculos[0], 
                Utils.ListaVinculos[1],
                TipoFlambagem.ENGASTADO_ARTICULADO));
        }

        void OnArticuladoArticulado()
        {
            txt_CoeficienteFlambagemInfo.text = $"K: {1f}";
            OnVinculosMudaram?.Invoke((
                Utils.ListaVinculos[1], 
                Utils.ListaVinculos[1],
                TipoFlambagem.ARTICULADO_ARTICULADO));
        }


        void OnMaterialMudado(int index)
        {
            MaterialPropriedades = Utils.ListaMateriais[index];
            ModuloElasticidade = MaterialPropriedades.ModuloElasticidade;
            txt_ModElasticidadeInfo.text = $"Modulo Elasticidade: {Utils.FormatarModElasticidade(MaterialPropriedades.ModuloElasticidade)}";
            sld_ModuloElasticidade.maxValue = MaterialPropriedades.ModuloElasticidade + 5e9f;
            sld_ModuloElasticidade.minValue = MaterialPropriedades.ModuloElasticidade - 5e9f;
            sld_ModuloElasticidade.value = MaterialPropriedades.ModuloElasticidade;
            try
            {
                sld_Carga.maxValue = MaterialPropriedades.TensaoUltimaCompressao * (float)SecaoPilar.Area;
            }
            catch { }
        }

        void OnCargaMudado(float valor) { 
            Carga = valor;
        }

        void OnSecaoPilarMudado(int index)
        {
            SecaoPilar = (ISecao)Utils.ListaSecoes[index];
            AtualizarOpcoes(index);
            try
            {
                sld_Carga.maxValue = MaterialPropriedades.TensaoUltimaCompressao * (float)SecaoPilar.Area;
            }
            catch { }
        }

        void OnTipoVinculoMudado(int index)
        {
            if (LocalVinculo == LocalVinculo.TOPO)
                VinculoTopo = Utils.ListaVinculos[index];
            else if (LocalVinculo == LocalVinculo.BASE)
                VinculoBase = Utils.ListaVinculos[index];
        }

        void OnAlturaPilarMudado(float valor) { 
            AlturaPilar = valor;
        }

        public void AtualizarOpcoes(int index)
        {
            List<TextMeshProUGUI> textos = new List<TextMeshProUGUI>()
        {
            txt_ParamA,
            txt_ParamB,
            txt_ParamC,
            txt_ParamD,
            txt_ParamE
        };

            List<Slider> sliders = new List<Slider>()
        {
            sld_ParamA,
            sld_ParamB,
            sld_ParamC,
            sld_ParamD,
            sld_ParamE
        };

            sliders.ForEach(x => x.gameObject.SetActive(false));
            textos.ForEach(x => x.gameObject.SetActive(false));

            var listaNomesParametros = Utils.ListaNomesParametros[index];

            for (var idx = 0; idx < listaNomesParametros.Count; idx++)
            {
                textos[idx].gameObject.SetActive(true);
                sliders[idx].gameObject.SetActive(true);
                textos[idx].text = listaNomesParametros[idx];
            }
        }
    }
}
