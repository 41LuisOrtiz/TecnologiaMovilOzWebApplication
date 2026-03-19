using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using TecnologiaMovilOzWebApplication.Featuress.Moviles.Interfases;
using TecnologiaMovilOzWebApplication.Entidades;

namespace TecnologiaMovilOzWebApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly CategoriasAppServiceInterface categoriasAppService;

        public CategoriasController(CategoriasAppServiceInterface categoriasAppService)
        {
            this.categoriasAppService = categoriasAppService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerCategorias()
        {
            List<Categoria> categorias = await categoriasAppService.ObtenerCategorias();
            return Ok(categorias);
        }

        [HttpPost]
        public async Task<IActionResult> GuardarCategoria([FromBody] Categoria categoria)
        {
            var respuesta = await categoriasAppService.GuardarCategoria(categoria);
            return Ok(respuesta);
        }
    }
}
