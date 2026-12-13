<div align="center">

# 🌸 Agenda Atendimentos API ✨

**Organização, leveza e precisão para a rotina de profissionais autônomas.**

![.NET](https://img.shields.io/badge/.NET-10.0-F48FB1?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-10.0-CE93D8?style=for-the-badge&logo=databricks&logoColor=white)
![Angular](https://img.shields.io/badge/Angular-22-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-Local-F8BBD0?style=for-the-badge&logo=sqlite&logoColor=4A148C)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Produção-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT_Bearer-BA68C8?style=for-the-badge&logo=jsonwebtokens&logoColor=white)
![Swagger](https://img.shields.io/badge/Docs-Swagger_UI-F06292?style=for-the-badge&logo=swagger&logoColor=white)

_Aplicação com API REST em **.NET 10**, interface em **Angular 22** e **Entity Framework Core**. Usa SQLite no desenvolvimento local e PostgreSQL no ambiente publicado._

[🔗 Links](#-links-do-projeto) •
[💭 Visão do Produto](#-para-pensar-antes-de-começar) •
[🎯 Problema & MVP](#-problema-público-mvp-e-extras) •
[🧭 Decisões](#-decisões-da-equipe) •
[🎀 Modelo de Dados](#-modelo-de-dados-e-relacionamentos) •
[🗺️ Rotas](#️-rotas-da-api) •
[🚀 Como Executar](#-como-executar-localmente)

</div>

---

## 🔗 Links do projeto

| | Link |
| :-- | :-- |
| 📘 **API publicada (Swagger)** | https://agenda-atendimentos-api.onrender.com |
| 💗 **Health check da API** | https://agenda-atendimentos-api.onrender.com/health |
| 💻 **Front publicado** | https://agenda-atendimentos-api-nine.vercel.app |

---

## 💭 Para pensar antes de começar

> _"A profissional é uma autônoma da área de beleza e bem-estar, como uma manicure ou designer de sobrancelhas, que atende com hora marcada e organiza tudo sozinha. Hoje a agenda fica espalhada entre mensagens e anotações, o que gera horários marcados em dobro, faltas sem registro e um fim de mês sem saber quanto faturou. Uma agenda única, que recusa conflitos e soma o que foi concluído, devolve tempo e clareza para o negócio dela."_

- 👩‍💼 **Quem é a profissional e quantos atendimentos faz:** uma manicure ou designer de sobrancelhas que trabalha sozinha, com cerca de **30 atendimentos por semana**, de 45 a 90 minutos cada.
- 📓 **Como marca hoje e qual erro mais atrapalha:** pelo WhatsApp e por anotações no celular ou num caderno. O erro que mais atrapalha é a **dupla marcação**: dois clientes combinados para o mesmo horário, descoberto só no dia.
- 📅 **O que ela quer ver primeiro:** **o dia de hoje**, com os atendimentos em ordem de horário. Por isso a tela inicial do front é a Agenda do Dia.
- 🕐 **Horários livres ou lista de marcados:** no MVP, a agenda mostra a **lista dos atendimentos marcados** e recusa conflitos automaticamente.

---

## 🎯 Problema, Público, MVP e Extras

### 🌷 O Problema & Público-alvo

- **Problema:** profissionais que trabalham com hora marcada enfrentam três dores: **horários perdidos** (não sabem rápido o que está ocupado), **dupla marcação** (dois atendimentos no mesmo horário) e **faturamento invisível** (o mês fecha sem uma conta clara do que foi concluído).
- **Público-alvo:** salões, consultórios e estúdios de profissionais autônomas, como manicures, personal trainers, nutricionistas e cabeleireiras, que gerenciam a própria agenda.

### ✨ MVP entregue

| 💖 Funcionalidade | O que faz |
| :-- | :-- |
| **Cadastro e login** | Conta com nome, e-mail único e senha (mínimo 8 caracteres, guardada só como hash). Login devolve um token **JWT**. |
| **Expediente** | Dias da semana e horários de início e fim de trabalho. Pode ser alterado ou removido. |
| **Clientes** | Cadastro, listagem, alteração e exclusão (lógica; ver [decisões](#-decisões-da-equipe)). |
| **Serviços** | Nome, duração (mínimo 5 minutos, em intervalos de 5) e preço não negativo. |
| **Agendamento** | Calcula o horário de fim, verifica se cabe no expediente e recusa sobreposição com outros atendimentos. |
| **Status do agendamento** | Agendado → Concluído, Cancelado ou Faltou. Status finais não mudam mais. |
| **Agenda do dia** | Atendimentos de uma data, em ordem de horário, com cliente, serviço, início, fim e status. |
| **Faturamento do mês** | Soma e quantidade dos atendimentos concluídos no mês. |

Cada profissional vê **apenas os próprios dados**: clientes, serviços, expedientes e agendamentos de outra profissional não aparecem para ela.

### 🎁 Extras entregues (além do MVP)

- **Front-end em Angular 22**, publicado na Vercel, consumindo a API publicada.
- **Exclusão lógica** de clientes e serviços, preservando o histórico e o faturamento.
- **Bloqueio de agendamento no passado**, usando o fuso de Brasília (`America/Sao_Paulo`).
- **Proteção do expediente:** não é possível alterar ou remover um dia que tenha agendamentos futuros afetados (409).
- **Bloqueio de duplicidade** de clientes (mesmo nome e telefone) e serviços (mesmo nome, duração e preço).
- **CI no GitHub Actions:** testes da API (incluindo integração com PostgreSQL), testes e build do Angular, e verificação de vulnerabilidades do NuGet e do npm.
- **Deploy contínuo:** o Render publica a API automaticamente depois que o CI passa na `main`.

### 🌸 Fora do MVP (evoluções futuras)

- **Horários livres:** listar, de 30 em 30 minutos, os horários de uma data em que cabe um serviço. Ficou fora por ser a parte mais trabalhosa; o MVP já resolve o problema de ponta a ponta com a recusa de conflitos.
- **Bloqueio de pausas e folgas:** almoço, feriados e folgas pontuais.
- **Cancelamento com antecedência mínima.**
- **Notificações automáticas** por e-mail ou WhatsApp.
- **Agendamento público:** link para o próprio cliente solicitar horário.

---

## 🧭 Decisões da equipe

Escolhas que diferem do enunciado ou do exemplo da aula prática, e por quê:

| Decisão | Motivo |
| :-- | :-- |
| **Autenticação com JWT implementado na própria API** (hash de senha com BCrypt, e-mail único, token com expiração de 60 minutos), em vez do ASP.NET Identity. | Controle total das regras pedidas no enunciado (mensagem genérica no login, senha mínima, modelo `Profissional`). |
| **SQLite no desenvolvimento e nos testes, PostgreSQL (Neon) em produção**, escolhido pela configuração `DatabaseProvider`. | SQLite roda sem instalar nada; o disco do Render não é persistente, então a produção usa um banco gerenciado. **O uso de PostgreSQL foi aprovado pela professora.** O custo é manter migrations para os dois bancos (`Migrations/` e `MigrationsPostgreSql/`). |
| **Telefone salvo só com dígitos** (10 ou 11), em vez de "como informado". | Padroniza os dados e permite detectar clientes duplicados mesmo com máscaras diferentes, como `(11) 98888-7777` e `11988887777`. |
| **Exclusão lógica**, bloqueada apenas quando há agendamentos **pendentes** (status Agendado). | O enunciado proíbe excluir cliente ou serviço com agendamentos. Com a exclusão lógica, o registro some das listas, mas continua no banco: o histórico e o faturamento ficam preservados. Agendamentos pendentes ainda bloqueiam a exclusão. |
| **Não é possível agendar no passado**, e **Concluído/Faltou só depois do horário de início.** | Evita registros inconsistentes, como concluir um atendimento que ainda não aconteceu. |
| **O cadastro já devolve o token.** | A profissional entra direto na agenda depois de criar a conta, sem precisar fazer login de novo. |
| **`/health` é público.** | Usado pelo Render para saber se a API está no ar. Não retorna nenhum dado, só `Healthy`. |

---

## 🎀 Modelo de Dados e Relacionamentos

<div align="center">

![Diagrama Entidade-Relacionamento](docs/diagrama-er.png)

</div>

- **1:N:** cada profissional tem muitos clientes, serviços, expedientes e agendamentos. É isso que isola os dados de cada uma.
- **N:N com dados próprios:** **Agendamentos** é a tabela intermediária entre **Clientes** e **Serviços**. Um cliente pode fazer vários serviços, e um serviço pode ser feito por vários clientes. Cada agendamento guarda dados próprios: horário de início e fim, valor cobrado e status.
- **Regras guardadas no agendamento:** o `HorarioFim` é calculado na criação e não muda se a duração do serviço mudar depois; o `ValorAtendimento` é uma cópia do preço do serviço naquele momento, então reajustes não alteram atendimentos antigos.

---

## 🗺️ Rotas da API

Todas as rotas exigem token (`Authorization: Bearer <token>`), exceto cadastro, login e `/health`. Sem token, ou com token inválido, a resposta é **401**.

| Método | Rota | Descrição |
| :-- | :-- | :-- |
| `POST` | `/api/auth/cadastro` | Cria a conta da profissional e devolve o token |
| `POST` | `/api/auth/login` | Autentica e devolve o token |
| `GET` `POST` | `/api/expedientes` | Lista ou cadastra dias de expediente |
| `PUT` `DELETE` | `/api/expedientes/{id}` | Altera ou remove um dia de expediente |
| `GET` `POST` | `/api/clientes` | Lista ou cadastra clientes |
| `GET` `PUT` `DELETE` | `/api/clientes/{id}` | Busca, altera ou exclui um cliente |
| `GET` `POST` | `/api/servicos` | Lista ou cadastra serviços |
| `GET` `PUT` `DELETE` | `/api/servicos/{id}` | Busca, altera ou exclui um serviço |
| `POST` | `/api/agendamentos` | Marca um atendimento |
| `GET` | `/api/agendamentos?data=AAAA-MM-DD` | Agenda do dia, em ordem de horário |
| `GET` | `/api/agendamentos/{id}` | Busca um agendamento |
| `PUT` | `/api/agendamentos/{id}/status` | Altera o status do agendamento |
| `GET` | `/api/faturamento/mensal?mes=M&ano=AAAA` | Faturamento do mês |
| `GET` | `/health` | Verifica se a API está no ar (público) |

Datas e horários seguem o **ISO 8601**, sem fuso: `2026-11-03T10:00:00`.

---

## 🚀 Como Executar Localmente

### ✨ Pré-requisitos

- 🟣 **.NET 10 SDK**. O `global.json` solicita o SDK `10.0.100` e permite uma versão posterior da mesma linha de recursos.
- 🟢 **Node.js 24.21.0** e **npm 11.21.3**, só para o front.
- 🛠️ **EF Core CLI** (`dotnet-ef`), só se for **criar** novas migrations:

```bash
dotnet tool install --global dotnet-ef --version 10.0.15
```

### 💻 1. Clonar o repositório

```bash
git clone https://github.com/squad-sonia-guimaraes/agenda-atendimentos-api
cd agenda-atendimentos-api
```

### 🔐 2. Configurar a chave JWT

A chave que assina o token não fica no repositório. Configure com User Secrets (uma única vez):

```bash
dotnet user-secrets init --project AgendaAtendimentos
dotnet user-secrets set "Jwt:Key" "chave-local-com-pelo-menos-32-caracteres" --project AgendaAtendimentos
```

### ▶️ 3. Rodar a API

```bash
dotnet run --project AgendaAtendimentos
```

- Na primeira execução, a API **cria o banco SQLite** (`AgendaAtendimentos/agenda_atendimentos.db`) e aplica as migrations automaticamente.
- O **Swagger** abre na raiz: http://localhost:5216
- Para usar as rotas protegidas: faça o cadastro em `POST /api/auth/cadastro`, copie o `token` da resposta e cole no botão **Authorize**.

### 🧪 4. Rodar os testes

```bash
dotnet test
```

Os testes usam banco em memória e **não dependem do banco publicado**. O teste de integração com PostgreSQL aparece como **ignorado** localmente, porque só roda quando existe um PostgreSQL configurado (no CI, ele roda com um PostgreSQL temporário).

### 💻 5. Rodar o front Angular (opcional)

Em outro terminal, com a API rodando:

```bash
cd front/agenda-atendimentos
npm ci
npm start
```

O front abre em http://localhost:4200 e chama a API local em `http://localhost:5216`.

### 🛠️ Criar uma nova migration

Toda mudança no modelo precisa de **duas** migrations, uma para cada banco. Rode de dentro da pasta da API:

```bash
cd AgendaAtendimentos

# SQLite
dotnet ef migrations add NomeDaMudanca --context AppDbContext --output-dir Migrations

# PostgreSQL (precisa de uma connection string PostgreSQL)
ConnectionStrings__DefaultConnection="Host=...;Database=...;Username=...;Password=..." \
dotnet ef migrations add NomeDaMudancaPostgreSql --context AppDbContextPostgreSql --output-dir MigrationsPostgreSql
```

---

## 🌐 Publicação

| Parte | Plataforma | Observações |
| :-- | :-- | :-- |
| **API** | Render (Web Service com Docker) | Construída a partir do `Dockerfile` na raiz. Publica automaticamente depois que o CI passa na `main`. As migrations são aplicadas ao iniciar. |
| **Banco** | Neon (PostgreSQL) | Mesma região da API (US East). |
| **Front** | Vercel | Pasta `front/agenda-atendimentos`. |

**Variáveis de ambiente no Render** (os valores ficam só no Render, nunca no repositório):

| Variável | Valor |
| :-- | :-- |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `DatabaseProvider` | `PostgreSQL` |
| `ConnectionStrings__DefaultConnection` | connection string do Neon no formato `Host=...;Port=5432;Database=...;Username=...;Password=...;SSL Mode=Require` |
| `Jwt__Key` | chave aleatória com pelo menos 32 caracteres |
| `Cors__OrigensPermitidas__0` | URL do front publicado, com `https://` e sem `/` no final |

---

## 🧪 Testes e CI

- **Testes unitários** das regras de negócio: conflito de horário, cálculo do horário de fim, faturamento, transições de status, expediente, serviços e autenticação.
- **Testes de integração** dos endpoints principais, verificando código de resposta e formato dos dados.
- **Workflows em `.github/workflows`:** testes da API, teste de integração com PostgreSQL, testes e build de produção do Angular, e verificação de vulnerabilidades do NuGet e do npm. Rodam em todo Pull Request e em todo push na `main`.

---

## 💖 Agradecimentos

Um agradecimento muito especial a todas as pessoas que fizeram parte dessa jornada e tornaram este projeto possível! 🌸✨

### 🌷 Squad & Contribuidoras

Obrigada às meninas do squad pela parceria, troca de ideias, revisões de código, organização e dedicação em cada etapa do desenvolvimento:

<div align="center">
  <table>
    <tr>
      <td align="center" width="140">
        <a href="https://github.com/rcarnevali">
          <img src="https://github.com/rcarnevali.png?size=120" width="76px" alt="Rafaella" /><br />
          <sub><b>✨ Rafaella</b></sub>
        </a><br />
        <a href="https://github.com/rcarnevali">
          <img src="https://img.shields.io/badge/@rcarnevali-F8BBD0?style=flat-square" alt="@rcarnevali" />
        </a>
      </td>
      <td align="center" width="140">
        <a href="https://github.com/MaaLuu21">
          <img src="https://github.com/MaaLuu21.png?size=120" width="76px" alt="Maria Luiza" /><br />
          <sub><b>🌸 Maria Luiza</b></sub>
        </a><br />
        <a href="https://github.com/MaaLuu21">
          <img src="https://img.shields.io/badge/@MaaLuu21-F48FB1?style=flat-square" alt="@MaaLuu21" />
        </a>
      </td>
      <td align="center" width="140">
        <a href="https://github.com/laucraveiro">
          <img src="https://github.com/laucraveiro.png?size=120" width="76px" alt="Laura" /><br />
          <sub><b>🌷 Laura</b></sub>
        </a><br />
        <a href="https://github.com/laucraveiro">
          <img src="https://img.shields.io/badge/@laucraveiro-E1BEE7?style=flat-square" alt="@laucraveiro" />
        </a>
      </td>
      <td align="center" width="140">
        <a href="https://github.com/elis-brasil">
          <img src="https://github.com/elis-brasil.png?size=120" width="76px" alt="Elis" /><br />
          <sub><b>💖 Elis</b></sub>
        </a><br />
        <a href="https://github.com/elis-brasil">
          <img src="https://img.shields.io/badge/@elis--brasil-F8BBD0?style=flat-square" alt="@elis-brasil" />
        </a>
      </td>
      <td align="center" width="140">
        <a href="https://github.com/adrienne1b">
          <img src="https://github.com/adrienne1b.png?size=120" width="76px" alt="Adrienne" /><br />
          <sub><b>🦋 Adrienne</b></sub>
        </a><br />
        <a href="https://github.com/adrienne1b">
          <img src="https://img.shields.io/badge/@adrienne1b-CE93D8?style=flat-square" alt="@adrienne1b" />
        </a>
      </td>
    </tr>
  </table>
</div>

### 💜 WoMakersCode

Agradecemos à **WoMakersCode** pela idealização e realização do bootcamp, pelo acolhimento, pela comunidade inspiradora e por impulsionar mulheres na tecnologia com tanta oportunidade de aprendizado prático em **.NET**, arquitetura, boas práticas e trabalho em equipe.🦋✨

---

<div align="center">

![Feito com Amor](https://img.shields.io/badge/Feito%20com-%F0%9F%92%96-F8BBD0?style=for-the-badge)
![Café](https://img.shields.io/badge/Movido%20a-%E2%98%95-E1BEE7?style=for-the-badge)
![.NET 10](https://img.shields.io/badge/.NET-10-F48FB1?style=for-the-badge&logo=dotnet&logoColor=white)

<br />

**Squad Sonia Guimarães**

</div>