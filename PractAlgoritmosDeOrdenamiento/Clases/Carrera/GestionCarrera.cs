namespace PractAlgoritmosDeOrdenamiento.Clases.Carrera
{
    public class GestionCarrera
    {
        public static void OrdenarLlegadasInsercion(RegistroLlegada[] listaDeLlegadas)
        {
            int cantidadDeLlegadas = listaDeLlegadas.Length;

            for (int indiceParaInsertar = 1; indiceParaInsertar < cantidadDeLlegadas; indiceParaInsertar++)
            {
                RegistroLlegada corredorActualParaInsertar = listaDeLlegadas[indiceParaInsertar];

                int posicionDeComparacion = indiceParaInsertar - 1;

                while (posicionDeComparacion >= 0 && listaDeLlegadas[posicionDeComparacion].TiempoSegundos > corredorActualParaInsertar.TiempoSegundos)
                {
                    listaDeLlegadas[posicionDeComparacion + 1] = listaDeLlegadas[posicionDeComparacion];
                    posicionDeComparacion = posicionDeComparacion - 1;
                }

                listaDeLlegadas[posicionDeComparacion + 1] = corredorActualParaInsertar;

                Console.WriteLine($"\n[Paso {indiceParaInsertar}] Insertando a '{corredorActualParaInsertar.NombreCorredor}' con {corredorActualParaInsertar.TiempoSegundos}s:");
                ImprimirProgresoPasoAPaso(listaDeLlegadas, indiceParaInsertar);
            }
        }
        public static void ImprimirTiempos(RegistroLlegada[] listaDeLlegadas)
        {
            for (int posicion = 0; posicion < listaDeLlegadas.Length; posicion++)
            {
                Console.WriteLine($" Posición {posicion + 1}: {listaDeLlegadas[posicion].NombreCorredor} - {listaDeLlegadas[posicion].TiempoSegundos}s");
            }
        }

        private static void ImprimirProgresoPasoAPaso(RegistroLlegada[] listaDeLlegadas, int limiteOrdenado)
        {
            Console.Write("  Progreso: [ ");
            for (int i = 0; i < listaDeLlegadas.Length; i++)
            {
                Console.Write($"{listaDeLlegadas[i].TiempoSegundos}s");

                if (i == limiteOrdenado)
                {
                    Console.Write(" | ");
                }
                else if (i < listaDeLlegadas.Length - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine(" ]");
        }
    }
}
