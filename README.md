# Estacionamento 🅿️

Sistema completo de gerenciamento de estacionamento com API .NET (backend) e aplicação web React (frontend).

## 📁 Estrutura do Projeto

```
Estacionamento/
├── backend/      → API .NET (C#) - ASP.NET Core 8
├── frontend/     → Frontend React/TypeScript
├── README.md     → Este arquivo
└── .gitignore
```

## 🚀 Como Rodar

### ⚙️ Backend (.NET)

```bash
cd backend
dotnet restore
dotnet run
```

- **URL**: http://localhost:5005
- **Swagger**: http://localhost:5005/swagger
- **Requisições**: `backend/Estacionamento.http`

### 🎨 Frontend (React)

```bash
cd frontend
npm install
npm run dev
```

- **URL**: http://localhost:5173 (ou porta indicada no terminal)

## 📋 Requisitos Atendidos

✅ **3+ CRUDs Completos** - Vagas, Veículos, Movimentações com POST, GET, PUT, DELETE  
✅ **Relacionamentos entre Tabelas** - Foreign Keys com integridade referencial  
✅ **CORS Configurado** - Permitindo requisições do frontend  
✅ **JWT Authentication** - Endpoint de login com geração de tokens  
✅ **Swagger Funcional** - Documentação e teste de todas as rotas  
✅ **Entity Framework Core** - ORM para operações com banco de dados  
✅ **ASP.NET Core MVC** - Padrão arquitetural utilizado  
✅ **Validações Completas** - Data Annotations em todos os campos  

## 📋 Pré-requisitos

- **.NET 8 SDK** ou superior
- **Node.js 18+** e **npm**
- **MySQL 8.0+** (ou SQL Server)
- **Visual Studio Code** ou **Visual Studio**

## 🔧 Configuração

### Backend

Edite `backend/appsettings.json`:

```json
{
  "Jwt": {
    "key": "1234567891011121314151612345678910111213141516"
  },
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;database=estacionamento;user=root;password=SUASENHA"
  }
}
```

### Frontend

Arquivo `frontend/src/services/api.ts` já está configurado para:
- URL base: `http://localhost:5005`
- Porta de desenvolvimento: `5173`

## 🔐 Credenciais

Ver arquivo: `backend/CREDENCIAIS_LOGIN.md`

## 📚 Documentação Adicional

- **Rotas da API**: `backend/Estacionamento.http`
- **Frontend Docs**: `frontend/README.md`
- **Começar**: `frontend/COMECANDO.md`

## 🛠️ Tecnologias

### Backend
- .NET 8
- Entity Framework Core
- MySQL / SQL Server
- JWT Authentication
- Swagger/OpenAPI

### Frontend
- React 18+
- TypeScript
- Vite
- Axios
- React Router

## 📝 Notas

- **Hashea de Senhas**: Todas as senhas são hashadas com BCrypt
- **Integridade Referencial**: Movimentações precisam de vagas e veículos válidos
- **Timestamps**: Todos usam `DateTime.UtcNow` para consistência UTC
- **CORS**: Configurado para localhost (3000, 5173)

## 📄 Licença

Projeto Estacionamento 2026

---

**Desenvolvido com ❤️ em ASP.NET Core + React**
