using TecnologiaMovilOzWebApplication.Entidades;
using TecnologiaMovilOzWebApplication.Commons.Models;
namespace TecnologiaMovilOzWebApplication.Featuress.Moviles.DomainService
{
    public class MovilDomainService
    {
        public MovilDomainService() { }
        public ApiResponse<Movil> GuardarMovil(Movil movil)
        {
            
            if (movil.IdMarca.Equals(null) || string.IsNullOrEmpty(movil.Modelo))
            {
                return new ApiResponse<Movil>
                {
                    Success = false,
                    Message = "La marca y el modelo son obligatorios",
                    Data = null
                };
            }
            if (movil.Precio <= 0)
            {
                return new ApiResponse<Movil>
                {
                    Success = false,
                    Message = "Agrege un precio",
                    Data = null
                };
            }
            return new ApiResponse<Movil>
            {
                Success = true,
                Message = "Móvil guardado exitosamente",
                Data = movil
            };
        }
    }
}
