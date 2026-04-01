using AppExemploSRP.Domain;
using AppExemploSRP.Model;
using AppExemploSRP.Services;

//ClienteViolacaoSRP cliente = new ClienteViolacaoSRP("JOSE DAS COUVES", "QNL 01 BLOCO C", "061 3232 7070");
//cliente.EnviarEmail("Jose das Alfaces", "jose@gmail.com");
//cliente.GerarFatura();
//cliente.SalvarCliente();

//ClienteViolacaoSRP cliente2 = new ClienteViolacaoSRP("Marias das Alfaces");
//ClienteViolacaoSRP cliente3 = new ClienteViolacaoSRP();

Cliente cliente = new Cliente();
cliente.Nome = "JOSE DAS COUVES";
cliente.Endereco = "QNA 32 CONJUNTO B CASA 30";
cliente.Telefone = "61 9999 7070";

ClienteValidador validador = new ClienteValidador();
FaturaService faturaService = new FaturaService();
NotificacaoService notificacaoService = new NotificacaoService();

if(validador.Validar(cliente))
{
    string fatura = faturaService.GerarFatura(cliente);
    Console.WriteLine(fatura);
    notificacaoService.EnviarSMS(cliente);
    notificacaoService.EnviarEmail(cliente, "jose@gmail.com");
}