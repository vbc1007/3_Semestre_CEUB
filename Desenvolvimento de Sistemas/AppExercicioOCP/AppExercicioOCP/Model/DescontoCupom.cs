using System;
using System.Collections.Generic;
using System.Text;

namespace AppExercicioOCP.Model
{
    public class DescontoCupom : IDesconto
    {   
        public decimal CalcularDesconto(decimal valorCompra)
        {
            return 50;
        }
    }
}
