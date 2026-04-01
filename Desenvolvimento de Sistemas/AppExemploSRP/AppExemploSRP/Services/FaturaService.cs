using AppExemploSRP.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppExemploSRP.Services
{
    public class FaturaService
    {
        public string GerarFatura(Cliente cliente)
        {
            string fatura = "";
            fatura = $"-------Fatura-------\r\n" +
                $"Cliente : {cliente.Nome}\r\n" +
                $"Endereço : {cliente.Endereco}" +
                $"Telefone : {cliente.Telefone}\r\n" +
                $"Data de Geração da Fatura {DateTime.Now:dd/MM/yyyy}" +
                $"---------Fatura Gerada com sucesso--------";

            return fatura;
        }
    }
}
