## 🔐 **CREDENCIAIS PARA LOGIN**

### ✅ 3 Usuários Padrão Criados Automaticamente:

| Login | Senha | Nome | Role |
|-------|-------|------|------|
| **admin** | **admin123** | Administrador | Super usuário |
| **gerente** | **gerente123** | Gerente do Estacionamento | Gerente |
| **operador** | **operador123** | Operador | Operador |

---

### 🚀 **Como Obter Token JWT:**

#### **1. Fazer Login (POST)**
```bash
POST https://localhost:5005/api/auth/login
Content-Type: application/json

{
  "login": "admin",
  "senha": "admin123"
}
```

#### **Resposta (exemplo):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

---

### 📝 **Usar Token em Requisições:**

Copie o token e use no header `Authorization`:

```bash
GET https://localhost:5005/api/vagas
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

---

### 🧪 **Testar via Swagger:**

1. Acesse: **https://localhost:5005**
2. Clique no botão **"Authorize"** (cadeado 🔒)
3. Faça login com:
   - Login: `admin`
   - Senha: `admin123`
4. Copie o token recebido
5. Cole no campo Authorization: `Bearer {token}`

---

### 💡 **Teste Rápido no Swagger:**

1. Vá para **POST /api/auth/login**
2. Clique em **"Try it out"**
3. Cole o JSON:
   ```json
   {
     "login": "admin",
     "senha": "admin123"
   }
   ```
4. Clique em **Execute**
5. Copie o token da resposta
6. Clique no botão **Authorize** no topo
7. Cole: `Bearer {seu_token}`

---

### ✨ **Dados Adicionais Populados:**

Além dos 3 usuários, foram criados automaticamente:
- ✅ 30 Vagas (A001-A010, B001-B010, C001-C010)
- ✅ 4 Veículos de exemplo
- ✅ Exemplos de movimentações

---

### 🔄 **Para Resetar Dados:**

Se quiser limpar tudo e começar de novo:

```bash
cd c:\Users\Usuario\Desktop\Estacionamento

# Remover migrations
dotnet ef migrations remove -f

# Deletar banco (manualmente no MySQL Workbench)
DROP DATABASE estacionamento;

# Recriar
dotnet ef migrations add EstacionamentoInicial
dotnet ef database update

# API vai auto-popular com dados de teste
dotnet run
```

---

### 📊 **Status:**

- ✅ Banco criado
- ✅ Usuários criados
- ✅ Token JWT ativo
- ✅ Pronto para testar!

**Execute: `dotnet run` e teste os endpoints!** 🚀
