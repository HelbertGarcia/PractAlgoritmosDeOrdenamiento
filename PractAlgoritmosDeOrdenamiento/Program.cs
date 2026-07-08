using PractAlgoritmosDeOrdenamiento.Clases.Biblioteca;
using PractAlgoritmosDeOrdenamiento.Clases.Carrera;
using PractAlgoritmosDeOrdenamiento.Clases.Inventario;

internal class Program
{
    private static void Main(string[] args)
    {
        //Libro[] biblioteca = {
        //        new Libro(1, "El principito", "Antoine de Saint-Exupéry"),
        //        new Libro(2, "Cien años de soledad", "Gabriel García Márquez"),
        //        new Libro(3, "Don Quijote de la Mancha", "Miguel de Cervantes"),
        //        new Libro(4, "La Odisea", "Homero"),
        //        new Libro(5, "Harry Potter y la piedra filosofal", "J.K. Rowling")
        //    };

        //Console.WriteLine("==================================================");
        //Console.WriteLine("           CATÁLOGO ORIGINAL DE LIBROS            ");
        //Console.WriteLine("==================================================");
        //GestionBiblioteca.ImprimirLibros(biblioteca);

        //Console.WriteLine("\n==================================================");
        //Console.WriteLine("       INICIANDO ORDENAMIENTO (BUBBLE SORT)       ");
        //Console.WriteLine("==================================================");
        //GestionBiblioteca.OrdenarBibliotecaBurbuja(biblioteca);

        //Console.WriteLine("\n==================================================");
        //Console.WriteLine("          CATÁLOGO ORDENADO FINAL                 ");
        //Console.WriteLine("==================================================");
        //GestionBiblioteca.ImprimirLibros(biblioteca);

        //Producto[] inventarioMobiliario = {
        //        new Producto("Silla de Oficina", 250),
        //        new Producto("Lámpara de Escritorio", 120),
        //        new Producto("Organizador de Cables", 75),
        //        new Producto("Escritorio Ergonómico", 300),
        //        new Producto("Teclado de Membrana", 100),
        //        new Producto("Mouse Inalámbrico", 180),
        //        new Producto("Soporte para Laptop", 90),
        //        new Producto("Repisa Flotante", 220)
        //};

        //Console.WriteLine("=== INVENTARIO ORIGINAL ===");
        //GestionInventarioPrecios.ImprimirInventario(inventarioMobiliario);
        //Console.WriteLine();

        //Console.WriteLine("=== PROCESO DE ORDENAMIENTO (SELECTION SORT) ===");
        //GestionInventarioPrecios.OrdenarPreciosSeleccion(inventarioMobiliario);
        //Console.WriteLine();

        //Console.WriteLine("=== INVENTARIO ORDENADO POR PRECIO (ASCENDENTE) ===");
        //GestionInventarioPrecios.ImprimirInventario(inventarioMobiliario);

        RegistroLlegada[] registroDeLlegadas = {
                new RegistroLlegada("Corredor A", 58),
                new RegistroLlegada("Corredor B", 54),
                new RegistroLlegada("Corredor C", 60),
                new RegistroLlegada("Corredor D", 52),
                new RegistroLlegada("Corredor E", 57),
                new RegistroLlegada("Corredor F", 56),
                new RegistroLlegada("Corredor G", 59)
            };

        Console.WriteLine("=========================================================");
        Console.WriteLine("             REGISTRO DE LLEGADA EN VIVO                 ");
        Console.WriteLine("=========================================================");
        GestionCarrera.ImprimirTiempos(registroDeLlegadas);
        Console.WriteLine();

        Console.WriteLine("=========================================================");
        Console.WriteLine("    PROCESANDO TIEMPO REAL CON ALGORITMO DE INSERCIÓN    ");
        Console.WriteLine("=========================================================");
        GestionCarrera.OrdenarLlegadasInsercion(registroDeLlegadas);

        Console.WriteLine("\n=========================================================");
        Console.WriteLine("           TABLA DE POSICIONES FINAL                     ");
        Console.WriteLine("=========================================================");
        GestionCarrera.ImprimirTiempos(registroDeLlegadas);
    }
}