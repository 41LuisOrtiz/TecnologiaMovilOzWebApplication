using TecnologiaMovilOzWebApplication.Commons.Models;
using TecnologiaMovilOzWebApplication.Entidades;

namespace TecnologiaMovilOzWebApplication.Featuress.Moviles.Interfases
{
    public interface MarcaAppServiceInterface
    {
        Task<List<Marca>> ObtenerMarcas();
        Task<ApiResponse<Marca>> GuardarMarca(Marca Marca);
        Task ActualizarMarca(Marca Marca);
    }
}
