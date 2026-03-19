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
    public class MarcasController : ControllerBase
    {
        private readonly MarcaAppServiceInterface marcaAppService;

        public MarcasController(MarcaAppServiceInterface marcaAppService)
        {
            this.marcaAppService = marcaAppService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerMarcas()
        {
            List<Marca> marcas = await marcaAppService.ObtenerMarcas();
            return Ok(marcas);
        }

        [HttpPost]
        public async Task<IActionResult> GuardarMarca([FromBody] Marca marca)
        {
            var respuesta = await marcaAppService.GuardarMarca(marca);
            return Ok(respuesta);
        }
    }
}
