using GestaoLoja.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestaoLoja.Data;

// Cria os dados sem os quais a aplicação não se consegue usar:
// os três roles e um utilizador administrador.
// A classe é static: não guarda dados nem se criam objetos dela. Serve só para
// arrumar o método abaixo, que o Program.cs chama em cada arranque da aplicação.
public static class Inicializacao
{
    // Recebe os dois serviços do Identity que gerem utilizadores e roles.
    // Não os cria: é o Program.cs, que chama este método, que os entrega.
    // É async porque cada operação vai à base de dados; o await liberta a thread
    // enquanto se espera pela resposta.
    public static async Task CriaDadosIniciais(UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // Os roles por omissão: os três perfis de utilizador da aplicação.
        string[] roles = ["Admin", "Gestor", "Cliente"];

        foreach (var role in roles)
        {
            // Só cria o role se ainda não existir. Este método corre em todos
            // os arranques e não pode criar os mesmos dados duas vezes.
            if (!await roleManager.RoleExistsAsync(role))
            {
                IdentityRole roleRole = new IdentityRole(role);
                await roleManager.CreateAsync(roleRole);
            }
        }

        // O utilizador por omissão: o administrador.
        // Aqui é só um objeto em memória; ainda nada foi gravado.
        var defaultUser = new ApplicationUser
        {
            UserName = "admin@localhost.com",
            Email = "admin@localhost.com",
            Nome = "Administrador",
            Apelido = "Local",
            // Extra da ficha 5: a morada é um objeto Morada, gravado na tabela Moradas.
            // O EF Core grava primeiro a morada e põe o seu Id em MoradaId.
            morada = new Morada
            {
                Rua = "Rua Pedro Nunes",
                Localidade = "Quinta da Nora",
                Cidade = "Coimbra",
                CodigoPostal = "3030-199",
                Pais = "Portugal"
            },
            // Extra da ficha 5: o administrador já está aprovado. Sem esta linha ficava
            // com o valor por omissão, Pendente, como qualquer utilizador acabado de registar.
            Estado = EstadoUtilizador.Activo,
            // Conta já confirmada: o administrador entra logo, mesmo que o Program.cs
            // volte a exigir confirmação (RequireConfirmedAccount = true).
            EmailConfirmed = true,
            PhoneNumberConfirmed = true
        };
        // Confirma que nenhum utilizador já gravado tem o Id deste objeto novo.
        if (userManager.Users.All(u => u.Id != defaultUser.Id))
        {
            // Só cria o administrador se ainda não houver ninguém com este email.
            var user = await userManager.FindByEmailAsync(defaultUser.Email);
            if (user == null)
            {
                // Grava o utilizador. A palavra-passe não é guardada: guarda-se o seu hash.
                await userManager.CreateAsync(defaultUser, "Is3C..00");
                // Dá-lhe o role Admin: uma linha na tabela AspNetUserRoles.
                await userManager.AddToRoleAsync(defaultUser, "Admin");
            }
        }
    }

    // Povoamento da loja (extra da ficha 5): modos de entrega, categorias e produtos
    // de exemplo, para não se perder tempo a inseri-los à mão.
    // Só corre se ainda não houver categorias: nunca duplica dados.
    // As imagens são lidas da pasta wwwroot/img/seed (Ficha5_imagens_exemplo.zip).
    public static async Task CriaDadosExemplo(ApplicationDbContext context, string pastaImagens)
    {
        if (await context.Categorias.AnyAsync())
        {
            return;
        }

        // Lê uma imagem da pasta. Se o ficheiro não existir, o registo fica sem imagem.
        byte[]? Le(string ficheiro)
        {
            var caminho = Path.Combine(pastaImagens, ficheiro);
            return File.Exists(caminho) ? File.ReadAllBytes(caminho) : null;
        }

        // Modos de disponibilização.
        var kg = new ModoEntrega { Nome = "Kg", Detalhe = "Vendido ao quilo" };
        var lt = new ModoEntrega { Nome = "Lt", Detalhe = "Vendido ao litro" };
        var uni = new ModoEntrega { Nome = "Uni", Detalhe = "Vendido à unidade" };
        var pack6 = new ModoEntrega { Nome = "Pack 6", Detalhe = "Embalagem de 6 unidades" };
        context.ModosEntrega.AddRange(kg, lt, uni, pack6);

        // Categorias, com imagem.
        var fruta = new Categoria { Nome = "Fruta Fresca", Ordem = 1, UrlImagem = "fruta-fresca.png", Imagem = Le("fruta-fresca.png") };
        var secos = new Categoria { Nome = "Frutos Secos", Ordem = 2, UrlImagem = "frutos-secos.png", Imagem = Le("frutos-secos.png") };
        var legumes = new Categoria { Nome = "Legumes", Ordem = 3, UrlImagem = "legumes.png", Imagem = Le("legumes.png") };
        var sumos = new Categoria { Nome = "Sumos de Fruta", Ordem = 4, UrlImagem = "sumos-de-fruta.png", Imagem = Le("sumos-de-fruta.png") };
        context.Categorias.AddRange(fruta, secos, legumes, sumos);

        // Cria um produto. Disponível só se houver stock (a regra da classe Produto).
        // As navegações (categoria, modoentrega) chegam: o EF Core preenche as chaves estrangeiras.
        // Ficha 8: a taxa de IVA vem da categoria, e há produtos "mais vendidos" (para a sugestão da Home).
        // As taxas são de exemplo: foram escolhidas para as encomendas terem três taxas diferentes
        // no resumo fiscal, não são uma referência fiscal.
        int Taxa(Categoria c) => c == secos ? TaxasIva.Intermedia : c == sumos ? TaxasIva.Normal : TaxasIva.Reduzida;

        Produto P(string nome, string detalhe, decimal preco, decimal stock, Categoria categoria,
            ModoEntrega modo, string imagem, bool promocao = false, bool maisVendido = false) => new()
            {
                Nome = nome,
                Detalhe = detalhe,
                Preco = preco,
                EmStock = stock,
                Disponivel = stock > 0,
                Promocao = promocao,
                MaisVendido = maisVendido,
                TaxaIva = Taxa(categoria),
                Origem = "Portugal",
                categoria = categoria,
                modoentrega = modo,
                UrlImagem = imagem,
                Imagem = Le(imagem)
            };

        context.Produtos.AddRange(
            P("Laranja", "Laranja do Algarve, doce e sumarenta", 1.49m, 120, fruta, kg, "laranja.png", promocao: true),
            P("Maçã", "Maçã de Alcobaça", 1.99m, 80, fruta, kg, "maca.png", maisVendido: true),
            P("Banana", "Banana da Madeira", 1.79m, 60, fruta, kg, "banana.png", maisVendido: true),
            P("Morangos", "Morangos frescos, caixa de 500 g", 2.99m, 25, fruta, uni, "morangos.png", promocao: true),
            P("Uvas", "Uva branca sem grainha", 3.49m, 30, fruta, kg, "uvas.png"),
            P("Kiwi", "Kiwi de Ponte de Lima", 2.49m, 40, fruta, kg, "kiwi.png"),
            P("Pera", "Pera Rocha do Oeste", 1.89m, 70, fruta, kg, "pera.png"),
            P("Ananás", "Ananás dos Açores", 3.99m, 15, fruta, uni, "ananas.png"),
            P("Cerejas", "Cereja do Fundão", 6.99m, 10, fruta, kg, "cerejas.png", maisVendido: true),
            P("Melancia", "Melancia (fora de época, sem stock)", 0.99m, 0, fruta, kg, "melancia.png"),
            P("Limão", "Limão para sumo e tempero", 1.29m, 50, fruta, kg, "limao.png"),
            P("Amendoim", "Amendoim torrado, saco de 250 g", 1.99m, 40, secos, uni, "amendoim.png"),
            P("Castanhas", "Castanha de Trás-os-Montes", 4.99m, 35, secos, kg, "castanhas.png"),
            P("Coco", "Coco inteiro", 1.69m, 20, secos, uni, "coco.png"),
            P("Cenoura", "Cenoura biológica", 0.99m, 90, legumes, kg, "cenoura.png"),
            P("Brócolos", "Brócolos frescos", 2.29m, 30, legumes, kg, "brocolos.png"),
            P("Tomate", "Tomate coração-de-boi", 2.49m, 45, legumes, kg, "tomate.png"),
            P("Sumo de Laranja", "Sumo de laranja natural, 1 litro", 2.79m, 24, sumos, lt, "sumo-de-laranja.png"),
            P("Sumo Tropical", "Sumo de frutos tropicais, pack de 6", 4.49m, 12, sumos, pack6, "sumo-tropical.png", promocao: true)
        );

        // Um só SaveChangesAsync: grava tudo (INSERT de modos, categorias e produtos).
        await context.SaveChangesAsync();
    }
}