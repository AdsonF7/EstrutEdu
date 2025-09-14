using EstrutEdu;
using EstrutEdu.Enums;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

namespace EstrutEdu {

    public class VinculoEventos : MonoBehaviour
    {
        public Camera cam;
        public GameObject dd_TipoVinculo;
        public RectTransform canvasTransform;
        public App App;
        public LocalVinculo LocalVinculo;

        //void AtualizarMalha()
        //{
        //    MeshFilter filtroMalha = GetComponent<MeshFilter>();
        //    if (filtroMalha == null)
        //        filtroMalha = gameObject.AddComponent<MeshFilter>();
        //    if (TipoVinculo != null)
        //        TipoVinculo.AtualizarMalha(ref filtroMalha);
        //}

        //public TipoVinculo TipoVinculo;
        //public GameObject go_Apoiado { get; private set; }
        //public GameObject go_Engastado { get; private set; }
        //public Vinculo(TipoVinculo tipoVinculo, LocalVinculo localVinculo, Vector3 comprimento)
        //{
        //    go_Apoiado = GameObject.Find("go_Apoiado");
        //    go_Engastado = GameObject.Find("go_Engastado");
        //}

        //public void mudarVinculo(TipoVinculo tipoVinculo)
        //{
        //    if (tipoVinculo == TipoVinculo.ENGASTADO)
        //    {
        //        Instantiate(go_Engastado);
        //    }
        //    else if (tipoVinculo == TipoVinculo.APOIADO)
        //    {
        //        Instantiate(go_Apoiado);
        //    }
        //    TipoVinculo = tipoVinculo;
        //}

        private void Start()
        {
            App = GameObject.Find("Camera").GetComponent<App>();
        }

        void Update()
        {
            if (Input.GetMouseButtonDown(0)) // clique esquerdo
            {
                if (EventSystem.current.IsPointerOverGameObject())
                {
                    GameObject clickedUI = EventSystem.current.currentSelectedGameObject;

                    if (clickedUI == null || !clickedUI.transform.IsChildOf(dd_TipoVinculo.transform))
                    {
                        App.Menu.TipoVinculoVisivel(false, LocalVinculo);
                    }

                    return;
                }

                Ray ray = cam.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit))
                {
                    if (hit.collider.CompareTag("Clicavel"))
                    {
                        if (hit.collider.gameObject == gameObject)
                        {
                            App.Menu.TipoVinculoVisivel(true, LocalVinculo);
                        }
                    }

                    else
                    {
                        App.Menu.TipoVinculoVisivel(false, LocalVinculo);
                    }
                }
                else
                {
                    App.Menu.TipoVinculoVisivel(false, LocalVinculo);
                }
            }
        }

        void ShowMenuAtMouse()
        {
            dd_TipoVinculo.SetActive(true);

            Vector2 pos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasTransform,
                Input.mousePosition,
                null,
                out pos
            );

            dd_TipoVinculo.GetComponent<RectTransform>().anchoredPosition = pos;
        }

        void OnObjectClicked()
        {
            Debug.Log("Objeto clicado: " + this.name);
        }

    }
}
