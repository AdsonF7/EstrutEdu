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
    public class FlambagemMenu : MonoBehaviour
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

        public float _alturaPilar = 3f;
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
        public event Action<MaterialPropriedades> OnMaterialMudou;
        public event Action<ISecao> OnSecaoPilarMudou;
        public event Action<float> OnCargaMudou;
        public event Action<float> OnExageroMudou;
        public event Action<float> OnAlturaPilarMudou;
        public event Action<IVinculo> OnVinculoTopoMudou;
        public event Action<IVinculo> OnVinculoBaseMudou;
        public event Action<LocalVinculo> OnLocalVinculoMudou;
        #endregion

        #region COMPONENTES
        public TMP_Dropdown dd_SecaoPilar;
        public TMP_Dropdown dd_Material;
        public TMP_Dropdown dd_TipoVinculo;
        public Slider sld_ParamA;
        public Slider sld_ParamB;
        public Slider sld_ParamC;
        public Slider sld_ParamD;
        public Slider sld_ParamE;
        public Slider sld_AlturaPilar;
        public Slider sld_Exagero;
        public Slider sld_Carga;
        public TextMeshProUGUI txt_SecaoInfo;
        public TextMeshProUGUI txt_CargaInfo;
        public TextMeshProUGUI txt_CargaCriticaInfo;
        public TextMeshProUGUI txt_ModElasticidadeInfo;
        public TextMeshProUGUI txt_SecaoPilarInfo;
        public TextMeshProUGUI txt_ParamA;
        public TextMeshProUGUI txt_ParamB;
        public TextMeshProUGUI txt_ParamC;
        public TextMeshProUGUI txt_ParamD;
        public TextMeshProUGUI txt_ParamE;
        #endregion

        private void Start()
        {
            AlturaPilar = sld_AlturaPilar.value;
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

            MaterialPropriedades = Utils.ListaMateriais[dd_Material.value];
            SecaoPilar = Utils.ListaSecoes[dd_SecaoPilar.value];

            SeletorMenuLateral(dd_SecaoPilar.value);

            VinculoBase = Utils.ListaVinculos[0];
            VinculoTopo = Utils.ListaVinculos[0];

            dd_Material.onValueChanged.AddListener(OnMaterialMudado);
            dd_SecaoPilar.onValueChanged.AddListener(OnSecaoPilarMudado);
            dd_TipoVinculo.onValueChanged.AddListener(OnTipoVinculoMudado);
            sld_AlturaPilar.onValueChanged.AddListener(OnAlturaPilarMudado);
            sld_Carga.onValueChanged.AddListener(OnCargaMudado);
            sld_Exagero.onValueChanged.AddListener(OnExageroMudado);
            sld_ParamA.onValueChanged.AddListener(OnParamAMudado);
            sld_ParamB.onValueChanged.AddListener(OnParamBMudado);
            sld_ParamC.onValueChanged.AddListener(OnParamCMudado);
            sld_ParamD.onValueChanged.AddListener(OnParamDMudado);
            sld_ParamE.onValueChanged.AddListener(OnParamEMudado);
        }

        public void AlterarTxts(string info)
        {
            txt_SecaoInfo.text = info;
            txt_CargaInfo.text = $"Carga: {Carga:F2}N";
        }

        public void AlterarCargaCriticaInfo(double cargaCritica)
        {
            txt_CargaCriticaInfo.text = $"Carga Critica: {cargaCritica.ToString("E")}N";
        }

        void OnExageroMudado(float value) { Exagero = value; }
        void OnMaterialMudado(int index)
        {
            MaterialPropriedades = Utils.ListaMateriais[index];
        }
        void OnCargaMudado(float valor) { Carga = valor; }
        void OnSecaoPilarMudado(int index)
        {
            SecaoPilar = (ISecao)Utils.ListaSecoes[index];
            SeletorMenuLateral(index);
        }

        void OnTipoVinculoMudado(int index)
        {
            if (LocalVinculo == LocalVinculo.TOPO)
                VinculoTopo = Utils.ListaVinculos[index];
            else if (LocalVinculo == LocalVinculo.BASE)
                VinculoBase = Utils.ListaVinculos[index];
        }

        void OnAlturaPilarMudado(float valor) { AlturaPilar = valor; }

        void OnParamAMudado(float valor) { ParamA = valor; }

        void OnParamBMudado(float valor) { ParamB = valor; }

        void OnParamCMudado(float valor) { ParamC = valor; }

        void OnParamDMudado(float valor) { ParamD = valor; }

        void OnParamEMudado(float valor) { ParamE = valor; }

        public void TipoVinculoVisivel(bool visivel, LocalVinculo localVinculo)
        {
            dd_TipoVinculo.onValueChanged.RemoveAllListeners();
            dd_TipoVinculo.gameObject.SetActive(visivel);
            dd_TipoVinculo.onValueChanged.AddListener(OnTipoVinculoMudado);
            if (!visivel)
                return;

            LocalVinculo = localVinculo;

            if (LocalVinculo == LocalVinculo.BASE)
            {
                dd_TipoVinculo.value = Utils.ListaVinculos
                    .IndexOf(VinculoBase);
            }
            else if (LocalVinculo == LocalVinculo.TOPO)
            {
                dd_TipoVinculo.value = Utils.ListaVinculos
                    .IndexOf(VinculoTopo);
            }
            dd_TipoVinculo.RefreshShownValue();
        }


        public void SeletorMenuLateral(int index)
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
