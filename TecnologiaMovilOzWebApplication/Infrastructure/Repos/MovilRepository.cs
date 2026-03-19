using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using TecnologiaMovilOzWebApplication.Infrastructure.Database;
using TecnologiaMovilOzWebApplication.Infrastructure.Interface;
using TecnologiaMovilOzWebApplication.Entidades;
namespace TecnologiaMovilOzWebApplication.Infrastructure.Repos
{
    public class MovilRepository : IMovilRepository
    {
        private readonly MovilesDbContext movil_context;
        public MovilRepository(MovilesDbContext context)
        {
            movil_context = context;
        }
        public async Task ActualizarMovil(Movil movil)
        {
            
            Movil movilExistente =
                movil_context.Moviles
                .FirstOrDefault(x => x.Id == movil.Id)!;

            
            movilExistente.Modelo = movil.Modelo;
            movilExistente.Descripcion = movil.Descripcion;
            movilExistente.Precio = movil.Precio;
            movilExistente.Activo = movil.Activo;

            await movil_context.SaveChangesAsync();
        }

        public async Task EliminarMovil(int id)
        {
            
            Movil movilExistente =
                movil_context.Moviles
                .FirstOrDefault(x => x.Id == id)!;

            movilExistente.Activo = false;

            await movil_context.SaveChangesAsync();
        }

        public async Task GuardarMovil(Movil movil)
        {
            movil_context.Moviles.Add(movil);
            await movil_context.SaveChangesAsync();
        }

        public async Task<Movil> ObtenerMovilPorId(int id)
        {

            Movil? movil =
                await movil_context.Moviles.FirstOrDefaultAsync(x => x.Id == id);

            return movil ?? new Movil();
        }

        public async Task<List<Movil>> ObtenerMoviles()
        {
            return await movil_context.Moviles.ToListAsync();
        }
    }
}
