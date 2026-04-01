using AppExercicioSRPFuncionario.Domain;
using AppExercicioSRPFuncionario.Service;

Funcionario funcionario = new Funcionario();
funcionario.Nome = "José das Couves";
funcionario.Cargo = "Gerente";
funcionario.HorasTrabalhadas = 8;

CalculoSalario calculoSalario = new CalculoSalario();
funcionario.Salario = calculoSalario.CalcularSalario(funcionario);

RelatorioDesempenho relatorioDesempenho = new RelatorioDesempenho();
string relatorio = relatorioDesempenho.GerarRelatorio(funcionario);
    Console.WriteLine(relatorio);




