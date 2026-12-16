using System.Collections.Concurrent;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using RCLAPI.DTOs;
using RCLAPI.Servicos;

namespace ProdutosBlazor.Sessao;

// O "cofre" das sessões, na memória do SERVIDOR do frontend (o ProdutosBlazor).
// Cada cliente que entra fica com uma gaveta: o número da gaveta vai no cookie do browser;
// os tokens ficam aqui dentro. O browser nunca os recebe.
// Singleton (no Program.cs): um só cofre para o servidor inteiro (todos os clientes, todos os separadores).
// ConcurrentDictionary: um dicionário que aguenta vários pedidos a mexer-lhe ao mesmo tempo.
// Limitação, de propósito para a aula: é memória. Reiniciar o ProdutosBlazor esvazia o cofre e toda
// a gente tem de entrar outra vez. Em produção ficava numa cache partilhada (Redis) ou na base de dados,
// para sobreviver a reinícios e para servir vários servidores.
public class ArmazemSessoes
{
    private readonly ConcurrentDictionary<string, SessaoGuardada> sessoes = new();

    // Guarda os tokens numa gaveta nova e devolve o número dela:
    // 32 bytes aleatórios, impossível de adivinhar.
    public string Criar(SessaoDto tokens)
    {
        var numero = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        sessoes[numero] = new SessaoGuardada(tokens);
        return numero;
    }

    public SessaoGuardada? Obter(string numero) =>
        sessoes.TryGetValue(numero, out var sessao) ? sessao : null;

    public SessaoGuardada? Remover(string numero) =>
        sessoes.TryRemove(numero, out var sessao) ? sessao : null;

    // Corre em cada pedido HTTP que traz o cookie (ligado no Program.cs, OnValidatePrincipal).
    // O cookie pode ser válido (bem cifrado, dentro do prazo) e a gaveta já não existir:
    // o ProdutosBlazor reiniciou, ou a renovação foi recusada. Nesse caso, o cookie não serve:
    // rejeita-se e apaga-se, e o cliente passa a visitante.
    public static async Task ValidarCookieAsync(CookieValidatePrincipalContext contexto)
    {
        var numero = contexto.Principal?.FindFirst(Identidade.ClaimSessao)?.Value;
        var armazem = contexto.HttpContext.RequestServices.GetRequiredService<ArmazemSessoes>();

        if (numero is null || armazem.Obter(numero) is null)
        {
            contexto.RejectPrincipal();
            await contexto.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
