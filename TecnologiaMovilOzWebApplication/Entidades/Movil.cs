namespace TecnologiaMovilOzWebApplication.Entidades
{
    public class Movil
    {
        public int Id { get; set; }
        public string Modelo { get; set; }
        public int IdMarca { get; set; }
        public string Descripcion { get; set; }
        public double Precio { get; set; }
        public int IdCategoria { get; set; }
        public bool Activo { get; set; }
    }
}
