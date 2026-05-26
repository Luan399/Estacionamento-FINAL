using Microsoft.EntityFrameworkCore;
using Estacionamento.Models;

namespace Estacionamento.Data;

/// <summary>
/// ════════════════════════════════════════════════════════════════════════════════════
/// CLASSE: AppDbContext - Contexto Entity Framework Core (ORM)
/// ════════════════════════════════════════════════════════════════════════════════════
/// 
/// O QUÊ É?
/// ────────
/// AppDbContext é o "intermediário" entre sua aplicação C# e o banco de dados MySQL
/// Funciona como um "tradutor": transforma objetos C# em SQL e vice-versa
/// 
/// RESPONSABILIDADES:
/// ──────────────────
/// 1. Conectar à base de dados (string de conexão vem do Program.cs)
/// 2. Mapear classes C# (Models) para tabelas no banco
/// 3. Gerenciar relacionamentos entre tabelas (Foreign Keys)
/// 4. Executar queries (selects, inserts, updates, deletes)
/// 5. Controlar integridade referencial
/// 
/// ANALOGIA:
/// ────────
/// Se o banco de dados é um "arquivo gigante" onde dados são armazenados,
/// o DbContext é o "intermediário que lê e escreve" nesses arquivos.
/// 
/// Sem DbContext, você teria que escrever SQL manualmente:
///   // SEM ORM (tradicional)
///   "INSERT INTO Usuarios (Login, Nome) VALUES (@login, @nome)"
/// 
/// Com DbContext (ORM - Entity Framework):
///   // COM ORM (moderno)
///   var usuario = new Usuario { Login = "admin", Nome = "Admin" };
///   context.Usuarios.Add(usuario);
///   await context.SaveChangesAsync();
/// 
/// Benefício: Tipo-seguro, mais legível, menos SQL injetável
/// ════════════════════════════════════════════════════════════════════════════════════
/// </summary>
public class AppDbContext : DbContext
{
    // ════════════════════════════════════════════════════════════════════════════════════
    // CONSTRUTOR: AppDbContext
    // ════════════════════════════════════════════════════════════════════════════════════
    // 
    // Injeção de dependência (DI - Dependency Injection)
    // 
    // O que faz?
    // DbContextOptions<AppDbContext> = recebe as opções de configuração do Program.cs
    // :base(options) = passa para a classe pai (DbContext) as opções
    // 
    // Exemplo do fluxo:
    // 1. Program.cs: AddDbContext<AppDbContext>(options => options.UseMySql(...))
    // 2. Cria um DbContextOptions com config do MySQL
    // 3. Quando AppDbContext é instanciado, recebe essas opções via DI
    // 4. DbContext configura a conexão automaticamente
    // 
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}

    // ════════════════════════════════════════════════════════════════════════════════════
    // DBSETS: Coleções que representam tabelas no banco
    // ════════════════════════════════════════════════════════════════════════════════════
    // 
    // DbSet<T> = representa uma tabela no banco de dados
    // 
    // Cada DbSet permite fazer operações CRUD:
    //
    // CREATE: _context.Usuarios.Add(usuario);
    // READ:   var usuarios = await _context.Usuarios.ToListAsync();
    // UPDATE: usuario.Nome = "Novo Nome"; await _context.SaveChangesAsync();
    // DELETE: _context.Usuarios.Remove(usuario);
    //
    // Os nomes dos DbSets se tornam nomes das tabelas:
    // DbSet<Usuario> Usuarios  →  Tabela "Usuarios" no MySQL
    // DbSet<Vaga> Vagas        →  Tabela "Vagas" no MySQL
    // DbSet<Veiculo> Veiculos  →  Tabela "Veiculos" no MySQL
    // DbSet<Movimentacao>      →  Tabela "Movimentacoes" no MySQL
    //

    /// <summary>
    /// Tabela: Usuarios
    /// Representa todos os usuários do sistema
    /// Colunas: Id, Login, Senha, Nome, Email, DataCriacao, DataAtualizacao
    /// </summary>
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    /// <summary>
    /// Tabela: Vagas
    /// Representa todas as vagas de estacionamento
    /// Colunas: Id, Numero, Andar, Status, Observacao, DataCriacao, DataAtualizacao
    /// </summary>
    public DbSet<Vaga> Vagas => Set<Vaga>();

    /// <summary>
    /// Tabela: Veiculos
    /// Representa todos os veículos registrados
    /// Colunas: Id, Placa, Marca, Modelo, Cor, Ano, Proprietario, Email, Telefone, etc
    /// </summary>
    public DbSet<Veiculo> Veiculos => Set<Veiculo>();

    /// <summary>
    /// Tabela: Movimentacoes
    /// Representa entradas e saídas de veículos (histórico)
    /// Colunas: Id, VagaId, VeiculoId, DataEntrada, DataSaida, Valor, Status, etc
    /// </summary>
    public DbSet<Movimentacao> Movimentacoes => Set<Movimentacao>();

    // ════════════════════════════════════════════════════════════════════════════════════
    // MÉTODO: OnModelCreating
    // ════════════════════════════════════════════════════════════════════════════════════
    // 
    // Sobrescreve o método da classe pai para configurar o mapeamento das entidades
    // 
    // O que faz?
    // Define como cada Model é mapeado para tabelas e colunas no banco
    // Também define relacionamentos (Foreign Keys), índices e restrições
    // 
    // Quando é chamado?
    // Quando o Entity Framework instancia o DbContext pela primeira vez
    // 
    // IMPORTANTE: Tudo aqui é configuração FLUENT (encadeação de métodos)
    // Não é SQL, é C# que descreve como mapear para SQL
    // 
    protected override void OnModelCreating(ModelBuilder modelBuilder){

        // ════════════════════════════════════════════════════════════════════════════════════
        // CONFIGURAÇÃO 1: USUÁRIOS
        // ════════════════════════════════════════════════════════════════════════════════════
        // 
        // Configura como a classe Usuario mapeia para tabela Usuarios
        //
        modelBuilder.Entity<Usuario>(entity =>{
            // ÍNDICE ÚNICO em Login
            // O quê? Garante que NÃO pode haver 2 usuários com mesmo login
            // Por quê? Login é o identificador único para autenticação
            // Se permitisse duplicar, haveria confusão (qual é o "admin" correto?)
            // 
            // Exemplo de erro se tentasse violar:
            // usuario1.Login = "admin"  ✓ OK
            // usuario2.Login = "admin"  ✗ ERRO: Duplicate entry 'admin'
            //
            entity.HasIndex(u => u.Login).IsUnique();

            // Configuração das propriedades (colunas)
            entity.Property(u => u.Login).HasMaxLength(50).IsRequired();      // VARCHAR(50) NOT NULL
            entity.Property(u => u.Senha).HasMaxLength(255).IsRequired();     // VARCHAR(255) NOT NULL (hash é longo)
            entity.Property(u => u.Nome).HasMaxLength(100).IsRequired();      // VARCHAR(100) NOT NULL
            entity.Property(u => u.Email).HasMaxLength(100);                  // VARCHAR(100) NULL (opcional)
        });

        // ════════════════════════════════════════════════════════════════════════════════════
        // CONFIGURAÇÃO 2: VAGAS
        // ════════════════════════════════════════════════════════════════════════════════════
        // 
        // Configura como a classe Vaga mapeia para tabela Vagas
        //
        modelBuilder.Entity<Vaga>(entity =>{
            // Chave primária explícita (normalmente EF detecta automaticamente "Id")
            // Mas deixar explícito é uma boa prática
            entity.HasKey(v => v.Id);

            // Configuração das propriedades
            entity.Property(v => v.Numero).HasMaxLength(10).IsRequired();    // VARCHAR(10) NOT NULL - ex: "A001"
            entity.Property(v => v.Andar).IsRequired();                      // INT NOT NULL
            entity.Property(v => v.Status).HasMaxLength(20).IsRequired();    // VARCHAR(20) - "Disponível", "Ocupada"
            entity.Property(v => v.Observacao).HasMaxLength(255);            // VARCHAR(255) NULL

            // ÍNDICE ÚNICO em Numero
            // O quê? Garante que NÃO pode haver 2 vagas com mesmo número
            // Por quê? Número é como um "endereço" da vaga
            // Se houvesse duplicação, não seria possível identificar a vaga
            //
            entity.HasIndex(v => v.Numero).IsUnique();
        });

        // ════════════════════════════════════════════════════════════════════════════════════
        // CONFIGURAÇÃO 3: VEÍCULOS
        // ════════════════════════════════════════════════════════════════════════════════════
        // 
        // Configura como a classe Veiculo mapeia para tabela Veiculos
        //
        modelBuilder.Entity<Veiculo>(entity =>{
            entity.HasKey(v => v.Id);

            // Configuração das propriedades
            entity.Property(v => v.Placa).HasMaxLength(8).IsRequired();       // VARCHAR(8) NOT NULL - ex: "ABC1234"
            entity.Property(v => v.Marca).HasMaxLength(50).IsRequired();      // VARCHAR(50) - ex: "Toyota"
            entity.Property(v => v.Modelo).HasMaxLength(50).IsRequired();     // VARCHAR(50) - ex: "Corolla"
            entity.Property(v => v.Cor).HasMaxLength(30).IsRequired();        // VARCHAR(30) - ex: "Prata"
            entity.Property(v => v.Proprietario).HasMaxLength(100).IsRequired(); // VARCHAR(100)
            entity.Property(v => v.Email).HasMaxLength(100);                  // VARCHAR(100) NULL
            entity.Property(v => v.Telefone).HasMaxLength(20);                // VARCHAR(20) NULL

            // ÍNDICE ÚNICO em Placa
            // O quê? Garante que NÃO pode haver 2 veículos com mesma placa
            // Por quê? Placa é única no Brasil (CNJ - Conselho Nacional de Justiça)
            // Impede registrar o mesmo carro duas vezes
            //
            entity.HasIndex(v => v.Placa).IsUnique();
        });

        // ════════════════════════════════════════════════════════════════════════════════════
        // CONFIGURAÇÃO 4: MOVIMENTAÇÕES (RELACIONAMENTOS - PONTO CRÍTICO!)
        // ════════════════════════════════════════════════════════════════════════════════════
        // 
        // IMPORTANTE: Aqui é onde definimos os relacionamentos (Foreign Keys)
        // Isso é o "coração" de um banco de dados relacional
        //
        modelBuilder.Entity<Movimentacao>(entity =>{
            entity.HasKey(m => m.Id);

            // Configuração das propriedades
            entity.Property(m => m.Status).HasMaxLength(20).IsRequired();     // "Ativo", "Finalizado", "Cancelado"
            entity.Property(m => m.Observacoes).HasMaxLength(255);            // VARCHAR(255) NULL
            
            // Precision para valores monetários
            // HasPrecision(18,2) = até 18 dígitos, 2 casas decimais
            // Exemplo: 9999999999999999.99 (máximo)
            // Evita problemas de arredondamento com double
            //
            entity.Property(m => m.Valor).HasPrecision(18,2);

            // ════════════════════════════════════════════════════════════════════════════════════
            // RELACIONAMENTO 1: Movimentacao → Vaga (1:N)
            // ════════════════════════════════════════════════════════════════════════════════════
            // 
            // O QUÊ SIGNIFICA?
            // ────────────────
            // 1 Vaga pode ter MUITAS Movimentacoes
            // Exemplo:
            //   Vaga "A001":
            //   ├─ Movimentacao 1: Carro ABC1234 (09:00 a 10:00)
            //   ├─ Movimentacao 2: Carro XYZ9876 (10:30 a 11:30)
            //   └─ Movimentacao 3: Carro DEF5678 (14:00 a 15:00)
            //
            // CONFIGURAÇÃO FLUENT:
            // HasOne = "Movimentacao TEM UMA Vaga"
            // WithMany = "Vaga TEM MUITAS Movimentacoes"
            // HasForeignKey = "A chave estrangeira é VagaId em Movimentacao"
            // OnDelete(DeleteBehavior.Restrict) = NÃO DELETA movimentação se vaga for deletada (segurança)
            //
            entity.HasOne(m => m.Vaga)                  // Movimentacao tem uma Vaga
                .WithMany(v => v.Movimentacoes)         // Vaga tem muitas Movimentacoes
                .HasForeignKey(m => m.VagaId)           // A coluna VagaId é a chave estrangeira
                .OnDelete(DeleteBehavior.Restrict);     // Restringe deleção (proteção de integridade)

            // NO BANCO SQL GERADO:
            // ALTER TABLE Movimentacoes ADD CONSTRAINT FK_Movimentacoes_Vagas
            //   FOREIGN KEY (VagaId) REFERENCES Vagas(Id) ON DELETE RESTRICT;

            // ════════════════════════════════════════════════════════════════════════════════════
            // RELACIONAMENTO 2: Movimentacao → Veiculo (1:N)
            // ════════════════════════════════════════════════════════════════════════════════════
            // 
            // O QUÊ SIGNIFICA?
            // ────────────────
            // 1 Veiculo pode ter MUITAS Movimentacoes (histórico de estacionamentos)
            // Exemplo:
            //   Veiculo "ABC1234":
            //   ├─ Movimentacao 1: 01/05/2026 09:00 a 10:00 na Vaga A001
            //   ├─ Movimentacao 2: 01/05/2026 14:00 a 15:00 na Vaga B005
            //   └─ Movimentacao 3: 02/05/2026 08:00 a 09:30 na Vaga C003
            //
            entity.HasOne(m => m.Veiculo)               // Movimentacao tem um Veiculo
                .WithMany(v => v.Movimentacoes)         // Veiculo tem muitas Movimentacoes
                .HasForeignKey(m => m.VeiculoId)        // A coluna VeiculoId é a chave estrangeira
                .OnDelete(DeleteBehavior.Restrict);     // Restringe deleção

            // NO BANCO SQL GERADO:
            // ALTER TABLE Movimentacoes ADD CONSTRAINT FK_Movimentacoes_Veiculos
            //   FOREIGN KEY (VeiculoId) REFERENCES Veiculos(Id) ON DELETE RESTRICT;

            // ════════════════════════════════════════════════════════════════════════════════════
            // POR QUÊ OnDelete(DeleteBehavior.Restrict)?
            // ════════════════════════════════════════════════════════════════════════════════════
            // 
            // Outras opções:
            // - NoAction: Bloqueio silencioso (não faz nada)
            // - SetNull: Define como null (não faz sentido aqui, Foreign Keys não podem ser null)
            // - Cascade: Deleta tudo (PERIGOSO! Deletar uma vaga deletaria todo histórico)
            // - Restrict: RECUSA a deleção se houver movimentações (SEGURO!)
            //
            // Por que Restrict?
            // Queremos manter histórico de movimentações
            // Se deletarmos Vaga ou Veiculo enquanto tem movimentações ativas,
            // o sistema recusa a deleção protegendo a integridade de dados
            //
            // Exemplo de erro com Restrict:
            // DELETE FROM Vagas WHERE Id = 1;
            // ✗ ERRO: Cannot delete or update a parent row: 
            //   a foreign key constraint fails (FK_Movimentacoes_Vagas)
            //
            // Isso força o desenvolvedor a arquivar ou finalizar dados antes de deletar
        });
    }   
}