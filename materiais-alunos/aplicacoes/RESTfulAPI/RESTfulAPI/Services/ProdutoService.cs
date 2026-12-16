using RESTfulAPI.DTOs;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;
using RESTfulAPI.Repositories;

namespace RESTfulAPI.Services;

// As regras de negócio dos produtos: cumpre o IProdutoService.
// Precisa de três repositories: o dos produtos, e os das categorias e dos modos de entrega,
// para verificar que a categoria e o modo escolhidos existem.
public class ProdutoService(
    IProdutoRepository produtos,
    ICategoriaRepository categorias,
    IModoEntregaRepository modos,
    ILogger<ProdutoService> logger) : IProdutoService
{
    // A lista, com os filtros que vierem do URL, convertida em DTOs.
    public async Task<List<ProdutoDto>> GetAllAsync(int? categoriaId, bool? promocao, string? pesquisa)
    {
        var lista = await produtos.GetAllAsync(categoriaId, promocao, pesquisa);
        return lista.Select(p => p.ToDto()).ToList();
    }

    // Um produto, ou NaoEncontrado (404).
    public async Task<Resultado<ProdutoDto>> GetByIdAsync(int id)
    {
        var produto = await produtos.GetByIdAsync(id);
        if (produto is null)
            return Resultado<ProdutoDto>.NaoEncontrado(CodigosErro.ProdutoNaoEncontrado, $"O produto {id} não existe.");

        return Resultado<ProdutoDto>.Ok(produto.ToDto());
    }

    // Criar (POST). As validações dos campos já foram feitas pelo [ApiController] (no DTO);
    // aqui ficam as regras que precisam da base de dados.
    public async Task<Resultado<ProdutoDto>> CreateAsync(CriarProdutoDto dto)
    {
        // Regras que o DTO não consegue verificar sozinho: a imagem, se vier (PNG, JPEG, GIF
        // ou WebP, até 2 MB), e, na base de dados, se a categoria e o modo de entrega existem.
        // "??": se a imagem não tiver erro (null), passa a verificar as referências.
        // O "!" diz ao compilador que Codigo e Mensagem não são null (num erro, nunca são).
        var erro = Imagens.Validar(dto.Imagem)
            ?? await VerificarReferenciasAsync(dto.CategoriaId, dto.ModoEntregaId);
        if (erro is not null)
            return Resultado<ProdutoDto>.Invalido(erro.Codigo!, erro.Mensagem!);

        // Regra: nomes únicos (409).
        if (await produtos.NomeExisteAsync(dto.Nome))
            return Resultado<ProdutoDto>.Conflito(CodigosErro.ProdutoNomeRepetido, $"Já existe um produto \"{dto.Nome.Trim()}\".");

        var produto = dto.ToEntity();                 // Mapper: DTO → entidade (Id = 0)
        produto.UrlImagem = Imagens.NomeFicheiro("produto", produto.Imagem);  // "produto.png", ou null
        if (!await produtos.AddAsync(produto))        // INSERT; o EF preenche produto.Id
            return Resultado<ProdutoDto>.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou o produto.");

        // Registo no log: {Id} e {Nome} ficam como campos, e não só como texto.
        logger.LogInformation("Produto {Id} criado: {Nome}", produto.Id, produto.Nome);

        // Ler outra vez, com a categoria e o modo (o Include), para o DTO os ter com o nome.
        var criado = await produtos.GetByIdAsync(produto.Id);
        return Resultado<ProdutoDto>.Ok(criado!.ToDto());
    }

    // Alterar (PUT): procurar, verificar, converter, gravar.
    public async Task<Resultado> UpdateAsync(int id, AtualizarProdutoDto dto)
    {
        var produto = await produtos.GetByIdAsync(id);
        if (produto is null)
            return Resultado.NaoEncontrado(CodigosErro.ProdutoNaoEncontrado, $"O produto {id} não existe.");

        // A imagem (se vier) tem de servir; a nova categoria (e o modo, se vier) têm de existir.
        // "??": se a imagem não tiver erro (null), verifica as referências.
        var erro = Imagens.Validar(dto.Imagem)
            ?? await VerificarReferenciasAsync(dto.CategoriaId, dto.ModoEntregaId);
        if (erro is not null)
            return erro;

        // O novo nome não pode ser o de outro produto.
        if (await produtos.NomeExisteAsync(dto.Nome, excetoId: id))
            return Resultado.Conflito(CodigosErro.ProdutoNomeRepetido, $"Já existe outro produto \"{dto.Nome.Trim()}\".");

        dto.AplicarEm(produto);                       // Mapper: copia os campos para a entidade
        produto.UrlImagem = Imagens.NomeFicheiro("produto", produto.Imagem);
        if (!await produtos.UpdateAsync(produto))     // UPDATE, só das colunas que mudaram
            return Resultado.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou a alteração.");

        logger.LogInformation("Produto {Id} alterado", id);
        return Resultado.Ok();
    }

    // Apagar (DELETE). Um produto não tem dependentes: se existir, apaga-se.
    public async Task<Resultado> DeleteAsync(int id)
    {
        var produto = await produtos.GetByIdAsync(id);
        if (produto is null)
            return Resultado.NaoEncontrado(CodigosErro.ProdutoNaoEncontrado, $"O produto {id} não existe.");

        if (!await produtos.DeleteAsync(produto))
            return Resultado.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou apagar o produto.");

        logger.LogInformation("Produto {Id} apagado", id);
        return Resultado.Ok();
    }

    // A categoria tem de existir; o modo de entrega, se vier, também.
    // Devolve o erro (um Resultado Invalido), ou null se estiver tudo bem.
    // É private: só este service a usa, no POST e no PUT.
    // Task<Resultado?>: o "?" deixa devolver null (sem erro).
    private async Task<Resultado?> VerificarReferenciasAsync(int categoriaId, int? modoEntregaId)
    {
        if (!await categorias.ExisteAsync(categoriaId))
            return Resultado.Invalido(CodigosErro.CategoriaInexistente, $"A categoria {categoriaId} não existe.");

        // .Value: o número dentro do int? (aqui já se sabe que não é null).
        if (modoEntregaId is not null && !await modos.ExisteAsync(modoEntregaId.Value))
            return Resultado.Invalido(CodigosErro.ModoEntregaInexistente, $"O modo de entrega {modoEntregaId} não existe.");

        return null;
    }
}
