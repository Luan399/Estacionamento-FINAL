using System.ComponentModel.DataAnnotations;

namespace Estacionamento.Models;

/// <summary>
/// ════════════════════════════════════════════════════════════════════════════════════
/// CLASSE: Usuario - Entidade de Usuário do Sistema
/// ════════════════════════════════════════════════════════════════════════════════════
/// 
/// O QUE É?
/// ────────
/// Esta classe representa um usuário do sistema de estacionamento.
/// É a entidade principal para autenticação e controle de acesso.
/// 
/// RESPONSABILIDADES:
/// ──────────────────
/// 1. Armazenar informações do usuário (login, senha, nome, email)
/// 2. Validar dados através de Data Annotations
/// 3. Ser mapeada para tabela "Usuarios" no banco de dados pelo Entity Framework
/// 
/// RELACIONAMENTO NO BANCO:
/// ───────────────────────
/// A tabela Usuarios NÃO tem relacionamentos diretos
/// Mas é referenciada por logs de auditoria e históricos
/// 
/// DATA ANNOTATIONS (Validações):
/// ──────────────────────────────
/// São atributos que validam dados ANTES de serem salvos no banco
/// Funcionam em 2 camadas:
/// 1. ClientSide: Frontend valida antes de enviar
/// 2. ServerSide: Backend valida se alguém tentar burlar (IMPORTANTE!)
/// 
/// ANALOGIA:
/// ────────
/// É como um formulário de cadastro com campos obrigatórios:
/// - [Required] = campo que você PRECISA preencher
/// - [StringLength] = limite de caracteres (senhas muito longas são suspeitas)
/// - [EmailAddress] = verifica se é um email válido
/// ════════════════════════════════════════════════════════════════════════════════════
/// </summary>
public class Usuario
{
    // ════════════════════════════════════════════════════════════════════════════════════
    // PROPRIEDADE: Id
    // ════════════════════════════════════════════════════════════════════════════════════
    // 
    // Identificador único do usuário (Primary Key)
    // 
    // Por quê? Porque no banco de dados precisamos de uma forma de identificar
    // cada usuário de forma única. Não podemos usar Login como chave porque o 
    // usuário poderia mudar de login no futuro.
    // 
    // Tipo: int = número inteiro (SQL Server: INT, MySQL: INT)
    // Entity Framework configura automaticamente como:
    // - Auto-increment (incrementa automaticamente)
    // - Chave primária (Primary Key)
    // - Não nulo (NOT NULL)
    // 
    // Exemplo: Usuario 1, Usuario 2, Usuario 3, etc
    public int Id { get; set; }

    // ════════════════════════════════════════════════════════════════════════════════════
    // PROPRIEDADE: Login
    // ════════════════════════════════════════════════════════════════════════════════════
    // 
    // O nome de usuário para login (como "admin", "gerente", "operador")
    // 
    // [Required] = OBRIGATÓRIO
    // └─ Significa que este campo NÃO pode ser null ou vazio
    // └─ Se o usuário tentar enviar um objeto sem Login, recebe erro 400 (Bad Request)
    // └─ Mensagem customizada: "O login é obrigatório"
    //
    // [StringLength(50, MinimumLength = 3)]
    // └─ Mínimo 3 caracteres: "ab" NÃO é válido (muito curto, inseguro)
    // └─ Máximo 50 caracteres: proteção contra ataques (dados gigantescos)
    // └─ Exemplo VÁLIDO: "admin" (5 caracteres)
    // └─ Exemplo INVÁLIDO: "ab" (2 caracteres, muito curto)
    // └─ Exemplo INVÁLIDO: "abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyz" (>50 chars)
    //
    // = string.Empty = valor padrão é string vazia (evita null reference exception)
    //
    [Required(ErrorMessage = "O login é obrigatório")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "O login deve ter entre 3 e 50 caracteres")]
    public string Login { get; set; } = string.Empty;

    // ════════════════════════════════════════════════════════════════════════════════════
    // PROPRIEDADE: Senha
    // ════════════════════════════════════════════════════════════════════════════════════
    //
    // A senha do usuário CRIPTOGRAFADA com BCrypt (nunca em texto plano!)
    //
    // IMPORTANTE: NUNCA armazenar senhas em texto plano!
    // 
    // Fluxo correto de segurança:
    // 1. Usuário envia: "admin123"
    // 2. Backend faz hash com BCrypt: "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcg7Yriy..."
    // 3. Armazena no banco: "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcg7Yriy..."
    // 4. Ao fazer login novamente:
    //    a. Recebe: "admin123"
    //    b. Valida com Verify(): BCrypt.Verify("admin123", hash_salvo) = true
    //    c. Acesso concedido!
    //
    // Por quê BCrypt? Porque:
    // - Hash é irreversível (você não consegue descobrir a senha original)
    // - Usa Salt (adiciona aleatoriedade)
    // - Lento propositalmente (impede ataques de força bruta)
    // - Padrão de segurança da indústria
    //
    // [StringLength(255)] = senhas encriptadas são longas
    // BCrypt gera hashes com ~60 caracteres, então 255 é seguro
    //
    [Required(ErrorMessage = "A senha é obrigatória")]
    [StringLength(255, MinimumLength = 6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres")]
    public string Senha { get; set; } = string.Empty;

    // ════════════════════════════════════════════════════════════════════════════════════
    // PROPRIEDADE: Nome
    // ════════════════════════════════════════════════════════════════════════════════════
    //
    // Nome completo do usuário (ex: "João da Silva")
    //
    // [Required] = Obrigatório
    // [StringLength(100, MinimumLength = 3)] = Entre 3 e 100 caracteres
    // 
    // Exemplos válidos: "João", "Maria Santos", "Pedro da Silva Costa"
    // Exemplos inválidos: "Jo" (muito curto), "" (vazio)
    //
    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
    public string Nome { get; set; } = string.Empty;

    // ════════════════════════════════════════════════════════════════════════════════════
    // PROPRIEDADE: Email
    // ════════════════════════════════════════════════════════════════════════════════════
    //
    // Email de contato do usuário (OPCIONAL)
    //
    // ? = Nullable
    // └─ Significa que pode ser null (string? em vez de string)
    // └─ Não é obrigatório (nenhum [Required])
    // └─ Usuário pode cadastrar sem email
    //
    // [EmailAddress] = Valida formato de email
    // └─ Exemplo VÁLIDO: "joao@example.com"
    // └─ Exemplo INVÁLIDO: "joao@" ou "joao" ou "@@example.com"
    // └─ Usa regex por baixo para validar padrão email
    //
    // [StringLength(100)] = Máximo 100 caracteres (emails geralmente <100)
    //
    [EmailAddress(ErrorMessage = "O email deve ser válido")]
    [StringLength(100, ErrorMessage = "O email deve ter no máximo 100 caracteres")]
    public string? Email { get; set; }

    // ════════════════════════════════════════════════════════════════════════════════════
    // PROPRIEDADE: DataCriacao
    // ════════════════════════════════════════════════════════════════════════════════════
    //
    // Data e hora de quando o usuário foi criado
    //
    // Tipo: DateTime (data + hora + timezone)
    // Valor padrão: DateTime.UtcNow
    // └─ UtcNow = horário mundial (evita problemas de timezone)
    // └─ Sempre registra QUANDO o registro foi criado
    //
    // Uso: Auditoria, relatórios, análise de crescimento
    // Exemplo: "01/05/2026 15:30:45 UTC"
    //
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    // ════════════════════════════════════════════════════════════════════════════════════
    // PROPRIEDADE: DataAtualizacao
    // ════════════════════════════════════════════════════════════════════════════════════
    //
    // Data e hora de quando o usuário foi atualizado pela última vez
    //
    // Tipo: DateTime
    // Valor padrão: DateTime.UtcNow
    // 
    // Quando atualizar? Toda vez que:
    // - Usuário muda senha
    // - Usuário muda email
    // - Usuário muda nome
    // - Admin muda permissões
    //
    // Uso: Saber se usuário é ativo, se há atualizações recentes, etc
    // Exemplo: "01/05/2026 16:45:00 UTC" (atualizado hoje)
    //
    // Fluxo no Controller:
    // ```csharp
    // usuario.Nome = novoNome;
    // usuario.DataAtualizacao = DateTime.UtcNow;  // IMPORTANTE: atualizar timestamp
    // await _context.SaveChangesAsync();
    // ```
    //
    public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;
}