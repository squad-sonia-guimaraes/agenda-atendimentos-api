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

[💭 Visão do Produto](#-para-pensar-antes-de-começar) •
[🎯 Problema & MVP](#-problema-público-mvp-e-escopo-futuro) •
[🎀 Modelo de Dados](#-modelo-de-dados-e-relacionamentos) •
[🚀 Como Executar](#-como-executar-localmente)

</div>

---

## 💭 Para pensar antes de começar

> _"Organizar a rotina de atendimentos de profissionais autônomas em um só lugar, evitando conflitos de horário. Permitir que cada profissional cadastre seus serviços, clientes e expedientes de forma simples e segura. Garantir agilidade no agendamento e rastreabilidade dos atendimentos realizados."_

- 👩‍💼 **Quem é a profissional:** Profissional autônoma ou prestadora de serviços individuais (como estética, saúde, consultoria ou beleza) que realiza atendimentos com hora marcada e precisa organizar sua rotina sem depender de anotações manuais ou mensagens soltas.
- 📓 **Qual é o problema:** O controle manual de horários (em cadernos, planilhas ou conversas informais) gera conflitos de agenda, esquecimentos, falta de clareza sobre os dias e horários disponíveis e perda de histórico dos clientes e serviços realizados.

---

## 🎯 Problema, Público, MVP e Escopo Futuro

### 🌷 O Problema & Público-alvo

- **Problema:** Profissionais que trabalham com hora marcada enfrentam dificuldades para conciliar o cadastro de clientes, o catálogo de serviços, a definição dos dias/horários de trabalho e a marcação de atendimentos sem sobreposição de horários ou perda de dados.
- **Público-alvo:** Profissionais autônomas e pequenas prestadoras de serviço que gerenciam a própria agenda de atendimentos e precisam de uma ferramenta direta para controlar horários e clientes.

### ✨ Escopo do MVP vs. Evoluções Futuras

| 💖 Escopo do MVP (Entregue)                                                                                                        | 🌸 Fora do MVP (Evoluções Futuras)                                                                                  |
| :--------------------------------------------------------------------------------------------------------------------------------- | :------------------------------------------------------------------------------------------------------------------ |
| **Autenticação e isolamento:** cadastro e login com **JWT**, garantindo que cada profissional acesse apenas seus próprios dados.   | **Cálculo automático de slots livres:** cruzar em tempo real expediente, duração do serviço e horários já ocupados. |
| **Gestão de Clientes:** cadastro, consulta, atualização e remoção (com proteção contra exclusão se houver agendamentos).           | **Bloqueio de pausas e folgas:** regras de exceção para almoço, feriados e folgas pontuais.                         |
| **Gestão de Serviços:** catálogo completo com nome, duração em minutos e valor.                                                    | **Notificações automáticas:** envio de lembretes por e-mail ou WhatsApp.                                            |
| **Gestão de Expediente:** definição dos dias da semana e intervalos de início e fim de atendimento.                                | **Agendamento público:** link externo para o próprio cliente solicitar horário.                                     |
| **Gestão de Agendamentos:** criação, listagem, mudança de status e cancelamento com validação de conflito e horário de expediente. | **Relatórios avançados:** gráficos comparativos de recorrência e ticket médio.                                      |
| **Faturamento mensal:** consulta do total e da quantidade de atendimentos concluídos no mês.                                       |                                                                                                                     |

---

## 🎀 Modelo de Dados e Relacionamentos

<div align="center">

![Diagrama Entidade-Relacionamento](docs/diagrama-er.png)

</div>

## 🚀 Como Executar Localmente

### ✨ Pré-requisitos

- 🟣**.NET 10 SDK**. O `global.json` solicita o SDK `10.0.100` e permite uma versão posterior da mesma linha de recursos.
- 🟢**Node.js 24.21.0** e **npm 11.21.3** para o front.
- 🛠️**EF Core CLI** (`dotnet-ef`), somente se for executar comandos de migration:

```bash
dotnet tool install --global dotnet-ef --version 10.0.15
```

### 💻 Clonar o repositório

```bash
git clone https://github.com/squad-sonia-guimaraes/agenda-atendimentos-api
cd agenda-atendimentos-api
```

### 💻 Configurar a API

Por padrão, a API usa **SQLite** localmente. Configure a chave JWT com User Secrets antes de iniciar:

```bash
dotnet user-secrets init --project AgendaAtendimentos
dotnet user-secrets set "Jwt:Key" "chave-local-com-pelo-menos-32-caracteres" --project AgendaAtendimentos
```

O `appsettings.json` já configura a conexão SQLite local. Para iniciar a API:

```bash
dotnet run --project AgendaAtendimentos
```

A documentação Swagger fica disponível na raiz do endereço informado pela aplicação. O front local está configurado para chamar `http://localhost:5216`.

### 💻 Executar o front Angular

Em outro terminal:

```bash
cd front/agenda-atendimentos
npm ci
npm start
```

O ambiente de desenvolvimento já permite as origens locais `http://localhost:5173`, `http://localhost:3000` e `http://localhost:4200`. O endereço de origem precisa corresponder exatamente ao usado para abrir o front.

### 🌐 Banco de dados e publicação

- **Desenvolvimento local:** SQLite, configurado em `AgendaAtendimentos/appsettings.json`.
- **Render:** a API publicada em `https://agenda-atendimentos-api.onrender.com` usa PostgreSQL. O ambiente seleciona esse provedor por `DatabaseProvider=PostgreSQL` e precisa das variáveis `ConnectionStrings__DefaultConnection` e `Jwt__Key`. As migrations são aplicadas automaticamente ao iniciar em produção.
- **CORS em produção:** o front publicado em `https://agenda-atendimentos-api-nine.vercel.app` está na lista `Cors:OrigensPermitidas`. Se a origem mudar, atualize essa configuração ou use `Cors__OrigensPermitidas__0` com a URL completa, incluindo `https://` e sem `/` no final. Variáveis com sufixos `__1`, `__2` podem acrescentar outras origens.
- **HTTPS:** em produção, a API redireciona para HTTPS; o front publicado deve usar a URL HTTPS da API.

### 🧪 Testes e CI

Os workflows em `.github/workflows` validam a API, o front e as dependências. A CI executa testes da API, testes de integração com PostgreSQL, testes e build de produção do Angular, além das verificações de vulnerabilidade do NuGet e do npm.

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
