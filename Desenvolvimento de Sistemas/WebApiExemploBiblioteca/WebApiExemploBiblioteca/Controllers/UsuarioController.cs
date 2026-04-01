using Microsoft.AspNetCore.Mvc;
using WebApiExemploBiblioteca.Entidades;

namespace WebApiExemploBiblioteca.Controllers
{

    [ApiController]
    [Route("[controller]")]

    public class UsuarioController : Controller
    {
        [HttpGet("MostrarUsario")]
        public string MostrarUsuario(int idUsuario, string nomeUsuario, string cpfUsuario, string enderecoUsuario,
                                     string cidadeUsuario, string celularUsuario)
        {
            Usuario usuario = new Usuario();
            usuario.Nome = nomeUsuario;
            usuario.Id = idUsuario;
            usuario.Cpf = cpfUsuario;
            usuario.Endereco = enderecoUsuario;
            usuario.Cidade = cidadeUsuario;
            usuario.Celular = celularUsuario;

            string resultado = $"Nome : {usuario.Nome} - Id : {usuario.Id} - Cpf : {usuario.Cpf} " +
                               $"- Endereço : {usuario.Endereco} - Cidade : {usuario.Cidade} " +
                               $"- Celular : {usuario.Celular}/";

            return resultado;
        }
        [HttpGet("MostrarUsuarioJSON")]
        public IActionResult MostrarUsuarioJSON(int idUsuario, string nomeUsuario, string cpfUsuario, string enderecoUsuario,
                                     string cidadeUsuario, string celularUsuario)
        {
            Usuario usuario = new Usuario();
            usuario.Nome = nomeUsuario;
            usuario.Id = idUsuario;
            usuario.Cpf = cpfUsuario;
            usuario.Endereco = enderecoUsuario;
            usuario.Cidade = cidadeUsuario;
            usuario.Celular = celularUsuario;
           
            return Ok(usuario);
        }
    }
}
