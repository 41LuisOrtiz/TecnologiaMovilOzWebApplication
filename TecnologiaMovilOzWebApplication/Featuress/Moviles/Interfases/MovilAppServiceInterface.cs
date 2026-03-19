using TecnologiaMovilOzWebApplication.Commons.Models;
using TecnologiaMovilOzWebApplication.Entidades;
using TecnologiaMovilOzWebApplication.Featuress.Moviles.Datos;
namespace TecnologiaMovilOzWebApplication.Featuress.Moviles.Interfases
{
    public interface MovilAppServiceInterface
    {
        Task<List<Movil>> ObtenerMoviles();
        Task<ApiResponse<Movil>> GuardarMovil(Movil movil);
        Task ActualizarMovil(Movil movil);
        Task<Movil> ObtenerMovilPorId(int id);
        Task InactivarMovil(int id);
        Task<List<MovilDatos>> ObtenerMovilesParaUsuario();
    }
}
