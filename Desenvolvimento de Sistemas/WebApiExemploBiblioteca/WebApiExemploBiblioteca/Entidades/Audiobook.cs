namespace WebApiExemploBiblioteca.Entidades
{
    public class Audiobook : Livro
    {
        public string Narrador { get; set; }
        public int DuracaoMinutos { get; set; }

        public override DateTime CalcularPrazo()
        {
            return DateTime.Now.AddDays(10);
        }
    }
}
