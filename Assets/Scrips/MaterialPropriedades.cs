using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace EstrutEdu
{
    public class MaterialPropriedades
    {
        public string Nome { get; private set; }
        public float ModuloElasticidade { get; private set; }
        public float TensaoEscoamentoCompressao { get; private set; }
        public float TensaoUltimaCompressao { get; private set; }
        public float CoeficientePoisson { get; private set; }
        public string NomeMaterialUnity { get; private set; } 
        public MaterialPropriedades(
            string nome, 
            float moduloElasticidade, 
            float tensaoEscoamentoCompressao,
            float tensaoUltimaCompressao,
            float coeficientePoisson, 
            string nomeMaterialUnity)
        {
            Nome = nome;
            ModuloElasticidade = moduloElasticidade;
            TensaoEscoamentoCompressao = tensaoEscoamentoCompressao;
            TensaoUltimaCompressao = tensaoUltimaCompressao;
            CoeficientePoisson = coeficientePoisson;
            NomeMaterialUnity = nomeMaterialUnity;
        }
    }
}
