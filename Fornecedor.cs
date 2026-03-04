using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudC_
{
    internal class Fornecedor
    {
        private int id;
        private string RazaoSocial;
        private string Telefone;
        private string cnpj;

        public int GetID()
        {
            return id;
        }

        public void SetID(int id)
        {
            this.id = id;
        }

        public string GetRazaoSocial()
        {
            return RazaoSocial;
        }

        public void setRazao(string RazaoSocial)
        {
            this.RazaoSocial = RazaoSocial;
        }

        public string GetTelefone()
        {
            return Telefone;
        }

        public void SetTelefone(string telefone)
        {
            this.Telefone = telefone;
        }

        public string GetCNPJ()
        {
            return cnpj;
        }
        public void SetCnpj(string cnpj)
        {
            this.cnpj = cnpj;
        }
    }
}
