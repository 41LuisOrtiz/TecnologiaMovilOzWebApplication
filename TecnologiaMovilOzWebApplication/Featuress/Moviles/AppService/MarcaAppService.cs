using Microsoft.EntityFrameworkCore;
using TecnologiaMovilOzWebApplication.Commons.Models;
using TecnologiaMovilOzWebApplication.Entidades;
using TecnologiaMovilOzWebApplication.Featuress.Moviles.DomainService;
using TecnologiaMovilOzWebApplication.Featuress.Moviles.Interfases;
using TecnologiaMovilOzWebApplication.Infrastructure.Database;
using TecnologiaMovilOzWebApplication.Infrastructure.Interface;
using TecnologiaMovilOzWebApplication.Infrastructure.Repos;
namespace TecnologiaMovilOzWebApplication.Featuress.Moviles.AppService
{
    public class MarcaAppService : MarcaAppServiceInterface
    {
        private readonly IMarcasRepository marcaRepository;
        private readonly MarcaDomainService marcaDomainService;

        public MarcaAppService(IMarcasRepository marcaRepository, MarcaDomainService marcaDomainService)
        {
            this.marcaRepository = marcaRepository;
            this.marcaDomainService = marcaDomainService;
        }

        public  async  Task ActualizarMarca(Marca Marca)
        {
            await marcaRepository.ActualizarMarcaAsync(Marca);
        }

        public async Task<ApiResponse<Marca>> GuardarMarca(Marca Marca)
        {
            ApiResponse<Marca> apiResponse = marcaDomainService.GuardarMarca(Marca);
            try
            {
                if (apiResponse.Success)
                {
                   await  marcaRepository.GuardarMarca(Marca);
                }
                return apiResponse;
            }
            catch (Exception ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = $"Error al guardar la marca: {ex.Message}";
                return apiResponse;
            }
            
        }
        public async Task<List<Marca>> ObtenerMarcas()
        {
            return  await marcaRepository.GetMarcasAsync();
        }
    }
}
