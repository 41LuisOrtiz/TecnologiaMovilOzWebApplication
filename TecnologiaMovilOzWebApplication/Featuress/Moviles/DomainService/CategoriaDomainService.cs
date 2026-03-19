using TecnologiaMovilOzWebApplication.Entidades;
using TecnologiaMovilOzWebApplication.Commons.Models;
namespace TecnologiaMovilOzWebApplication.Featuress.Moviles.DomainService
{
    public class CategoriaDomainService
    {
        public CategoriaDomainService() { }
        public ApiResponse<Categoria> GuardarCategoria(Categoria categoria)
        {
            if (string.IsNullOrEmpty(categoria.Nombre))
            {
                return new ApiResponse<Categoria>
                {
                    Success = false,
                    Message = "El nombre de la categoría es obligatorio",
                    Data = null
                };
            }
            return new ApiResponse<Categoria>
            {
                Success = true,
                Message = "Categoría guardada exitosamente",
                Data = categoria
            };
        }
    }
}
