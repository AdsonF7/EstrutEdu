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
    }
}