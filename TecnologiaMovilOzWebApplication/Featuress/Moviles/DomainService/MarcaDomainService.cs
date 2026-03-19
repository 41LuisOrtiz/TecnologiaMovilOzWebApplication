using TecnologiaMovilOzWebApplication.Commons.Models;
using TecnologiaMovilOzWebApplication.Entidades;

namespace TecnologiaMovilOzWebApplication.Featuress.Moviles.DomainService
{
    public class MarcaDomainService
    {
        public MarcaDomainService(){}
        public ApiResponse<Marca> GuardarMarca(Marca marca)
        {
            ApiResponse<Marca> apiResponse = new ApiResponse<Marca>();
            apiResponse.Success = true;

            if (string.IsNullOrEmpty(marca.NombreMarca)){
                apiResponse.Success = false;
                apiResponse.Message = "El nombre de la marca no puede estar vacío.";
            }
            return apiResponse;
        }
    }
}
