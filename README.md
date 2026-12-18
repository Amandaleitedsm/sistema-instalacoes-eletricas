# ⚡ Sistema de Gestão — Instalações Elétricas

Aplicação full-stack para gestão de orçamentos, clientes, visitas técnicas, catálogos de materiais/serviços e faturamento de serviços elétricos residenciais e comerciais.

<p align="left">
  <img src="https://img.shields.io/badge/.NET-ASP.NET%20Core-512BD4?style=flat-square&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/Angular-TypeScript-DD0031?style=flat-square&logo=angular&logoColor=white" />
  <img src="https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white" />
  <img src="https://img.shields.io/badge/Auth-JWT-000000?style=flat-square&logo=jsonwebtokens&logoColor=white" />
</p>

---

## ✨ Funcionalidades

- **Autenticação & Controle de Acesso:** Login com JWT (`AuthController` / `TokenService`), interceptor HTTP no frontend e gestão de usuários com perfis (`RoleEnum`).
- **Clientes & Endereços:** Cadastro completo de clientes, origem de contato e múltiplos endereços de atendimento.
- **Orçamentos:** Criação e acompanhamento de orçamentos com vínculo de serviços, materiais, custos adicionais, nível de dificuldade e regras de deslocamento (`BudgetCalculator`).
- **Catálogos:** Gestão de categorias, materiais (com upload de imagens) e serviços.
- **Agenda de Visitas:** Agendamento e acompanhamento das próximas visitas técnicas.
- **Faturamento & Parcelas:** Controle financeiro vinculado aos orçamentos, status de pagamento e parcelamento.
- **Dashboard:** Visão consolidada com cards de indicadores, últimos orçamentos e próximas visitas.

---

## 🏗️ Arquitetura do Projeto

O repositório é organizado em dois módulos principais:

```text
sistema-instalacoes-eletricas/
├── IE-back/                     # API REST em ASP.NET Core (arquitetura em camadas)
│   ├── API/                     # Controllers, Program.cs, appsettings.json e uploads
│   ├── Application/             # DTOs (Create/Update/Response), Interfaces, Services e Utils
│   ├── Domain/                  # Entidades de domínio e Enums
│   └── Infrastructure/          # AppDbContext, Migrations (EF Core), Repositories e Security (JWT)
└── IE-front/                    # SPA em Angular
    └── src/app/
        ├── components/          # Dashboard (cards, header, próximas visitas, últimos orçamentos) e sidebar
        ├── core/                # Auth interceptor e services HTTP
        ├── models/              # Interfaces TypeScript
        ├── pages/               # Login e Dashboard
        └── shared/              # Pipes (currency, date, profile) e enums
```

---

## 🛠️ Tecnologias Utilizadas

**Backend (`IE-back`)**
- C# / ASP.NET Core Web API
- Entity Framework Core + SQL Server (LocalDB)
- Autenticação JWT (`TokenService`)
- Arquitetura em camadas (API, Application, Domain, Infrastructure) com padrão Repository & Service

**Frontend (`IE-front`)**
- Angular + TypeScript
- CSS & HTML
- HTTP Interceptor para envio automático do token JWT
- Pipes customizados para formatação de moeda, data e perfil

---

## 🚀 Como Executar Localmente

### Pré-requisitos
- [.NET SDK](https://dotnet.microsoft.com/download)
- [SQL Server / LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb)
- [Node.js](https://nodejs.org/) e Angular CLI

### 1. Clonando o repositório
```bash
git clone [https://github.com/Amandaleitedsm/sistema-instalacoes-eletricas.git](https://github.com/Amandaleitedsm/sistema-instalacoes-eletricas.git)
cd sistema-instalacoes-eletricas
```

### 2. Configurando e rodando o Backend (`IE-back`)
1. Configure a connection string e a chave secreta do JWT (via `appsettings.Development.json` ou *User Secrets*).
2. Aplique as migrations para criar o banco de dados:
   ```bash
   cd IE-back
   dotnet ef database update --project Infrastructure --startup-project API
   ```
3. Inicie a API:
   ```bash
   dotnet run --project API
   ```

### 3. Configurando e rodando o Frontend (`IE-front`)
1. Em outro terminal, instale as dependências:
   ```bash
   cd IE-front
   npm install
   ```
2. Confira a URL base da API em `src/app/environments/environment.ts` e inicie o servidor:
   ```bash
   ng serve
   ```
3. Acesse `http://localhost:4200` no navegador.

---

## 👩‍💻 Autoria

Desenvolvido por **Amanda Machado**  
- GitHub: [@Amandaleitedsm](https://github.com/Amandaleitedsm)
- E-mail: amandaleitedsm@gmail.com
