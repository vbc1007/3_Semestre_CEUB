using AppExemploSRP.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppExemploSRP.Services
{
    public class NotificacaoService
    {
        public void EnviarEmail(Cliente cliente, string email)
        {
            Console.WriteLine($"E-mail enviado para {cliente.Nome} no endereço {email}");
        }

        public void EnviarSMS(Cliente cliente)
        {
            Console.WriteLine($"SMS enviado para {cliente.Nome} no telefone {cliente.Telefone}");
        }
    }
}
