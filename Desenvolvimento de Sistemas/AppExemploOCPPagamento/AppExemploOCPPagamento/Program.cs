using AppExemploOCPPagamento.Model;

CalculadoraPagamento calculador = new CalculadoraPagamento();
decimal valorPagamento, valorDaCompra;

Console.WriteLine("Informe o valor da compra!");
valorDaCompra = Convert.ToDecimal(Console.ReadLine());

valorPagamento = calculador.CalcularTotal(valorDaCompra, new DescontoBlackFriday());
Console.WriteLine($"O valor da compra de R${valorDaCompra} resultou em R$ {valorPagamento} depois de aplicado o desconto da Black Friday");

valorPagamento = calculador.CalcularTotal(valorDaCompra, new DescontoCupom());
Console.WriteLine($"O valor da compra de R${valorDaCompra} resultou em {valorPagamento:C} depois de aplicado o desconto de Cupom");

valorPagamento = calculador.CalcularTotal(valorDaCompra, new DescontoSemanaDoConsumidor());
Console.WriteLine($"O valor da compra de R${valorDaCompra} resultou em R$ {valorPagamento} depois de aplicado o desconto da Semana do Consumidor");



