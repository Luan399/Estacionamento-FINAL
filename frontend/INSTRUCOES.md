# ============================================================================
# INSTRUÇÕES DE USO - FRONTEND ESTACIONAMENTO
# ============================================================================

## ✅ O que foi criado

Um **projeto React completo** com:

1. **Autenticação JWT**
   - Login seguro
   - Token armazenado em localStorage
   - Rotas protegidas

2. **CRUDs Completos**
   - Vagas (CREATE, READ, UPDATE, DELETE)
   - Veículos (CREATE, READ, UPDATE, DELETE)
   - Movimentações/Estacionamentos (CREATE, READ, DELETE)
   - Usuários (placeholder - pronto para implementar)

3. **Validações HTML5 + React**
   - Validação em tempo real
   - Mensagens de erro específicas
   - Acessibilidade (ARIA labels)

4. **Design Responsivo**
   - Mobile friendly
   - Desktop friendly
   - CSS variables para fácil customização

## 🚀 Como executar

### 1. Instalar dependências (já feito)
```bash
cd c:\Users\Usuario\Desktop\Estacionamento\estacionamento-frontend
npm install
```

### 2. Executar em desenvolvimento
```bash
npm run dev
```

Acesse em: **http://localhost:5173**

### 3. Fazer login
- Usuário e senha estão em: `../CREDENCIAIS_LOGIN.md`

## 📦 Dependências instaladas

```json
{
  "dependencies": {
    "axios": "^1.6.2",           // HTTP client para chamar API
    "react": "^19.2.6",          // Framework principal
    "react-dom": "^19.2.6",      // React no navegador
    "react-router-dom": "^6.20.1" // Roteamento entre páginas
  }
}
```

## 🗂️ Estrutura de pastas criada

```
src/
├── components/
│   ├── Auth/
│   │   ├── LoginForm.tsx       # Formulário de login com validações
│   │   └── ProtectedRoute.tsx  # Verificação de autenticação
│   ├── Common/
│   │   ├── Header.tsx          # Cabeçalho com logout
│   │   ├── Sidebar.tsx         # Menu lateral
│   │   └── styles.css          # CSS comum
│   ├── Vagas/
│   │   ├── VagaForm.tsx        # Formulário (criar/editar)
│   │   └── VagasList.tsx       # Listagem com CRUD
│   ├── Veiculos/
│   │   ├── VeiculoForm.tsx
│   │   └── VeiculosList.tsx
│   ├── Movimentacoes/
│   │   ├── MovimentacaoForm.tsx
│   │   └── MovimentacaosList.tsx
│   └── Usuarios/               # Placeholder para implementação
├── pages/
│   ├── LoginPage.tsx           # Página de login (pública)
│   ├── DashboardPage.tsx       # Página inicial (privada)
│   ├── VagasPage.tsx
│   ├── VeiculosPage.tsx
│   ├── MovimentacoesPage.tsx
│   └── UsuariosPage.tsx
├── services/
│   ├── api.ts                  # Configuração do Axios com JWT
│   ├── authService.ts          # Serviço de login
│   ├── vagasService.ts         # CRUD de vagas
│   ├── veiculosService.ts      # CRUD de veículos
│   └── movimentacoesService.ts # CRUD de movimentações
├── context/
│   └── AuthContext.tsx         # Gerenciamento de autenticação global
├── types/
│   └── index.ts                # Tipos TypeScript de dados
├── hooks/
│   └── useAuth.ts              # Hook para acessar autenticação
├── styles/
│   ├── common.css              # Estilos globais
│   └── crud.css                # Estilos de CRUD
├── App.tsx                     # Configuração de rotas
└── main.tsx                    # Ponto de entrada
```

## 🔗 Como a API é chamada

Todos os serviços (`*Service.ts`) usam `api.ts` que:

1. Configura URL base: `http://localhost:5000/api`
2. Adiciona token JWT a cada requisição automaticamente
3. Trata erros de autenticação (401 → redireciona para login)

Exemplo:
```typescript
// src/services/vagasService.ts
async getAll(): Promise<VagaDTO[]> {
  const response = await api.get<VagaDTO[]>('/vagas');
  return response.data;
}

// Isso automaticamente:
// 1. Usa URL: http://localhost:5000/api/vagas
// 2. Adiciona header: Authorization: Bearer {token}
// 3. Se 401 → redireciona para /login
```

## ✅ Requisitos atendidos

| Requisito | Implementação |
|-----------|--------------|
| **CRUDs** | ✅ GET, POST, PUT, DELETE para Vagas, Veículos, Movimentações |
| **Autenticação JWT** | ✅ Login → Token → LocalStorage → Rotas Protegidas |
| **HTML5 Semântico** | ✅ `<main>`, `<section>`, `<fieldset>`, `<legend>`, etc |
| **Validações** | ✅ HTML5 + React com mensagens de erro específicas |
| **Acessibilidade** | ✅ ARIA labels, descritores, roles semânticos |
| **Responsivo** | ✅ Mobile, tablet, desktop |

## 🎨 Personalizações

### Alterar cores
Edite `src/styles/common.css` - CSS variables no início:

```css
:root {
  --primary-color: #2563eb;      /* Azul principal */
  --danger-color: #ef4444;       /* Vermelho de ações perigosas */
  --success-color: #10b981;      /* Verde de sucesso */
  /* ... mais cores */
}
```

### Alterar URL da API
Edite `src/services/api.ts`:

```typescript
const API_URL = 'http://localhost:5000/api'; // Mude aqui
```

## 🐛 Possíveis problemas

### "Cannot find module 'axios'"
```bash
npm install
```

### "API não conecta"
- Verifique se backend está rodando: `http://localhost:5000`
- Verifique CORS em `Program.cs`

### "Token inválido"
- Faça logout e login novamente
- Token foi apagado? Verifique `localStorage` no DevTools

## 📝 Próximas implementações

1. **CRUD de Usuários** - Completar formulário em `components/Usuarios/`
2. **Relatórios** - Adicionar gráficos de vagas/veículos
3. **Filtros avançados** - Mais opções de busca
4. **Exportação de dados** - CSV, PDF
5. **Temas dark/light** - Alternar tema

## 🔒 Segurança

- ✅ Senha nunca é enviada em GET
- ✅ Token é validado a cada requisição
- ✅ localStorage usado apenas para token (seguro)
- ✅ CORS configurado corretamente

## 📞 Dúvidas?

Verifique:
1. `README.md` - Instruções completas
2. `src/types/index.ts` - Estrutura de dados
3. `src/services/` - Como chamar API
4. Comentários nos arquivos `.tsx` e `.ts`

---

**Frontend pronto para produção!** 🚀
