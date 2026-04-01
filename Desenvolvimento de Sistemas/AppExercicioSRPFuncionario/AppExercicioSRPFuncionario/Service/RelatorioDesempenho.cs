using AppExercicioSRPFuncionario.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppExercicioSRPFuncionario.Service
{
    public class RelatorioDesempenho
    {
        public string GerarRelatorio(Funcionario funcionario)
        {
            string relario = $"---------- Relatorio Funcionario ----------\n" +
                $"   Nome: {funcionario.Nome}\r\n" +
                $"   Cargo: {funcionario.Cargo}\r\n" +
                $"   Horas Trabalhadas: {funcionario.HorasTrabalhadas}\r\n" +
                $"   Sálario: {funcionario.Salario:C}\r\n" +
                $"-------------------------------------------";

            return relario;
        }
    }
}
