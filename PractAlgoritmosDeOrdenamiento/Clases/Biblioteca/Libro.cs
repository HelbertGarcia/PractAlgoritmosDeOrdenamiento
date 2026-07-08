namespace PractAlgoritmosDeOrdenamiento.Clases.Biblioteca
{
    public class Libro
    {
        public Libro(int id, string titulo, string autor)
        {
            Id = id;
            Titulo = titulo;
            Autor = autor;
        }
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
    }
}
