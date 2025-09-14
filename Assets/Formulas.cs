using EstrutEdu;
using EstrutEdu.Enums;
using System;

public static class Formulas
{
    public static double CargaCriticaEuler(
             MaterialPropriedades materialPropriedades,
             ISecao secao,
             float comprimento,
             float coeficienteFlambagem)
    {
        var comprimentoEficaz = comprimento * coeficienteFlambagem;
        return (
            (Math.Pow(Math.PI, 2)
            * materialPropriedades.ModuloElasticidade
            * secao.MenorMomentoInercia))
            / (Math.Pow(comprimentoEficaz, 2));
    }

    public static double DeslocamentoMaximo(
            float carga,
            float comprimento,
            ISecao secao,
            float coeficienteFlambagem,
            MaterialPropriedades materialPropriedades)
    {
        var imperfeicaoInicial = comprimento / 1000;
        var cargaCritica = CargaCriticaEuler(
            materialPropriedades,
            secao,
            comprimento,
            coeficienteFlambagem);

        var raizTermo = Math.Sqrt(carga / (materialPropriedades.ModuloElasticidade * secao.Area));

        var termoSecante = (coeficienteFlambagem * comprimento / (2 * secao.RaioGiracao)) * raizTermo;

        //var deslocamentoMaximo = imperfeicaoInicial
        //    /(1 - (carga / cargaCritica));
        var deslocamentoMaximo = imperfeicaoInicial * ((1 / Math.Cos(termoSecante)) - 1);
        return deslocamentoMaximo;
    }

    public static double Deslocamento(
            int pos,
            double deslocamentoMaximo,
            float comprimento,
            TipoFlambagem tipoFlambagem,
            int divisoes)
    {
        var alturaPasso = comprimento / divisoes;
        var y = alturaPasso * pos;
        //var x = deslocamentoMaximo * Math.Sin(
        //    (Math.PI * y)
        //    /(coeficienteFlambagem * comprimento));
        //var deslocamento = deslocamentoMaximo * Math.Sin((Math.PI * y) / comprimento);
        var deslocamento = 0.0;
        if (tipoFlambagem == TipoFlambagem.ENGASTADO_ENGASTADO)
        {
            deslocamento = (deslocamentoMaximo / 2) * (1 - Math.Cos(2 * Math.PI * y / comprimento));
        }
        else if (tipoFlambagem == TipoFlambagem.ENGASTADO_LIVRE)
        {
            deslocamento = deslocamentoMaximo * (1 - Math.Cos(Math.PI * y / (2 * comprimento)));
        }
        else if (tipoFlambagem == TipoFlambagem.ENGASTADO_ARTICULADO)
        {
            deslocamento = deslocamentoMaximo * (1 - Math.Cos(Math.PI * y / comprimento));
        }
        return deslocamento;
    }
}