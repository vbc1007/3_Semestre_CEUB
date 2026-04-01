using AppExemploSRP.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppExemploSRP.Services
{
    public class ClienteValidador
    {
       public bool Valido { get; set; }
       public string[] Erros { get; set; }
       
       public bool Validar(Cliente cliente)
        {
            if(string.IsNullOrWhiteSpace(cliente.Nome))
            {
                Console.WriteLine("Nome do cliente é obrigatorio");
                return false;
            }

            if(cliente.Nome.Trim().Length < 3)
            {
                Console.WriteLine("Nome do cliente deve conter no minimo 3 caracteres");
                return false;
            }

            Console.WriteLine("Dados do cliente validados com sucesso!!!");
            return true;
        }
    }
}
