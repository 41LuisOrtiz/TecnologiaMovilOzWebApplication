using TecnologiaMovilOzWebApplication.Entidades;

namespace TecnologiaMovilOzWebApplication.Infrastructure.Interface
{
    public interface ICategoriasRepositorys
    {
        Task<List<Categoria>> ObtenerCategorias();
        Task GuardarCategoria(Categoria categoria);
        Task ActualizarCategoria(Categoria categoria);
    }
}
