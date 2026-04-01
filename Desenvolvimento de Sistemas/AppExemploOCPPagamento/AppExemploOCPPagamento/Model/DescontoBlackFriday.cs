using System;
using System.Collections.Generic;
using System.Text;

namespace AppExemploOCPPagamento.Model
{
    public class DescontoBlackFriday : IDesconto
    {
        public decimal CalcularDesconto(decimal valorCompra)
        {
            return valorCompra * 0.2m;
        }
    }
}
