using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using TecnologiaMovilOzWebApplication.Featuress.Moviles.Interfases;
using TecnologiaMovilOzWebApplication.Entidades;
using TecnologiaMovilOzWebApplication.Featuress.Moviles.Datos;

namespace TecnologiaMovilOzWebApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovilesController : ControllerBase
    {
        private readonly MovilAppServiceInterface movilAppService;
        public MovilesController(MovilAppServiceInterface movilAppService)
        {
            this.movilAppService = movilAppService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerMoviles()
        {
            List<Movil> moviles =
                await movilAppService.ObtenerMoviles();

            return Ok(moviles);
        }

        [HttpGet]
        [Route("ObtenerMovilesParaUsuario")]
        public async Task<IActionResult> ObtenerMovilesParaUsuario()
        {
            List<MovilDatos> movilDatos =
                await movilAppService.ObtenerMovilesParaUsuario();
            return Ok(movilDatos);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> ObtenerMovilPorId([FromRoute] int id)
        {
            Movil movil =
                await movilAppService.ObtenerMovilPorId(id);

            return Ok(movil);
        }

        [HttpPost]
        public async Task<IActionResult> GuardarMovil(
            [FromBody] Movil movil)
        {
            var respuesta = await movilAppService.GuardarMovil(movil);
            return Ok(respuesta);
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarMovil(
            [FromBody] Movil movil)
        {
            await movilAppService.ActualizarMovil(movil);
            return Ok("Movil Actualizado");
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> InactivarMovil([FromRoute] int id)
        {
            await movilAppService.InactivarMovil(id);

            return Ok("Registro Inactivado");
        }
}

}
