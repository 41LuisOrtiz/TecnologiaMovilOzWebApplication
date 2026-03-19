using TecnologiaMovilOzWebApplication.Entidades;
namespace TecnologiaMovilOzWebApplication.Infrastructure.Interface
{
    public interface IMovilRepository
    {
        Task<List<Movil>> ObtenerMoviles();
        Task<Movil> ObtenerMovilPorId(int id);
        Task GuardarMovil(Movil movil);
        Task ActualizarMovil(Movil movil);
        Task EliminarMovil(int id);
    }
}
