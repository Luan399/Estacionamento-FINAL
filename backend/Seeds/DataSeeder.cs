using Estacionamento.Data;
using Estacionamento.Models;
using static BCrypt.Net.BCrypt;

namespace Estacionamento.Seeds;

/// <summary>
/// ============================================================================
/// CLASSE: DataSeeder - Responsável por Popular Dados Iniciais de Teste
/// ============================================================================
/// 
/// PARA QUÊ SERVE?
/// ───────────────
/// O DataSeeder é responsável por criar dados iniciais (seed) no banco de dados
/// quando a aplicação inicia pela primeira vez. É fundamental para:
///
/// 1. TESTES: Ter dados prontos para testar os endpoints sem criar manualmente
/// 2. DEMONSTRAÇÃO: Mostrar como a aplicação funciona com dados reais
/// 3. DESENVOLVIMENTO: Evitar erros causados por banco vazio
/// 4. DEFESA DE CÓDIGO: Demonstrar que o sistema funciona com dados
///
/// O PADRÃO DE SEED:
/// ──────────────
/// Um padrão comum em desenvolvimento é popular o banco com dados "fake"
/// que permitem testar toda funcionalidade sem interferer em dados de produção.
/// 
/// Analogia: Como um videogame que começa com armas e inimigos pré-colocados
/// para você poder jogar logo (em vez de criar tudo do zero).
/// ============================================================================
/// </summary>
public static class DataSeeder
{
    /// <summary>
    /// MÉTODO: SeedDataAsync
    /// ────────────────────
    /// Método assíncrono que popula o banco de dados com dados iniciais
    /// 
    /// Parâmetro: AppDbContext context = Contexto do banco de dados (injeção de dependência)
    /// </summary>
    public static async Task SeedDataAsync(AppDbContext context)
    {
        try
        {
            // ════════════════════════════════════════════════════════════════════════════════
            // PASSO 1: VERIFICAR SE DADOS JÁ EXISTEM (Evitar Duplicação)
            // ════════════════════════════════════════════════════════════════════════════════
            // 
            // Por quê? Se rodássemos o seed toda vez que a aplicação inicia, 
            // duplicaríamos dados. Esse check evita que tenhamos 1000 usuários "admin"
            //
            // Any() = verifica se existe QUALQUER registro na tabela
            // Se encontrar dados em Usuarios OU Vagas OU Veiculos, sai do método
            if (context.Usuarios.Any() || context.Vagas.Any() || context.Veiculos.Any())
            {
                Console.WriteLine("Dados já existem no banco de dados. Pulando seed...");
                return; // Sair do método (não fazer nada)
            }

            Console.WriteLine("Iniciando seed do banco de dados...");

            // ════════════════════════════════════════════════════════════════════════════════
            // PASSO 2: CRIAR USUÁRIOS DE TESTE COM 3 PERFIS DIFERENTES
            // ════════════════════════════════════════════════════════════════════════════════
            //
            // Criamos 3 usuários com diferentes níveis de acesso para testar autenticação:
            // - Admin: Acesso total ao sistema
            // - Gerente: Gerencia vagas e veículos
            // - Operador: Apenas registra entradas e saídas
            //
            var usuarios = new List<Usuario>
            {
                // USUÁRIO 1: ADMIN (Administrador do Sistema)
                new Usuario
                {
                    Login = "admin",                                    // Identificador único para login
                    Senha = HashPassword("admin123"),                   // IMPORTANTE: Usar BCrypt para criptografar!
                                                                        // HashPassword transforma "admin123" em hash irreversível
                                                                        // Nunca armazenar senhas em texto plano (VULNERABILIDADE DE SEGURANÇA)
                    Nome = "Administrador",                             // Nome legível
                    Email = "admin@estacionamento.com",                 // Email do usuário
                    DataCriacao = DateTime.UtcNow,                      // Data/hora de criação (UTC = padrão internacional)
                    DataAtualizacao = DateTime.UtcNow                   // Data/hora da última atualização
                },
                
                // USUÁRIO 2: GERENTE
                new Usuario
                {
                    Login = "gerente",
                    Senha = HashPassword("gerente123"),                 // HashPassword é um método estático do BCrypt
                    Nome = "Gerente do Estacionamento",
                    Email = "gerente@estacionamento.com",
                    DataCriacao = DateTime.UtcNow,
                    DataAtualizacao = DateTime.UtcNow
                },
                
                // USUÁRIO 3: OPERADOR
                new Usuario
                {
                    Login = "operador",
                    Senha = HashPassword("operador123"),                // Exemplo de bcrypt hash:
                    Nome = "Operador",                                  // $2a$11$N9qo8uLO... (irreversível)
                    Email = "operador@estacionamento.com",
                    DataCriacao = DateTime.UtcNow,
                    DataAtualizacao = DateTime.UtcNow
                }
            };

            // AddRange = adiciona todos os usuários da lista ao DbContext (não salva ainda)
            context.Usuarios.AddRange(usuarios);
            
            // SaveChangesAsync = persiste (salva) as mudanças no banco de forma assíncrona
            // Await = espera a operação terminar (importante em operações de I/O como banco)
            await context.SaveChangesAsync();
            Console.WriteLine($"✓ {usuarios.Count} usuários criados");

            // ════════════════════════════════════════════════════════════════════════════════
            // PASSO 3: CRIAR VAGAS DE ESTACIONAMENTO EM 3 ANDARES (A, B, C)
            // ════════════════════════════════════════════════════════════════════════════════
            //
            // Estrutura de vagas:
            // Andar A: A001, A002, A003... A010 (10 vagas)
            // Andar B: B001, B002, B003... B010 (10 vagas)
            // Andar C: C001, C002, C003... C010 (10 vagas)
            // Total: 30 vagas
            //
            var vagas = new List<Vaga>();                             // Lista para armazenar temporariamente
            string[] andares = { "A", "B", "C" };                      // Array com prefixos dos andares
            int andar = 1;                                             // Número do andar (1, 2, 3)

            // Percorrer cada andar (A, B, C)
            foreach (var andarPrefix in andares)
            {
                // Para cada andar, criar 10 vagas
                for (int i = 1; i <= 10; i++)
                {
                    vagas.Add(new Vaga
                    {
                        Numero = $"{andarPrefix}{i:D3}",                // Formato: A001, A002... A010, B001...
                                                                        // :D3 = formata como 3 dígitos (001, 002, 003)
                        Andar = andar,                                  // Número do andar (1, 2, 3)
                        Status = "Disponível",                          // Status inicial: todas vagas livres
                        Observacao = $"Vaga {i} do andar {andar}",      // Descrição da vaga
                        DataCriacao = DateTime.UtcNow,                  // Quando foi criada
                        DataAtualizacao = DateTime.UtcNow               // Última vez que foi modificada
                    });
                }
                andar++;                                               // Incrementar número do andar (1→2→3)
            }

            // Adicionar todas as vagas ao contexto
            context.Vagas.AddRange(vagas);
            await context.SaveChangesAsync();                           // Salvar no banco
            Console.WriteLine($"✓ {vagas.Count} vagas criadas");

            // ════════════════════════════════════════════════════════════════════════════════
            // PASSO 4: CRIAR VEÍCULOS DE EXEMPLO (para testar movimentações)
            // ════════════════════════════════════════════════════════════════════════════════
            //
            // Criamos veículos para testar os endpoints de movimentação
            // (registrar entrada/saída de veículos no estacionamento)
            //
            var veiculos = new List<Veiculo>
            {
                // VEÍCULO 1: Toyota Corolla (Prata)
                new Veiculo
                {
                    Placa = "ABC1234",                                  // Placa única (validada como única no banco)
                    Marca = "Toyota",                                   // Fabricante
                    Modelo = "Corolla",                                 // Modelo do carro
                    Cor = "Prata",                                      // Cor para identificação
                    Ano = 2023,                                         // Ano de fabricação
                    Proprietario = "João Silva",                        // Nome do dono
                    Email = "joao@example.com",                         // Contato
                    Telefone = "11999999999",                           // Contato
                    DataCriacao = DateTime.UtcNow,
                    DataAtualizacao = DateTime.UtcNow
                },
                
                // VEÍCULO 2: Honda Civic (Preto)
                new Veiculo
                {
                    Placa = "XYZ9876",
                    Marca = "Honda",
                    Modelo = "Civic",
                    Cor = "Preto",
                    Ano = 2022,
                    Proprietario = "Maria Santos",
                    Email = "maria@example.com",
                    Telefone = "11988888888",
                    DataCriacao = DateTime.UtcNow,
                    DataAtualizacao = DateTime.UtcNow
                },
                
                // VEÍCULO 3: Volkswagen Gol (Branco)
                new Veiculo
                {
                    Placa = "DEF5678",
                    Marca = "Volkswagen",
                    Modelo = "Gol",
                    Cor = "Branco",
                    Ano = 2021,
                    Proprietario = "Pedro Costa",
                    Email = "pedro@example.com",
                    Telefone = "11987654321",
                    DataCriacao = DateTime.UtcNow,
                    DataAtualizacao = DateTime.UtcNow
                },
                
                // VEÍCULO 4: Fiat Uno (Vermelho)
                new Veiculo
                {
                    Placa = "GHI1111",
                    Marca = "Fiat",
                    Modelo = "Uno",
                    Cor = "Vermelho",
                    Ano = 2020,
                    Proprietario = "Ana Oliveira",
                    Email = "ana@example.com",
                    Telefone = "11985555555",
                    DataCriacao = DateTime.UtcNow,
                    DataAtualizacao = DateTime.UtcNow
                }
            };

            // Adicionar todos os veículos ao contexto
            context.Veiculos.AddRange(veiculos);
            await context.SaveChangesAsync();                           // Salvar no banco
            Console.WriteLine($"✓ {veiculos.Count} veículos criados");

            // ════════════════════════════════════════════════════════════════════════════════
            // PASSO 5: MENSAGEM DE SUCESSO
            // ════════════════════════════════════════════════════════════════════════════════
            Console.WriteLine("\n✓ Seed completado com sucesso!");
        }
        catch (Exception ex)  // Se algo der errado (erro de banco, validação, etc)
        {
            // Registrar o erro
            Console.WriteLine($"✗ Erro durante o seed: {ex.Message}");
            throw;              // Relançar a exceção para que o programa saiba que falhou
        }
    }
}
