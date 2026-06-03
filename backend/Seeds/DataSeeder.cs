using Estacionamento.Data;
using Estacionamento.Models;
using static BCrypt.Net.BCrypt;

namespace Estacionamento.Seeds;


public static class DataSeeder
{
    
    public static async Task SeedDataAsync(AppDbContext context)
    {
        try
        {
            
            if (context.Usuarios.Any() || context.Vagas.Any() || context.Veiculos.Any())
            {
                Console.WriteLine("Dados já existem no banco de dados. Pulando seed...");
                return; 
            }

            Console.WriteLine("Iniciando seed do banco de dados...");

            
            var usuarios = new List<Usuario>
            {
                
                new Usuario
                {
                    Login = "admin",
                    Senha = HashPassword("admin123"),
                    Nome = "Administrador",
                    Email = "admin@estacionamento.com",
                    DataCriacao = DateTime.UtcNow,
                    DataAtualizacao = DateTime.UtcNow
                },
                
                
                new Usuario
                {
                    Login = "gerente",
                    Senha = HashPassword("gerente123"),
                    Nome = "Gerente do Estacionamento",
                    Email = "gerente@estacionamento.com",
                    DataCriacao = DateTime.UtcNow,
                    DataAtualizacao = DateTime.UtcNow
                },
                
                
                new Usuario
                {
                    Login = "operador",
                    Senha = HashPassword("operador123"),
                    Nome = "Operador",
                    Email = "operador@estacionamento.com",
                    DataCriacao = DateTime.UtcNow,
                    DataAtualizacao = DateTime.UtcNow
                }
            };

            
            context.Usuarios.AddRange(usuarios);
            
            
            await context.SaveChangesAsync();
            Console.WriteLine($"✓ {usuarios.Count} usuários criados");

            
            
            var vagas = new List<Vaga>();
            string[] andares = { "A", "B", "C" };
            int andar = 1;
            
            foreach (var andarPrefix in andares)
            {
                
                for (int i = 1; i <= 10; i++)
                {
                    vagas.Add(new Vaga
                    {
                        Numero = $"{andarPrefix}{i:D3}",
                        Andar = andar,
                        Status = "Disponível",
                        Observacao = $"Vaga {i} do andar {andar}",
                        DataCriacao = DateTime.UtcNow,
                        DataAtualizacao = DateTime.UtcNow
                    });
                }
                andar++;

            }
            context.Vagas.AddRange(vagas);
            await context.SaveChangesAsync();
            Console.WriteLine($"✓ {vagas.Count} vagas criadas");

            
            var veiculos = new List<Veiculo>
            {
                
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
