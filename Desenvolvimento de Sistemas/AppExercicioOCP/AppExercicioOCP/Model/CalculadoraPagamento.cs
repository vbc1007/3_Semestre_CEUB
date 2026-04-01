using System;
using System.Collections.Generic;
using System.Text;

namespace AppExercicioOCP.Model
{
    public class CalculadoraPagamento
    {
        public decimal CalcularTotal(decimal valorCompra,IDesconto desconto)
        {
            return valorCompra - desconto.CalcularDesconto(valorCompra);
        }
    }
}
