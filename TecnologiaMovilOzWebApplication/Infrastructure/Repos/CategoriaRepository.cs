using Microsoft.EntityFrameworkCore;
using TecnologiaMovilOzWebApplication.Infrastructure.Database;
using TecnologiaMovilOzWebApplication.Infrastructure.Interface;
using TecnologiaMovilOzWebApplication.Entidades;
namespace TecnologiaMovilOzWebApplication.Infrastructure.Repos
{
    public class CategoriaRepository : ICategoriasRepositorys
    {
        private readonly MovilesDbContext _DbContext;
        public CategoriaRepository(MovilesDbContext DbContext)
        {
            _DbContext = DbContext;
        }

        public async Task ActualizarCategoria(Categoria categoria)
        {
            Categoria categoriaExistente = _DbContext.Categorias.FirstOrDefault(c => c.Id == categoria.Id);
            categoriaExistente.Nombre = categoria.Nombre;
            categoriaExistente.Activo = categoria.Activo;
            await _DbContext.SaveChangesAsync();
        }

        public async Task GuardarCategoria(Categoria categoria)
        {
            _DbContext.Categorias.Add(categoria);
            await _DbContext.SaveChangesAsync();
        }

        public async Task<List<Categoria>> ObtenerCategorias()
        {
            return await _DbContext.Categorias.ToListAsync();
        }
    }
}
