using RESTfulAPI.DTOs;

namespace RESTfulAPI.Services;

// O que os controllers podem pedir sobre modos de entrega. Recebe e devolve DTOs.
// O mesmo desenho do ICategoriaService.
public interface IModoEntregaService
{
    // GET /api/modos-entrega: a lista.
    Task<List<ModoEntregaDto>> GetAllAsync();

    // GET /api/modos-entrega/{id}: o modo, ou NaoEncontrado.
    Task<Resultado<ModoEntregaDto>> GetByIdAsync(int id);

    // POST /api/modos-entrega: o modo criado, ou Conflito (nome repetido).
    Task<Resultado<ModoEntregaDto>> CreateAsync(CriarModoEntregaDto dto);

    // PUT /api/modos-entrega/{id}: NaoEncontrado ou Conflito se falhar.
    Task<Resultado> UpdateAsync(int id, AtualizarModoEntregaDto dto);

    // DELETE /api/modos-entrega/{id}: NaoEncontrado ou Conflito (em uso) se falhar.
    Task<Resultado> DeleteAsync(int id);
}
