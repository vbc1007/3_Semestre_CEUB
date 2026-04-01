using System;
using System.Collections.Generic;
using System.Text;

namespace AppExemploSRP.Domain
{
    public class Cliente
    {
        public string Nome { get; set; }
        public string Endereco { get; set; }
        public string Telefone { get; set; }

        public Cliente(string nome, string endereco, string telefone)
        {
            Nome = nome;
            Endereco = endereco;
            Telefone = telefone;
        }

        public Cliente(string nome)
        {
            Nome = nome;
        }

        public Cliente()
        {
        }
    }
}
