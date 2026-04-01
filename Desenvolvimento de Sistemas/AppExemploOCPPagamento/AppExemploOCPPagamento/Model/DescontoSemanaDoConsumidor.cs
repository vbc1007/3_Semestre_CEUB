using System;
using System.Collections.Generic;
using System.Text;

namespace AppExemploOCPPagamento.Model
{
    public class DescontoSemanaDoConsumidor : IDesconto
    {
        public decimal CalcularDesconto(decimal valorCompra)
        {
            return valorCompra * 0.15m;
        }
    }
}
