using TecnologiaMovilOzWebApplication.Commons.Models;
using Microsoft.EntityFrameworkCore;
using TecnologiaMovilOzWebApplication.Entidades;
using TecnologiaMovilOzWebApplication.Featuress.Moviles.DomainService;
using TecnologiaMovilOzWebApplication.Featuress.Moviles.Interfases;
using TecnologiaMovilOzWebApplication.Infrastructure.Interface;
using TecnologiaMovilOzWebApplication.Infrastructure.Repos;
namespace TecnologiaMovilOzWebApplication.Featuress.Moviles.AppService
{
    public class CategoriaAppService : CategoriasAppServiceInterface
    {
        private readonly ICategoriasRepositorys categoriasRepository;
        public readonly CategoriaDomainService categoriaDomainService;
        public CategoriaAppService(ICategoriasRepositorys categoriasRepository, CategoriaDomainService categoriaDomainService)
        {
            this.categoriasRepository = categoriasRepository;
            this.categoriaDomainService = categoriaDomainService;
        }

        public async Task ActualizarCategoria(Categoria categoria)
        {
            await categoriasRepository.ActualizarCategoria(categoria);
        }

        public async Task<ApiResponse<Categoria>> GuardarCategoria(Categoria categoria)
        {
            ApiResponse<Categoria> apiResponseResult =
                categoriaDomainService.GuardarCategoria(categoria);
            try
            {
                if (apiResponseResult.Success)
                {
                    await categoriasRepository.GuardarCategoria(categoria);
                }

                return apiResponseResult;
            }
            catch (Exception ex)
            {
                apiResponseResult.Success = false;
                apiResponseResult.Message = ex.Message;
                return apiResponseResult;
            }
        }

        public Task<List<Categoria>> ObtenerCategorias()
        {
            return categoriasRepository.ObtenerCategorias();
        }
    }
}
