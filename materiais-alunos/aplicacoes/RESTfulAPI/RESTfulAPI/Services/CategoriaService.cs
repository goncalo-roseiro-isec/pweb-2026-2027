using RESTfulAPI.DTOs;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;
using RESTfulAPI.Repositories;

namespace RESTfulAPI.Services;

// As regras de negócio das categorias. Fica entre o Controller (DTOs) e o Repository (entidades).
// Recebe pelo construtor as interfaces dos dois repositories de que precisa
// (o de produtos serve para listar os produtos de uma categoria).
// Cada método segue o mesmo desenho: procurar, verificar as regras, converter (Mapper), gravar, devolver.
public class CategoriaService(ICategoriaRepository categorias, IProdutoRepository produtos) : ICategoriaService
{
    // A lista: pedir as entidades ao Repository e converter cada uma em DTO.
    public async Task<List<CategoriaDto>> GetAllAsync()
    {
        var lista = await categorias.GetAllAsync();
        // Select aplica o ToDto a cada categoria; ToList junta tudo numa lista.
        return lista.Select(c => c.ToDto()).ToList();
    }

    // Uma categoria. Se não existir, devolve o erro (não lança exceção).
    public async Task<Resultado<CategoriaDto>> GetByIdAsync(int id)
    {
        var categoria = await categorias.GetByIdAsync(id);
        if (categoria is null)
            return Resultado<CategoriaDto>.NaoEncontrado(CodigosErro.CategoriaNaoEncontrada, $"A categoria {id} não existe.");

        return Resultado<CategoriaDto>.Ok(categoria.ToDto());
    }

    // GET /api/categorias/{id}/produtos: 404 se a categoria não existir;
    // se existir e não tiver produtos, uma lista vazia (não é erro).
    public async Task<Resultado<List<ProdutoDto>>> GetProdutosAsync(int id)
    {
        if (!await categorias.ExisteAsync(id))
            return Resultado<List<ProdutoDto>>.NaoEncontrado(CodigosErro.CategoriaNaoEncontrada, $"A categoria {id} não existe.");

        // Reaproveita a listagem de produtos, com o filtro da categoria.
        var lista = await produtos.GetAllAsync(categoriaId: id, promocao: null, pesquisa: null);
        return Resultado<List<ProdutoDto>>.Ok(lista.Select(p => p.ToDto()).ToList());
    }

    // Criar (POST).
    public async Task<Resultado<CategoriaDto>> CreateAsync(CriarCategoriaDto dto)
    {
        // Regra: a imagem, se vier, tem de ser PNG, JPEG, GIF ou WebP, até 2 MB (400).
        // O "!" diz ao compilador que Codigo e Mensagem não são null (num erro, nunca são).
        var erroImagem = Imagens.Validar(dto.Imagem);
        if (erroImagem is not null)
            return Resultado<CategoriaDto>.Invalido(erroImagem.Codigo!, erroImagem.Mensagem!);

        // Regra: nomes únicos. A base de dados também o garante (índice único),
        // mas assim a mensagem é clara e não se chega a tentar o INSERT.
        if (await categorias.NomeExisteAsync(dto.Nome))
            return Resultado<CategoriaDto>.Conflito(CodigosErro.CategoriaNomeRepetido, $"Já existe uma categoria \"{dto.Nome.Trim()}\".");

        // Mapper: DTO → entidade nova; Repository: INSERT. Depois disto, categoria.Id tem o id novo.
        var categoria = dto.ToEntity();
        // O nome do ficheiro, para a coluna UrlImagem: "categoria.png", ou null se não houver imagem.
        categoria.UrlImagem = Imagens.NomeFicheiro("categoria", categoria.Imagem);
        if (!await categorias.AddAsync(categoria))
            return Resultado<CategoriaDto>.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou a categoria.");

        // Devolve o DTO da categoria criada: o controller põe-no no body do 201.
        return Resultado<CategoriaDto>.Ok(categoria.ToDto());
    }

    // Alterar (PUT).
    public async Task<Resultado> UpdateAsync(int id, AtualizarCategoriaDto dto)
    {
        // 1. Procurar: tem de existir.
        var categoria = await categorias.GetByIdAsync(id);
        if (categoria is null)
            return Resultado.NaoEncontrado(CodigosErro.CategoriaNaoEncontrada, $"A categoria {id} não existe.");

        // 2. Regras: a imagem (se vier) tem de servir, e o novo nome não pode ser o de outra categoria.
        var erroImagem = Imagens.Validar(dto.Imagem);
        if (erroImagem is not null)
            return erroImagem;

        if (await categorias.NomeExisteAsync(dto.Nome, excetoId: id))
            return Resultado.Conflito(CodigosErro.CategoriaNomeRepetido, $"Já existe outra categoria \"{dto.Nome.Trim()}\".");

        // 3. Converter e gravar: o Mapper copia os campos, o Repository faz o UPDATE.
        dto.AplicarEm(categoria);
        categoria.UrlImagem = Imagens.NomeFicheiro("categoria", categoria.Imagem);
        if (!await categorias.UpdateAsync(categoria))
            return Resultado.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou a alteração.");

        return Resultado.Ok();
    }

    // Apagar (DELETE).
    public async Task<Resultado> DeleteAsync(int id)
    {
        var categoria = await categorias.GetByIdAsync(id);
        if (categoria is null)
            return Resultado.NaoEncontrado(CodigosErro.CategoriaNaoEncontrada, $"A categoria {id} não existe.");

        // Regra: na base de dados, apagar uma categoria apaga os seus produtos (cascade).
        // A API não deixa: a app tem de mudar ou apagar os produtos primeiro.
        if (await categorias.TemProdutosAsync(id))
            return Resultado.Conflito(CodigosErro.CategoriaComProdutos, "A categoria tem produtos. Mude-os de categoria, ou apague-os, primeiro.");

        if (!await categorias.DeleteAsync(categoria))
            return Resultado.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou apagar a categoria.");

        return Resultado.Ok();
    }
}
