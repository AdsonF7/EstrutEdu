using NUnit.Framework;
using NUnit.Framework.Internal;
using System.Collections.Generic;
using UnityEngine;

namespace EstrutEdu
{
    public class VinculoEngastado : IVinculo
    {
        public float Altura => 2f;
        public float BaseSecao { get; set; }
        public float AlturaSecao { get; set; }
        public string Nome => "ENGASTADO";
        public string VinculoTopo => "VINCULO_ENGASTADO_TOPO";
        public string VinculoBase => "VINCULO_ENGASTADO_BASE";
        

        public void AtualizarMalha(ref MeshFilter filtroMalha)
        {
            if (filtroMalha == null) return;

            if (AlturaSecao == 0 || BaseSecao == 0) return;

            var malha = new Mesh();
            var vertices = new Vector3[12];
            vertices[0] = new Vector3(-BaseSecao * 5 / 2f, 0, -AlturaSecao * 5 / 2f);
            vertices[1] = new Vector3(BaseSecao * 5 / 2f, 0, -AlturaSecao * 5 / 2f);
            vertices[2] = new Vector3(BaseSecao * 5 / 2f, 0, AlturaSecao * 5 / 2f);
            vertices[3] = new Vector3(-BaseSecao * 5 / 2f, 0, AlturaSecao * 5 / 2f);
            vertices[4] = new Vector3(-BaseSecao * 5 / 2f, 0.25f, -AlturaSecao * 5 / 2f);
            vertices[5] = new Vector3(BaseSecao * 5 / 2f, 0.25f, -AlturaSecao * 5 / 2f);
            vertices[6] = new Vector3(BaseSecao * 5 / 2f, 0.25f, AlturaSecao * 5 / 2f);
            vertices[7] = new Vector3(-BaseSecao * 5 / 2f, 0.25f, AlturaSecao * 5 / 2f);
            vertices[8] = new Vector3(-BaseSecao / 2f, 0.5f, -AlturaSecao / 2f);
            vertices[9] = new Vector3(BaseSecao / 2f, 0.5f, -AlturaSecao / 2f);
            vertices[10] = new Vector3(BaseSecao / 2f, 0.5f, AlturaSecao / 2f);
            vertices[11] = new Vector3(-BaseSecao / 2f, 0.5f, AlturaSecao / 2f);
            var triangles = new int[60] {
                0, 5, 1, 0, 4, 5,
                1, 6, 2, 1, 5, 6,
                2, 7, 3, 2, 6, 7,
                3, 4, 0, 3, 7, 4,
                4, 9, 5, 4, 8, 9,
                5, 10, 6, 5, 9, 10,
                6, 11, 7, 6, 10, 11,
                7, 8, 4, 7, 11, 8,
                8, 10, 9, 8, 11, 10,
                0, 1, 2, 0, 2, 3
            };

            malha.Clear();
            malha.MarkDynamic();
            malha.vertices = vertices;
            malha.triangles = triangles;
            malha.RecalculateNormals();
            filtroMalha.mesh = malha;
        }

        public void AtualizarColisor(ref BoxCollider colisor)
        {
            if (colisor == null)
                return;
            colisor.center = new Vector3(0, 0.25f, 0);
            colisor.size = new Vector3(BaseSecao * 5, 0.5f, AlturaSecao * 5);
        }
    }
}
