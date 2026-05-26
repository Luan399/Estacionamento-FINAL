# Sistema de Gerenciamento de Estacionamento - Frontend

Frontend React + Vite + TypeScript para gerenciamento completo de estacionamento.

## 🚀 Características

- ✅ **Autenticação JWT** - Login seguro com tokens
- ✅ **CRUD Completo** - Vagas, Veículos e Movimentações
- ✅ **HTML5 Semântico** - Estrutura acessível
- ✅ **Validações** - Frontend + Integração com Backend
- ✅ **Rotas Protegidas** - Acesso privado autenticado
- ✅ **Design Responsivo** - Mobile friendly

## 📋 Requisitos

- Node.js >= 16
- npm >= 8

## 🔧 Instalação

1. **Instalar dependências:**
```bash
npm install
```

2. **Configurar variáveis de ambiente** (opcional):
   - Por padrão, a API está configurada para `http://localhost:5000/api`
   - Se precisar alterar, edite `src/services/api.ts`

## 🏃 Executar Projeto

### Desenvolvimento
```bash
npm run dev
```
Acesse em: `http://localhost:5173`

### Build Produção
```bash
npm run build
```

### Preview da Build
```bash
npm run preview
```

## 📁 Estrutura do Projeto

```
src/
├── components/
│   ├── Auth/              # Login e ProtectedRoute
│   ├── Common/            # Header, Sidebar, Estilos
│   ├── Vagas/             # CRUD de Vagas
│   ├── Veiculos/          # CRUD de Veículos
│   ├── Movimentacoes/     # CRUD de Movimentações
│   └── Usuarios/          # CRUD de Usuários
├── pages/                 # Páginas da aplicação
├── services/              # Chamadas da API
├── context/               # Contexto de autenticação
├── types/                 # Tipos TypeScript
├── hooks/                 # Hooks customizados
└── styles/                # CSS global

```

## 🔑 Credenciais Padrão

Veja `CREDENCIAIS_LOGIN.md` na raiz do projeto para credenciais de teste.

## 🔗 Integração com API

A API backend deve estar rodando em `http://localhost:5000`

Endpoints principais:
- `POST /api/auth/login` - Autenticação
- `GET/POST/PUT/DELETE /api/vagas` - CRUD de Vagas
- `GET/POST/PUT/DELETE /api/veiculos` - CRUD de Veículos  
- `GET/POST/PUT/DELETE /api/movimentacoes` - CRUD de Movimentações

## ✅ Validações Implementadas

### Login
- Usuário: mínimo 3 caracteres
- Senha: mínimo 6 caracteres

### Vagas
- Número: obrigatório, máx 10 caracteres
- Andar: entre 1 e 10
- Status: disponível, ocupada ou manutenção

### Veículos
- Placa: formato brasileiro (ABC-1234 ou ABC-12CD)
- Marca: obrigatória, máx 50 caracteres
- Modelo: obrigatório, máx 50 caracteres
- Cor: opcional, máx 20 caracteres

### Movimentações
- Vaga: obrigatória
- Veículo: obrigatório
- Tipo: entrada ou saída

## 🎨 Estilos

Todos os estilos estão centralizados em `src/styles/common.css` com:
- Design responsivo
- Tema de cores customizável via CSS variables
- Componentes reutilizáveis (botões, forms, tabelas)
- Acessibilidade (aria-labels, semantic HTML)

## 🌐 Acessibilidade

- ✅ Tags HTML5 semânticas
- ✅ ARIA labels para screen readers
- ✅ Mensagens de erro associadas aos campos
- ✅ Validações clara ao usuário
- ✅ Suporte a teclado

## 📝 Lint e Build

```bash
npm run lint      # Verificar código
npm run build     # Build para produção
npm run preview   # Preview local da build
```

## 🐛 Troubleshooting

### Erro "Cannot find module"
```bash
npm install
```

### API não conecta
- Verificar se backend está rodando em `http://localhost:5000`
- Verificar se CORS está habilitado no backend

### Token expirado
- Fazer logout e login novamente
- Token é armazenado em `localStorage`

## 📞 Suporte

Para problemas com a API, veja a documentação em `../Program.cs`

---

**Desenvolvido com React, Vite e TypeScript** 🚀

- [@vitejs/plugin-react](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react) uses [Oxc](https://oxc.rs)
- [@vitejs/plugin-react-swc](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react-swc) uses [SWC](https://swc.rs/)

## React Compiler

The React Compiler is not enabled on this template because of its impact on dev & build performances. To add it, see [this documentation](https://react.dev/learn/react-compiler/installation).

## Expanding the ESLint configuration

If you are developing a production application, we recommend updating the configuration to enable type-aware lint rules:

```js
export default defineConfig([
  globalIgnores(['dist']),
  {
    files: ['**/*.{ts,tsx}'],
    extends: [
      // Other configs...

      // Remove tseslint.configs.recommended and replace with this
      tseslint.configs.recommendedTypeChecked,
      // Alternatively, use this for stricter rules
      tseslint.configs.strictTypeChecked,
      // Optionally, add this for stylistic rules
      tseslint.configs.stylisticTypeChecked,

      // Other configs...
    ],
    languageOptions: {
      parserOptions: {
        project: ['./tsconfig.node.json', './tsconfig.app.json'],
        tsconfigRootDir: import.meta.dirname,
      },
      // other options...
    },
  },
])
```

You can also install [eslint-plugin-react-x](https://github.com/Rel1cx/eslint-react/tree/main/packages/plugins/eslint-plugin-react-x) and [eslint-plugin-react-dom](https://github.com/Rel1cx/eslint-react/tree/main/packages/plugins/eslint-plugin-react-dom) for React-specific lint rules:

```js
// eslint.config.js
import reactX from 'eslint-plugin-react-x'
import reactDom from 'eslint-plugin-react-dom'

export default defineConfig([
  globalIgnores(['dist']),
  {
    files: ['**/*.{ts,tsx}'],
    extends: [
      // Other configs...
      // Enable lint rules for React
      reactX.configs['recommended-typescript'],
      // Enable lint rules for React DOM
      reactDom.configs.recommended,
    ],
    languageOptions: {
      parserOptions: {
        project: ['./tsconfig.node.json', './tsconfig.app.json'],
        tsconfigRootDir: import.meta.dirname,
      },
      // other options...
    },
  },
])
```
