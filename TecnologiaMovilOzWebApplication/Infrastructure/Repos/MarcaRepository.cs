using Microsoft.EntityFrameworkCore;
using TecnologiaMovilOzWebApplication.Infrastructure.Database;
using TecnologiaMovilOzWebApplication.Infrastructure.Interface;
using TecnologiaMovilOzWebApplication.Entidades;
namespace TecnologiaMovilOzWebApplication.Infrastructure.Repos
{
    public class MarcaRepository : IMarcasRepository

    {
        private readonly MovilesDbContext _context;
        public MarcaRepository(MovilesDbContext context)
        {
            _context = context;
        }

        public async Task ActualizarMarcaAsync(Marca marca)
        {
            Marca marcaExistente =  _context.Marcas.FirstOrDefault(y => y.IdMarca == marca.IdMarca)!;
            marcaExistente.NombreMarca = marca.NombreMarca;
            marcaExistente.Activo = marca.Activo;
            await _context.SaveChangesAsync();
        }

        public async Task<List<Marca>> GetMarcasAsync()
        {
            return await _context.Marcas.ToListAsync();
        }

        public async Task GuardarMarca(Marca marca)
        {
            _context.Marcas.Add(marca);
            await _context.SaveChangesAsync();
        }
    }
}
