using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using TecnologiaMovilOzWebApplication.Entidades;
using TecnologiaMovilOzWebApplication.Featuress.Moviles.Datos;
using TecnologiaMovilOzWebApplication.Featuress.Moviles.Interfases;
using TecnologiaMovilOzWebApplication.Featuress.Moviles.DomainService;

using TecnologiaMovilOzWebApplication.Infrastructure.Interface;
using TecnologiaMovilOzWebApplication.Commons.Models;

namespace TecnologiaMovilOzWebApplication.Featuress.Moviles.AppService
{
    public class MovilAppService : MovilAppServiceInterface
    {
        private readonly IMovilRepository movilRepository;
        private readonly ICategoriasRepositorys categoriasRepository;
        private readonly IMarcasRepository marcasRepository;
        private readonly MovilDomainService movilDomainService;

        public MovilAppService(IMovilRepository movilRepository, ICategoriasRepositorys categoriasRepository, IMarcasRepository marcasRepository, MovilDomainService movilDomainService)
        {
            this.movilRepository = movilRepository;
            this.categoriasRepository = categoriasRepository;
            this.marcasRepository = marcasRepository;
            this.movilDomainService = movilDomainService;
        }

        public async Task ActualizarMovil(Movil movil)
        {
            await movilRepository.ActualizarMovil(movil);
        }

        public async Task<ApiResponse<Movil>> GuardarMovil(Movil movil)
        {
            ApiResponse<Movil> apiResponseResult = movilDomainService.GuardarMovil(movil);
            try
            {
                if (apiResponseResult.Success)
                {
                    await movilRepository.GuardarMovil(movil);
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

        public async Task InactivarMovil(int id)
        {
            await movilRepository.EliminarMovil(id);
        }

        public Task<Movil> ObtenerMovilPorId(int id)
        {
            return movilRepository.ObtenerMovilPorId(id);
        }

        public Task<List<Movil>> ObtenerMoviles()
        {
            return movilRepository.ObtenerMoviles();
        }

        public async Task<List<MovilDatos>> ObtenerMovilesParaUsuario()
        {
            List<Categoria> categorias = await categoriasRepository.ObtenerCategorias();
            List<Movil> moviles = await movilRepository.ObtenerMoviles();

            var movilesConCategoria =
                (
                    from m in moviles
                    join c in categorias on m.IdCategoria equals c.Id
                    select new MovilDatos
                    {
                        Modelo = m.Modelo,
                        IdMarca = m.IdMarca,
                        Precio = m.Precio,
                    }
                ).ToList();

            return movilesConCategoria;

        }
    }
}
