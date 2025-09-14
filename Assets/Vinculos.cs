using EstrutEdu.Enums;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

namespace EstrutEdu
{
    
    [Serializable]
    public class VinculoDict
    {
        public TipoVinculo tipoVinculo;
        public GameObject prefab;
    }

    public class Vinculos : MonoBehaviour
    {
        private GameObject _vinculoBaseAtual;
        private GameObject _vinculoTopoAtual;
        public Dictionary<TipoFlambagem, float> _valoresCoeficienteFlambagem;
        private Dictionary<TipoVinculo, IVinculo> _tiposVinculos;

        public Vector3 alvoEuler = new Vector3(0, 0, 0); // ângulo final

        //private Dictionary<TipoVinculo, GameObject> _prefabsVinculosTopo;

        //private Dictionary<TipoVinculo, GameObject> _prefabsVinculosBase;
        //public List<VinculoDict> VinculoBaseDict;
        //public List<VinculoDict> VinculoTopoDict;

        //[SerializeField]
        //private GameObject vinculoEngastadoTopoGO;

        //[SerializeField]
        //private GameObject vinculoEngastadoBaseGO;

        //[SerializeField]
        //private GameObject vinculoArticuladoTopoGO;

        //[SerializeField]
        //private GameObject vinculoArticuladoBaseGO;

        [SerializeField]
        private float _baseVinculo;
        public float BaseVinculo
        {
            get => _baseVinculo;
            set
            {
                _baseVinculo = value;
            }
        }

        [SerializeField]
        private float _alturaVinculo;

        public float AlturaVinculo
        {
            get => _alturaVinculo;
            set
            {
                _alturaVinculo = value;
            }
        }

        private MeshFilter _filtroMalhaVinculoTopo;
        private MeshFilter _filtroMalhaVinculoBase;
        public IVinculo VinculoTopo;
        public IVinculo VinculoBase;
        public GameObject VetorForcaGO;
        public GameObject VinculoTopoGO;
        public GameObject VinculoBaseGO;
        public VinculoEventos VinculoEventosTopo;
        public VinculoEventos VinculoEventosBase;
        

        public void AtualizarMalha()
        {
            if (VinculoTopo != null)
            {
                VinculoTopo.BaseSecao = BaseVinculo;
                VinculoTopo.AlturaSecao = AlturaVinculo;
            }
            
            if (VinculoBase != null)
            {
                VinculoBase.BaseSecao = BaseVinculo;
                VinculoBase.AlturaSecao = AlturaVinculo;
            }
        }

        public float CoeficienteFlambagem => _valoresCoeficienteFlambagem[TipoFlambagem];

        public TipoFlambagem TipoFlambagem
        {
            get
            {
                //object result;
                //Debug.Log($"{VinculoTopo.Nome.ToString()}_{VinculoBase.Nome.ToString()}");
                //Enum.TryParse(
                //    typeof(TipoFlambagem),
                //    $"{VinculoBase.Nome.ToString()}_{VinculoTopo.Nome.ToString()}",
                //    out result);
                //return (TipoFlambagem)result;
                return TipoFlambagem.ENGASTADO_ENGASTADO;
            }
        }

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

            //_prefabsVinculosTopo = new Dictionary<TipoVinculo, GameObject>()
            //{
            //    { TipoVinculo.ENGASTADO, vinculoEngastadoTopoGO },
            //    { TipoVinculo.ARTICULADO, vinculoArticuladoTopoGO }
            //};

            //_prefabsVinculosBase = new Dictionary<TipoVinculo, GameObject>()
            //{
            //    { TipoVinculo.ENGASTADO, vinculoEngastadoBaseGO },
            //    { TipoVinculo.ARTICULADO, vinculoArticuladoBaseGO }
            //};
            VinculoTopoGO = GameObject.Find("go_VinculoTopo");
            VinculoBaseGO = GameObject.Find("go_VinculoBase");
            VetorForcaGO = GameObject.Find("go_VetorForca");

            App = GameObject.Find("Camera").GetComponent<App>();
        }

        private App App;

        public void Start()
        {
            Menu_OnVinculoTopoMudou(App.Menu.VinculoTopo);
            Menu_OnVinculoBaseMudou(App.Menu.VinculoBase);

            App.Menu.OnVinculoTopoMudou += Menu_OnVinculoTopoMudou;
            App.Menu.OnVinculoBaseMudou += Menu_OnVinculoBaseMudou;
        }

        private void Menu_OnVinculoTopoMudou(IVinculo vinculoTopo)
        {
            VinculoTopo = vinculoTopo;
            if (_vinculoTopoAtual != null)
            {
                GameObject.Destroy(_vinculoTopoAtual);
            }
            var prefab = Resources.Load<GameObject>($"Prefabs/{VinculoTopo.VinculoTopo}");
            VetorForcaGO.transform.localPosition = new Vector3(0, VinculoTopo.Altura, 0);
            _vinculoTopoAtual = Instantiate(prefab, VinculoTopoGO.transform);
        }

        private void Menu_OnVinculoBaseMudou(IVinculo vinculoBase)
        {
            VinculoBase = vinculoBase;
            if (_vinculoBaseAtual != null)
            {
                GameObject.Destroy(_vinculoBaseAtual);
            }
            var prefab = Resources.Load<GameObject>($"Prefabs/{VinculoBase.VinculoBase}");
            _vinculoBaseAtual = Instantiate(prefab, VinculoBaseGO.transform);
        }

        float angulo = 90;
        private bool rotacionando = true;
        private Vector3 rot;
        public float velocidade = 180f;

        public void Update()
        {
            //VinculoBaseGO.transform.rotation = Quaternion.RotateTowards(
            //    VinculoBaseGO.transform.rotation,
            //    rotacaoAlvo,
            //    velocidade * Time.deltaTime
            //);

            //VinculoTopoGO.transform.rotation = Quaternion.RotateTowards(
            //    VinculoTopoGO.transform.rotation,
            //    rotacaoAlvo,
            //    velocidade * Time.deltaTime
            //);
        }

        public void MudarY(float y)
        {
            if (VinculoBaseGO != null && VinculoTopoGO != null) {
                VinculoTopoGO.transform.localPosition = new (
                    0, 
                    y / 2 + VinculoTopo.Altura / 2, 
                    0);
                VinculoBaseGO.transform.localPosition = new(
                    0,
                    -y / 2 - VinculoBase.Altura / 2,
                    0);
            }
        }

        public void Girar(Vector2 direcao)
        {
            rot = new Vector3(
                0, 
                Vector2.Angle(direcao, Vector2.right), 
                0);
            VinculoBaseGO.transform.eulerAngles = rot;
            VinculoTopoGO.transform.eulerAngles = rot;

        }

        public void AlterarSecao(float x, float y)
        {
            //if (rot.Equals(Quaternion.Euler(rot)))
            //{
            //    var auxiliar = x;
            //    x = y;
            //    y = auxiliar;
            //}
            Utils.AtualizarShape(_vinculoBaseAtual, 0, y * 100 / 2);
            Utils.AtualizarShape(_vinculoBaseAtual, 1, x * 100 / 2);
            Utils.AtualizarShape(_vinculoTopoAtual, 0, y * 100 / 2);
            Utils.AtualizarShape(_vinculoTopoAtual, 1, x * 100 / 2);
        }
    }
}