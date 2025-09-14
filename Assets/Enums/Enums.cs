//enum TipoFlambagem
//{
//    Euler,
//    Timoshenko,
//    NonLinear
//}
namespace EstrutEdu.Enums
{
    [System.Serializable]
    public enum TipoFlambagem
    {
        ENGASTADO_ENGASTADO,
        ENGASTADO_ARTICULADO,
        ENGASTADO_LIVRE,
        ARTICULADO_ARTICULADO,
        ARTICULADO_LIVRE
    }

    [System.Serializable]
    public enum TipoVinculo
    {
        ENGASTADO,
        ARTICULADO,
        LIVRE,
        APOIADO
    }

    [System.Serializable]
    public enum LocalVinculo
    {
        TOPO,
        BASE
    }
}
