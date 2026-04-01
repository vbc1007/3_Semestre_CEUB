using System;
using System.Collections.Generic;
using System.Text;

namespace AppExercicioOCP.Model
{
    public class DescontoQuantidade : IDesconto
    {
         public decimal CalcularDesconto(decimal valorCompra)
        {
            if (valorCompra > 200)
            {
                return valorCompra * 0.2m;
            }

            else if ((valorCompra > 50) && (valorCompra <= 200))
            {
                return valorCompra * 0.1m;
            }

            else
            {
                return valorCompra;
            }
        }
    }
}
