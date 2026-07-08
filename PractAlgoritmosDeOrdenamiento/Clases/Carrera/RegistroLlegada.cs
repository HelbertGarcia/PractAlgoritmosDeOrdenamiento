namespace PractAlgoritmosDeOrdenamiento.Clases.Carrera
{
    public class RegistroLlegada
    {
        public string NombreCorredor { get; set; }
        public int TiempoSegundos { get; set; }

        public RegistroLlegada(string nombreCorredor, int tiempoSegundos)
        {
            NombreCorredor = nombreCorredor;
            TiempoSegundos = tiempoSegundos;
        }
    }
}
