using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.Data;
using RESTfulAPI.DTOs;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;

namespace RESTfulAPI.Services;

// As regras das contas e das sessões. O UserManager (do Identity) faz o trabalho pesado:
// procurar utilizadores, verificar palavras-passe (contra o hash), gravar.
// Os refresh tokens ficam na tabela AspNetUserTokens, que o Identity já tem (não há migration).
// Por utilizador e por aplicação há duas linhas:
//   UserId | LoginProvider | Name                   | Value
//   a1b2…  | RESTfulAPI    | RefreshToken:Web       | 9F2C…E1   ← o RESUMO do refresh token, nunca o token
//   a1b2…  | RESTfulAPI    | RefreshTokenExpira:Web | 2026-12-15T18:00:00.0000000Z
public class AuthService(
    UserManager<ApplicationUser> userManager,
    AppDbContext db,
    ITokenService tokens,
    IOptions<OpcoesJwt> opcoes,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly OpcoesJwt jwt = opcoes.Value;

    // A coluna LoginProvider: quem escreveu a linha (o Identity também a usa para logins externos).
    private const string Fornecedor = "RESTfulAPI";
    private const string PrefixoRefresh = "RefreshToken:";
    private static string NomeRefresh(string aplicacao) => PrefixoRefresh + aplicacao;
    private static string NomeExpira(string aplicacao) => "RefreshTokenExpira:" + aplicacao;

    // ---------- Registar ----------
    public async Task<Resultado<ContaDto>> RegistarAsync(RegistarDto dto)
    {
        if (await userManager.FindByEmailAsync(dto.Email) is not null)
            return Resultado<ContaDto>.Conflito(CodigosErro.EmailRepetido, $"Já existe uma conta com o email {dto.Email}.");

        // O role e o estado decide-os a API, não o cliente: um cliente novo é Cliente e fica logo Activo
        // (os funcionários, que se registam na Gestão de Loja, é que ficam Pendentes).
        var utilizador = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            Nome = dto.Nome.Trim(),
            Apelido = dto.Apelido.Trim(),
            Telemovel = dto.Telemovel,
            NIF = dto.NIF,
            morada = dto.Morada!.ToEntity(),
            Estado = EstadoUtilizador.Activo,
            EmailConfirmed = true
        };

        // CreateAsync verifica as regras da palavra-passe, guarda o HASH dela (nunca a palavra-passe)
        // e grava o utilizador, com a morada, numa só vez.
        var criado = await userManager.CreateAsync(utilizador, dto.Password);
        if (!criado.Succeeded)
            return Resultado<ContaDto>.Invalido(CodigosErro.PasswordFraca,
                string.Join(" ", criado.Errors.Select(e => e.Description)));

        await userManager.AddToRoleAsync(utilizador, Perfis.Cliente);
        logger.LogInformation("Cliente registado: {Email}", utilizador.Email);

        return Resultado<ContaDto>.Ok(utilizador.ToDto([Perfis.Cliente]));
    }

    // ---------- Entrar ----------
    public async Task<Resultado<SessaoDto>> EntrarAsync(EntrarDto dto)
    {
        // CheckPasswordAsync calcula o hash da palavra-passe recebida e compara-o com o guardado.
        // Email que não existe e palavra-passe errada dão a MESMA resposta: assim, quem tenta
        // adivinhar não fica a saber que emails têm conta na loja.
        var utilizador = await userManager.FindByEmailAsync(dto.Email);
        if (utilizador is null || !await userManager.CheckPasswordAsync(utilizador, dto.Password))
            return Resultado<SessaoDto>.NaoAutenticado(CodigosErro.CredenciaisInvalidas, "O email ou a palavra-passe não estão certos.");

        // A palavra-passe está certa, mas a conta ainda não foi aprovada (funcionários, aula A).
        if (utilizador.Estado != EstadoUtilizador.Activo)
            return Resultado<SessaoDto>.Proibido(CodigosErro.ContaPendente, "A sua conta ainda não foi aprovada.");

        logger.LogInformation("Sessão iniciada: {Email} ({Aplicacao})", utilizador.Email, dto.Aplicacao);
        return Resultado<SessaoDto>.Ok(await EmitirAsync(utilizador, dto.Aplicacao));
    }

    // ---------- Renovar ----------
    // O token de acesso expirou: a app manda o refresh token e recebe um par NOVO.
    // É o único momento em que a API volta a olhar para a base de dados: se o Admin suspendeu
    // a conta, ou lhe mudou os roles, o token novo já sai diferente (ou não sai).
    public async Task<Resultado<SessaoDto>> RenovarAsync(string refreshToken)
    {
        var encontrado = await ProcurarAsync(refreshToken);
        if (encontrado is null)
        {
            // Não existe: inventado, já usado (cada um só serve uma vez), ou a sessão já terminou.
            logger.LogInformation("Renovação recusada: refresh token desconhecido.");
            return SessaoExpirada();
        }

        var (utilizador, aplicacao) = encontrado.Value;

        // Ainda está dentro da validade (DiasRefresh)?
        var expiraTexto = await userManager.GetAuthenticationTokenAsync(utilizador, Fornecedor, NomeExpira(aplicacao));
        var dentroDaValidade = DateTime.TryParse(expiraTexto, CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind, out var expiraEm) && expiraEm > DateTime.UtcNow;
        if (!dentroDaValidade)
        {
            await ApagarAsync(utilizador, aplicacao);
            return SessaoExpirada();
        }

        // A conta continua activa?
        if (utilizador.Estado != EstadoUtilizador.Activo)
        {
            await ApagarAsync(utilizador, aplicacao);
            return Resultado<SessaoDto>.Proibido(CodigosErro.ContaPendente, "A sua conta foi suspensa.");
        }

        // Um par novo. O EmitirAsync escreve por cima do refresh token antigo:
        // o que veio neste pedido já não volta a servir (rotação).
        logger.LogInformation("Tokens renovados: {Email} ({Aplicacao})", utilizador.Email, aplicacao);
        return Resultado<SessaoDto>.Ok(await EmitirAsync(utilizador, aplicacao));
    }

    // ---------- Sair ----------
    // Apaga o refresh token: a app deixa de conseguir renovar. O token de acesso que a app tinha
    // continua válido até expirar (um JWT não se "desliga"), mas a app também o apaga.
    public async Task SairAsync(string refreshToken)
    {
        var encontrado = await ProcurarAsync(refreshToken);
        if (encontrado is not null)
        {
            var (utilizador, aplicacao) = encontrado.Value;
            await ApagarAsync(utilizador, aplicacao);
            logger.LogInformation("Sessão terminada: {Email} ({Aplicacao})", utilizador.Email, aplicacao);
        }
    }

    // ---------- A minha conta ----------
    public async Task<Resultado<ContaDto>> ObterContaAsync(string utilizadorId)
    {
        // userManager.Users: a tabela AspNetUsers, para fazer consultas (aqui, com a morada).
        var utilizador = await userManager.Users.Include(u => u.morada).FirstOrDefaultAsync(u => u.Id == utilizadorId);
        if (utilizador is null)
            return Resultado<ContaDto>.NaoEncontrado(CodigosErro.ContaNaoEncontrada, "A conta já não existe.");

        return Resultado<ContaDto>.Ok(utilizador.ToDto(await userManager.GetRolesAsync(utilizador)));
    }

    public async Task<Resultado> AtualizarContaAsync(string utilizadorId, AtualizarContaDto dto)
    {
        var utilizador = await userManager.Users.Include(u => u.morada).FirstOrDefaultAsync(u => u.Id == utilizadorId);
        if (utilizador is null)
            return Resultado.NaoEncontrado(CodigosErro.ContaNaoEncontrada, "A conta já não existe.");

        utilizador.Nome = dto.Nome.Trim();
        utilizador.Apelido = dto.Apelido.Trim();
        utilizador.Telemovel = dto.Telemovel;
        utilizador.NIF = dto.NIF;
        // Sem morada: cria-se uma; com morada: altera-se a que existe.
        utilizador.morada = utilizador.morada is null ? dto.Morada!.ToEntity() : dto.Morada!.AplicarEm(utilizador.morada);

        var gravado = await userManager.UpdateAsync(utilizador);
        if (!gravado.Succeeded)
            return Resultado.Conflito(CodigosErro.GravacaoRecusada, string.Join(" ", gravado.Errors.Select(e => e.Description)));

        return Resultado.Ok();
    }

    // ---------- Ajudantes ----------

    // Os dois tokens, e o refresh token guardado (o resumo e a validade) para esta aplicação.
    // SetAuthenticationTokenAsync escreve por cima se já houver uma linha com o mesmo nome.
    private async Task<SessaoDto> EmitirAsync(ApplicationUser utilizador, string aplicacao)
    {
        // Os roles leem-se agora, da base de dados: vão para dentro do token.
        var roles = await userManager.GetRolesAsync(utilizador);
        var (tokenAcesso, expiraEm) = tokens.CriarTokenAcesso(utilizador, roles);

        var refreshToken = tokens.CriarRefreshToken();
        await userManager.SetAuthenticationTokenAsync(utilizador, Fornecedor, NomeRefresh(aplicacao), tokens.Resumo(refreshToken));
        // "O": o formato ISO 8601 (2026-12-15T18:00:00.0000000Z), que se lê de volta sem ambiguidades.
        await userManager.SetAuthenticationTokenAsync(utilizador, Fornecedor, NomeExpira(aplicacao),
            DateTime.UtcNow.AddDays(jwt.DiasRefresh).ToString("O", CultureInfo.InvariantCulture));

        // O refresh token sai daqui uma única vez: na base de dados só fica o resumo.
        var quem = new UtilizadorDto(utilizador.Id, utilizador.NomeParaMostrar(), utilizador.Email ?? "", roles);
        return new SessaoDto(tokenAcesso, expiraEm, refreshToken, quem);
    }

    // De quem é este refresh token, e de que aplicação? Procura-se pelo RESUMO.
    // "?": devolve null se não encontrar.
    private async Task<(ApplicationUser Utilizador, string Aplicacao)?> ProcurarAsync(string refreshToken)
    {
        var resumo = tokens.Resumo(refreshToken);

        // db.UserTokens: a tabela AspNetUserTokens (o AppDbContext herda-a do IdentityDbContext).
        var linha = await db.UserTokens.AsNoTracking().FirstOrDefaultAsync(t =>
            t.LoginProvider == Fornecedor && t.Name.StartsWith(PrefixoRefresh) && t.Value == resumo);
        if (linha is null)
            return null;

        var utilizador = await userManager.FindByIdAsync(linha.UserId);
        if (utilizador is null)
            return null;

        // "RefreshToken:Web" → "Web"
        return (utilizador, linha.Name[PrefixoRefresh.Length..]);
    }

    private async Task ApagarAsync(ApplicationUser utilizador, string aplicacao)
    {
        await userManager.RemoveAuthenticationTokenAsync(utilizador, Fornecedor, NomeRefresh(aplicacao));
        await userManager.RemoveAuthenticationTokenAsync(utilizador, Fornecedor, NomeExpira(aplicacao));
    }

    private static Resultado<SessaoDto> SessaoExpirada() =>
        Resultado<SessaoDto>.NaoAutenticado(CodigosErro.SessaoExpirada, "A sessão terminou. É preciso entrar outra vez.");
}
