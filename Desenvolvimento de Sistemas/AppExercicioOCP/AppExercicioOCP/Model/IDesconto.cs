using System;
using System.Collections.Generic;
using System.Text;

namespace AppExercicioOCP.Model
{
    public interface IDesconto
    {
        public decimal CalcularDesconto(decimal valorCompra);
    }
}
