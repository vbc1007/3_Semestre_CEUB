using Microsoft.AspNetCore.Mvc;
using WebApiExemploBiblioteca.Entidades;

namespace WebApiExemploBiblioteca.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class LivroController : Controller
    {
        [HttpGet("MostrarLivroFisico")]
        public string MostrarLivro(int idLivro, string nomeLivro, string autorLivro, string editoraLivro, DateTime datapublicacaoLivro, string corredorLivro)
        {
            LivroFisico livro = new LivroFisico();
            livro.Titulo = nomeLivro;
            livro.Id = idLivro;
            livro.Autor = autorLivro;
            livro.Editora = editoraLivro;
            livro.DataPublicacao = datapublicacaoLivro;
            livro.Corredor = corredorLivro;

            string resultado = $"Id Livro : {livro.Id} - Título : {livro.Titulo} - Autor : {livro.Autor} - Editora : {livro.Editora} " +
                               $"- Data Publicação : {livro.DataPublicacao} - Corredor : {livro.Corredor}";

            return resultado;
        }
        [HttpGet("MostrarLivroFisicoJSON")]
        public IActionResult MostrarLivroJSON(int idLivro, string nomeLivro, string autorLivro, string editoraLivro, DateTime datapublicacaoLivro, string corredorLivro)
        {
            LivroFisico livro = new LivroFisico();
            livro.Titulo = nomeLivro;
            livro.Id = idLivro;
            livro.Autor = autorLivro;
            livro.Editora = editoraLivro;
            livro.DataPublicacao = datapublicacaoLivro;
            livro.Corredor = corredorLivro;

            return Ok(livro);

        }

        [HttpGet("MostrarAudioBookJSON")]
        public IActionResult MostrarAudioBookJSON(int idLivro, string nomeLivro, string autorLivro, string editoraLivro, DateTime datapublicacaoLivro
              string narradorLivro, int duracaoMinutos)
        {
            Audiobook audiobook = new Audiobook();
            audiobook.Titulo = nomeLivro;
            audiobook.Id = idLivro;
            audiobook.Autor = autorLivro;
            audiobook.Editora = editoraLivro;
            audiobook.DataPublicacao = datapublicacaoLivro;
            audiobook.Narrador = narradorLivro;
            audiobook.DuracaoMinutos = duracaoMinutos;

            return Ok(audiobook);
        }

        [HttpGet("MostrarEbookJSON")]
        public IActionResult MostrarEbookJSON(int idLivro, string nomeLivro, string autorLivro, string editoraLivro, DateTime datapublicacaoLivro
              string urlDownload)
        {
            Ebook ebook = new Ebook();
            ebook.Titulo = nomeLivro;
            ebook.Id = idLivro;
            ebook.Autor = autorLivro;
            ebook.Editora = editoraLivro;
            ebook.DataPublicacao = datapublicacaoLivro;
            ebook.UrlDownload = urlDownload;

            return Ok(ebook);
        }
    }
}
