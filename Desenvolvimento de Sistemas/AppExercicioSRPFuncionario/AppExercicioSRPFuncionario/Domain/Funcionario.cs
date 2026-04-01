using System;
using System.Collections.Generic;
using System.Text;

namespace AppExercicioSRPFuncionario.Domain
{
    public class Funcionario
    {
        public string Nome { get; set; }
        public string Cargo { get; set; }
        public int idFuncionario {  get; set; }
        public float Salario { get; set; }
        public int HorasTrabalhadas { get; set; }

    }
}
