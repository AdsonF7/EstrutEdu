using UnityEngine;

namespace EstrutEdu {
    public class VinculoArticulado : IVinculo
    {
        public float Altura => 2f;

        public float AlturaSecao { get; set; }
        public float BaseSecao { get; set; }
        public string Nome => "ARTICULADO";
        public string VinculoTopo => "VINCULO_ARTICULADO_TOPO";
        public string VinculoBase => "VINCULO_ARTICULADO_BASE";

    }
}