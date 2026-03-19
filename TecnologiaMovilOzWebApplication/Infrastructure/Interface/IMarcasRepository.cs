using TecnologiaMovilOzWebApplication.Entidades;

namespace TecnologiaMovilOzWebApplication.Infrastructure.Interface
{
    public interface IMarcasRepository
    {
        Task<List<Marca>> GetMarcasAsync();
        Task GuardarMarca(Marca marca);
        Task ActualizarMarcaAsync(Marca marca);
    }
}
