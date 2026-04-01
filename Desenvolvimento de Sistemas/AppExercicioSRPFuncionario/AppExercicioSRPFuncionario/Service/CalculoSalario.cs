using AppExercicioSRPFuncionario.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppExercicioSRPFuncionario.Service
{
    public class CalculoSalario
    {
        public float CalcularSalario(Funcionario funcionario)
        {
            float salarioBase = 0;
            switch (funcionario.Cargo.ToLower())
            {
                case "gerente":
                    salarioBase = 3000;
                    break;

                case "analista":
                    salarioBase = 2000;
                    break;

                case "estagiario":
                    salarioBase = 1500;
                    break;

                default:
                    salarioBase = 1000;
                    break;
            }
            float salarioTotal = salarioBase * funcionario.HorasTrabalhadas;
            return salarioTotal;
        }
    }
}
    

