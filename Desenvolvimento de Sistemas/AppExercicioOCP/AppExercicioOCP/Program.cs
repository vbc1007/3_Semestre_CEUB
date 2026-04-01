using AppExercicioOCP.Model;

CalculadoraPagamento calculador = new CalculadoraPagamento();
decimal valorPagamento, valorDaCompra;

Console.WriteLine("Informe o valor da compra");
valorDaCompra = Convert.ToDecimal(Console.ReadLine());

valorPagamento = calculador.CalcularTotal(valorDaCompra, new DescontoCupom());
Console.WriteLine($"O valor da compra de R${valorDaCompra} resultou em {valorPagamento:C} depois de aplicado o desconto do Cupom");

valorPagamento = calculador.CalcularTotal(valorDaCompra, new DescontoQuantidade());
Console.WriteLine($"O valor da compra de R${valorDaCompra} resultou em R$ {valorPagamento} depois de aplicado o desconto Quantitativo");

valorPagamento = calculador.CalcularTotal(valorDaCompra, new DescontoSazonal());
Console.WriteLine($"O valor da compra de R${valorDaCompra} resultou em R$ {valorPagamento} depois de aplicado o desconto Sazonal");
