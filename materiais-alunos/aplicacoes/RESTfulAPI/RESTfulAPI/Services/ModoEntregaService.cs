using RESTfulAPI.DTOs;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;
using RESTfulAPI.Repositories;

namespace RESTfulAPI.Services;

// As regras de negócio dos modos de entrega: cumpre o IModoEntregaService.
// O mesmo desenho do CategoriaService. Só precisa do repository dos modos.
public class ModoEntregaService(IModoEntregaRepository modos) : IModoEntregaService
{
    // A lista, convertida em DTOs.
    public async Task<List<ModoEntregaDto>> GetAllAsync()
    {
        var lista = await modos.GetAllAsync();
        return lista.Select(m => m.ToDto()).ToList();
    }

    // Um modo de entrega, ou o erro NaoEncontrado (o controller responde 404).
    public async Task<Resultado<ModoEntregaDto>> GetByIdAsync(int id)
    {
        var modo = await modos.GetByIdAsync(id);
        if (modo is null)
            return Resultado<ModoEntregaDto>.NaoEncontrado(CodigosErro.ModoEntregaNaoEncontrado, $"O modo de entrega {id} não existe.");

        return Resultado<ModoEntregaDto>.Ok(modo.ToDto());
    }

    // Criar (POST): nome único, converter, gravar.
    public async Task<Resultado<ModoEntregaDto>> CreateAsync(CriarModoEntregaDto dto)
    {
        // Regra: nomes únicos (409 se já existir).
        if (await modos.NomeExisteAsync(dto.Nome))
            return Resultado<ModoEntregaDto>.Conflito(CodigosErro.ModoEntregaNomeRepetido, $"Já existe um modo de entrega \"{dto.Nome.Trim()}\".");

        var modo = dto.ToEntity();
        if (!await modos.AddAsync(modo))
            return Resultado<ModoEntregaDto>.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou o modo de entrega.");

        return Resultado<ModoEntregaDto>.Ok(modo.ToDto());
    }

    // Alterar (PUT): procurar, nome único (sem contar o próprio), converter, gravar.
    public async Task<Resultado> UpdateAsync(int id, AtualizarModoEntregaDto dto)
    {
        var modo = await modos.GetByIdAsync(id);
        if (modo is null)
            return Resultado.NaoEncontrado(CodigosErro.ModoEntregaNaoEncontrado, $"O modo de entrega {id} não existe.");

        if (await modos.NomeExisteAsync(dto.Nome, excetoId: id))
            return Resultado.Conflito(CodigosErro.ModoEntregaNomeRepetido, $"Já existe outro modo de entrega \"{dto.Nome.Trim()}\".");

        dto.AplicarEm(modo);
        if (!await modos.UpdateAsync(modo))
            return Resultado.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou a alteração.");

        return Resultado.Ok();
    }

    // Apagar (DELETE): procurar, verificar que não está em uso, apagar.
    public async Task<Resultado> DeleteAsync(int id)
    {
        var modo = await modos.GetByIdAsync(id);
        if (modo is null)
            return Resultado.NaoEncontrado(CodigosErro.ModoEntregaNaoEncontrado, $"O modo de entrega {id} não existe.");

        // Regra: um modo em uso não se apaga (os produtos ficariam a apontar para nada).
        if (await modos.TemProdutosAsync(id))
            return Resultado.Conflito(CodigosErro.ModoEntregaEmUso, "O modo de entrega está a ser usado por produtos.");

        if (!await modos.DeleteAsync(modo))
            return Resultado.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou apagar o modo de entrega.");

        return Resultado.Ok();
    }
}
