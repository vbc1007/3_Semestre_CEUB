using System;
using System.Collections.Generic;
using System.Text;

namespace AppExemploOCPPagamento.Model
{
    public interface IDesconto
    {
        public decimal CalcularDesconto(decimal valorCompra);
    }
}
