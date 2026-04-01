using System;
using System.Collections.Generic;
using System.Text;

namespace AppExercicioOCP.Model
{
    public class DescontoSazonal : IDesconto
    {
        public decimal CalcularDesconto(decimal valorCompra)
        {
            if (DateTime.Now.Month == 3)
            {
                return valorCompra * 0.15m;
            }

            else if (DateTime.Now.Month == 6)
            {
                return valorCompra * 0.10m;
            }

            else if (DateTime.Now.Month == 11)
            {
                return valorCompra * 0.5m;
            }

            else
            {
                return valorCompra;
            }
        }
    }
}
