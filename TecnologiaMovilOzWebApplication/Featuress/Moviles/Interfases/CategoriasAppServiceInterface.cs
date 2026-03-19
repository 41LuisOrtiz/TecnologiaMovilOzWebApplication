using TecnologiaMovilOzWebApplication.Commons.Models;
using TecnologiaMovilOzWebApplication.Entidades;

namespace TecnologiaMovilOzWebApplication.Featuress.Moviles.Interfases
{
    public interface CategoriasAppServiceInterface
    {
        Task<List<Categoria>> ObtenerCategorias();
        Task<ApiResponse<Categoria>> GuardarCategoria(Categoria categoria);
        Task ActualizarCategoria(Categoria categoria);
    }
}
