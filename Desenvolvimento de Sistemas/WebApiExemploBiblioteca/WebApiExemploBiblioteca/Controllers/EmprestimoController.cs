using Microsoft.AspNetCore.Mvc;
using WebApiExemploBiblioteca.Entidades;

namespace WebApiExemploBiblioteca.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmprestimoController : Controller
    {
        [HttpGet("MostrarDadoEmprestimo")]
        public string MostrarDadoEmprestimo(int idEmprestimo, int IdLivro, int IdCliente, DateTime dataEmprestimo )
        {
            Emprestimo emprestimo = new Emprestimo();
            emprestimo.Id = idEmprestimo;
            emprestimo.IdLivro = IdLivro;
            emprestimo.IdCliente = IdCliente;
            emprestimo.DataEmprestimo = dataEmprestimo;
            string resultado = $"Dados do emprestimo : \r\n + " +
                               $"Id do Emprestimo: {emprestimo.Id}\r\n" + 
                               $"Id do Livro Emprestado: {emprestimo.IdLivro}\r\n" + 
                               $"Id do Cliente: {emprestimo.IdCliente}\r\n" + 
                               $"Data do Emprestimo: {emprestimo.DataEmprestimo}";

            return resultado;
        }

        [HttpPost("RealizarEmprestimo")]
        public IActionResult RealizarEmprestimo(int idEmprestimo, int IdLivro, int IdCliente, DateTime dataEmprestimo, int tipoLivro)
        {
            Emprestimo emprestimo = new Emprestimo();
            emprestimo.Id = idEmprestimo;
            emprestimo.IdLivro = IdLivro;
            emprestimo.IdCliente = IdCliente;
            emprestimo.DataEmprestimo = dataEmprestimo;
            switch(tipoLivro)
            {
                case 1: //Livro Fisico
                    LivroFisico livroFisico = new LivroFisico();
                    emprestimo.DataEntrega = livroFisico.CalcularPrazo();
                    break;

                    case 2: //Ebook
                    Ebook livroEbook = new Ebook();
                    emprestimo.DataEntrega = livroEbook.CalcularPrazo();
                    break;

                    case 3: //AudioBook
                    Audiobook audiobook = new Audiobook();
                    emprestimo.DataEntrega = audiobook.CalcularPrazo();
                    break;
                default:
                    return BadRequest("Tipo de livro inválido. Use 1 para Livro Físico, 2 para Ebook ou 3 para Audiobook.");
            }
          

            return Ok(emprestimo);
        }
    }
}
