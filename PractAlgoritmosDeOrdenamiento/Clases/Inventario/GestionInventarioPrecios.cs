namespace PractAlgoritmosDeOrdenamiento.Clases.Inventario
{
    public static class GestionInventarioPrecios
    {
        public static void OrdenarPreciosSeleccion(Producto[] listaDeProductos)
        {
            int cantidadDeProductos = listaDeProductos.Length;

            for (int posicionACompletar = 0; posicionACompletar < cantidadDeProductos - 1; posicionACompletar++)
            {
                int indiceDelPrecioMenor = posicionACompletar;

                for (int indiceDeBusqueda = posicionACompletar + 1; indiceDeBusqueda < cantidadDeProductos; indiceDeBusqueda++)
                {
                    double precioCandidato = listaDeProductos[indiceDeBusqueda].Precio;
                    double precioMenorActual = listaDeProductos[indiceDelPrecioMenor].Precio;

                    if (precioCandidato < precioMenorActual)
                    {
                        indiceDelPrecioMenor = indiceDeBusqueda;
                    }
                }

                Console.WriteLine($"Paso {posicionACompletar + 1}: El índice de selección mínima encontrado es el [{indiceDelPrecioMenor}] (Precio: {listaDeProductos[indiceDelPrecioMenor].Precio} RD$)");

                if (indiceDelPrecioMenor != posicionACompletar)
                {
                    Producto productoTemporal = listaDeProductos[posicionACompletar];
                    listaDeProductos[posicionACompletar] = listaDeProductos[indiceDelPrecioMenor];
                    listaDeProductos[indiceDelPrecioMenor] = productoTemporal;
                }
            }
        }

        public static void ImprimirInventario(Producto[] listaDeProductos)
        {
            for (int indice = 0; indice < listaDeProductos.Length; indice++)
            {
                Console.WriteLine($"Índice [{indice}] -> {listaDeProductos[indice].Nombre}: {listaDeProductos[indice].Precio} RD$");
            }
        }
    }
}
