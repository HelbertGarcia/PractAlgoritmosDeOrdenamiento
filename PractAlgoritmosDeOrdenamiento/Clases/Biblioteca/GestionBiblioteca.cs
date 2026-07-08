using PractAlgoritmosDeOrdenamiento.Clases.Biblioteca;

public static class GestionBiblioteca
{
    public static void OrdenarBibliotecaBurbuja(Libro[] listaDeLibros)
    {
        int cantidadTLibros = listaDeLibros.Length;
        bool intercambio;

        for (int numeroDePasada = 0; numeroDePasada < cantidadTLibros - 1; numeroDePasada++)
        {
            intercambio = false;

            for (int iLibroActual = 0; iLibroActual < cantidadTLibros - numeroDePasada - 1; iLibroActual++)
            {
                Libro libroActual = listaDeLibros[iLibroActual];
                Libro libroSiguiente = listaDeLibros[iLibroActual + 1];

                if (string.Compare(libroActual.Titulo, libroSiguiente.Titulo) > 0)
                {
                    Libro espacioTemporal = listaDeLibros[iLibroActual];
                    listaDeLibros[iLibroActual] = listaDeLibros[iLibroActual + 1];
                    listaDeLibros[iLibroActual + 1] = espacioTemporal;

                    intercambio = true;
                }
            }

            Console.WriteLine($"\n--> Estado de la biblioteca tras la PASADA N° {numeroDePasada + 1}:");
            ImprimirLibros(listaDeLibros);

            if (!intercambio)
            {
                Console.WriteLine("\n[Info] No se realizaron intercambios en esta pasada. ¡El catálogo ya está ordenado!");
                break;
            }
        }
    }

    public static void ImprimirLibros(Libro[] listaDeLibros)
    {
        foreach (Libro libro in listaDeLibros)
        {
            Console.WriteLine($"   - {libro.Titulo} (Escrito por: {libro.Autor})");
        }
    }
}