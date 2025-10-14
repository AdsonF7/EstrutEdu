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
    }
}
