using EstrutEdu;
using EstrutEdu.Enums;
using System;

public static class Formulas
{
    public static double CargaCriticaEuler(
        float moduloElasticidade,
        ISecao secao,
        float comprimento,
        float coeficienteFlambagem)
    {
        var comprimentoEficaz = comprimento * coeficienteFlambagem;
        return (
            (Math.Pow(Math.PI, 2)
            * moduloElasticidade
            * secao.MenorMomentoInercia))
            / (Math.Pow(comprimentoEficaz, 2));
    }

    //public 
    //public static double DeslocamentoMaximo(
    //        float carga,
    //        float comprimento,
    //        ISecao secao,
    //        float coeficienteFlambagem,
    //        MaterialPropriedades materialPropriedades)
    //{
    //    var imperfeicaoInicial = comprimento / 1000;
    //    var cargaCritica = CargaCriticaEuler(
    //        materialPropriedades,
    //        secao,
    //        comprimento,
    //        coeficienteFlambagem);

    //    var raizTermo = Math.Sqrt(carga / (materialPropriedades.ModuloElasticidade * secao.MenorMomentoInercia));

    //    var termoSecante = (coeficienteFlambagem * comprimento / (2 * secao.RaioGiracao)) * raizTermo;

    //    //var deslocamentoMaximo = imperfeicaoInicial
    //    //    /(1 - (carga / cargaCritica));
    //    var deslocamentoMaximo = imperfeicaoInicial * ((1 / Math.Cos(termoSecante)) - 1);
    //    return deslocamentoMaximo;
    //}

    public static double DeslocamentoMaximo(
            float carga,
            float comprimento,
            ISecao secao,
            float coeficienteFlambagem,
            MaterialPropriedades materialPropriedades)
    {
        var imperfeicaoInicial = comprimento / 1000;
        var cargaCritica = CargaCriticaEuler(
            materialPropriedades.ModuloElasticidade,
            secao,
            comprimento,
            coeficienteFlambagem);
        double termoRadical = Math.Sqrt(carga / (materialPropriedades.ModuloElasticidade * secao.MenorMomentoInercia));
        double termoSecante = Math.PI * comprimento * coeficienteFlambagem * termoRadical / 2.0;
        double secante = 1.0 / Math.Cos(termoSecante);
        double deslocamentoMaximo = Math.Abs(imperfeicaoInicial * (secante - 1.0));
        return deslocamentoMaximo;
    }

    public static double Deslocamento(
            int pos,
            double deslocamentoMaximo,
            float alturaPilar,
            TipoFlambagem tipoFlambagem,
            int divisoes)
    {
        var alturaPasso = alturaPilar / divisoes;
        var y = alturaPasso * pos;
        var deslocamento = 0.0;
        if (tipoFlambagem == TipoFlambagem.ENGASTADO_ENGASTADO)
        {
            deslocamento = (deslocamentoMaximo / 2) 
                * (1 - Math.Cos((2 * Math.PI * y) / alturaPilar));
        }
        else if (tipoFlambagem == TipoFlambagem.ENGASTADO_LIVRE)
        {
            deslocamento = deslocamentoMaximo 
                * Math.Pow(y / alturaPilar, 2) 
                * (3 - (2 * (y / alturaPilar)));
        }
        else if (tipoFlambagem == TipoFlambagem.ENGASTADO_ARTICULADO)
        {
            deslocamento = deslocamentoMaximo 
                * Math.Sin(((Math.PI * y) / alturaPilar)) 
                * Math.Sin(((Math.PI * y) / (2 * alturaPilar)));
        }
        else if (tipoFlambagem == TipoFlambagem.ARTICULADO_ARTICULADO)
        {
            deslocamento = deslocamentoMaximo 
                * Math.Sin((Math.PI * y) / alturaPilar);
        }
        return deslocamento;
    }

    public static double IndiceEsbeltez(
        float coeficienteFlambagem,
        float alturaPilar,
        ISecao secao,
        float multiplicador)
    {
        return (coeficienteFlambagem * alturaPilar * multiplicador) / secao.RaioGiracao;
    }

    public static double TensaoNormal(float carga, float area) {
        return carga / area;
    }

    public static double TensaoCriticaEuler(float moduloElasticidade, double indiceEsbeltez)
    {
        return (Math.Pow(Math.PI, 2) * moduloElasticidade) / Math.Pow(indiceEsbeltez, 2);
    }

    public static double TensaoCriticaCarga(double cargaCritica, double area)
    {
        return cargaCritica / area;
    }

    public static double CargaAdmissivel(float cargaCritica, float fatorSeguranca)
    {
        return cargaCritica / fatorSeguranca;
    }
}