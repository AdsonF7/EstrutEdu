using UnityEngine;

namespace EstrutEdu
{
    public class VinculoLivre : IVinculo
    {
        public float Altura => 0f;
        public float AlturaSecao { get; set; }
        public float BaseSecao { get; set; }
        public string Nome => "LIVRE";
        public string VinculoTopo => "VINCULO_LIVRE_TOPO";
        public string VinculoBase => "";

        public void AtualizarColisor(ref BoxCollider colisor)
        {
            
        }

        public void AtualizarMalha(ref MeshFilter filtroMalha)
        {
            var malha = new Mesh();
            malha.Clear();
            filtroMalha.mesh = malha;
        }
    }
}