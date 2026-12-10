<div align="center">

# 🌸 Agenda Atendimentos API ✨

**Organização, leveza e precisão para a rotina de profissionais autônomas.**

![.NET](https://img.shields.io/badge/.NET-10.0-F48FB1?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-10.0-CE93D8?style=for-the-badge&logo=databricks&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-Database-F8BBD0?style=for-the-badge&logo=sqlite&logoColor=4A148C)
![JWT](https://img.shields.io/badge/Auth-JWT_Bearer-BA68C8?style=for-the-badge&logo=jsonwebtokens&logoColor=white)
![Swagger](https://img.shields.io/badge/Docs-Swagger_UI-F06292?style=for-the-badge&logo=swagger&logoColor=white)

*API REST desenvolvida em **.NET 10** com **Entity Framework Core** e **SQLite** para gerenciamento de profissionais, clientes, serviços, expedientes e agendamentos com hora marcada.*

[💭 Visão do Produto](#-para-pensar-antes-de-começar) •
[🎯 Problema & MVP](#-problema-público-mvp-e-escopo-futuro) •
[🎀 Modelo de Dados](#-modelo-de-dados-e-relacionamentos) •
[🚀 Como Executar](#-como-executar-localmente)

</div>

---

## 💭 Para pensar antes de começar

> *"Organizar a rotina de atendimentos de profissionais autônomas em um só lugar, evitando conflitos de horário. Permitir que cada profissional cadastre seus serviços, clientes e expedientes de forma simples e segura. Garantir agilidade no agendamento e rastreabilidade dos atendimentos realizados."*

- 👩‍💼 **Quem é a profissional:** Profissional autônoma ou prestadora de serviços individuais (como estética, saúde, consultoria ou beleza) que realiza atendimentos com hora marcada e precisa organizar sua rotina sem depender de anotações manuais ou mensagens soltas.
- 📓 **Qual é o problema:** O controle manual de horários (em cadernos, planilhas ou conversas informais) gera conflitos de agenda, esquecimentos, falta de clareza sobre os dias e horários disponíveis e perda de histórico dos clientes e serviços realizados.

---

## 🎯 Problema, Público, MVP e Escopo Futuro

### 🌷 O Problema & Público-alvo
* **Problema:** Profissionais que trabalham com hora marcada enfrentam dificuldades para conciliar o cadastro de clientes, o catálogo de serviços, a definição dos dias/horários de trabalho e a marcação de atendimentos sem sobreposição de horários ou perda de dados.
* **Público-alvo:** Profissionais autônomas e pequenas prestadoras de serviço que gerenciam a própria agenda de atendimentos e precisam de uma ferramenta direta para controlar horários e clientes.

### ✨ Escopo do MVP vs. Evoluções Futuras

| 💖 Escopo do MVP (Entregue) | 🌸 Fora do MVP (Evoluções Futuras) |
| :--- | :--- |
| **Autenticação e isolamento:** cadastro e login com **JWT**, garantindo que cada profissional acesse apenas seus próprios dados. | **Cálculo automático de slots livres:** cruzar em tempo real expediente, duração do serviço e horários já ocupados. |
| **Gestão de Clientes:** cadastro, consulta, atualização e remoção (com proteção contra exclusão se houver agendamentos). | **Bloqueio de pausas e folgas:** regras de exceção para almoço, feriados e folgas pontuais. |
| **Gestão de Serviços:** catálogo completo com nome, duração em minutos e valor. | **Notificações automáticas:** envio de lembretes por e-mail ou WhatsApp. |
| **Gestão de Expediente:** definição dos dias da semana e intervalos de início e fim de atendimento. | **Agendamento público:** link externo para o próprio cliente solicitar horário. |
| **Gestão de Agendamentos:** criação, listagem, mudança de status e cancelamento com validação de conflito e horário de expediente. | **Relatórios avançados:** gráficos comparativos de recorrência e ticket médio. |

---

## 🎀 Modelo de Dados e Relacionamentos

<div align="center">

![Diagrama Entidade-Relacionamento](docs/diagrama-er.png)

</div>


## Como Executar Localmente



### Pré-requisitos

**.NET 10 SDK** instalado (`dotnet --version` deve retornar `10.x`).
**EF Core CLI** (`dotnet ef`), caso queira rodar comandos de migration diretamente pelo terminal:
```bash

dotnet tool install --global dotnet-ef

```

### Clonar o repositório e entrar na pasta do projeto

```bash

git clone https://github.com/squad-sonia-guimaraes/agenda-atendimentos-api

cd agenda-atendimentos-api/AgendaAtendimentos

```

### Configurar as variáveis / User Secrets (JWT e Banco de Dados)

```bash

dotnet user-secrets init

dotnet user-secrets set "Jwt:Key" "chave-super-secreta-com-pelo-menos-32-caracteres-aqui"

dotnet user-secrets set "Jwt:Issuer" "AgendaAtendimentos"

dotnet user-secrets set "Jwt:Audience" "AgendaAtendimentosClient"

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Data Source=agenda_atendimento.db"

````


O navegador só deixa o front chamar a API se o endereço do front estiver na lista `Cors:OrigensPermitidas`.

- **Desenvolvimento:** o `appsettings.Development.json` já libera `http://localhost:5173` (Vite), `http://localhost:3000` (React/Next) e `http://localhost:4200` (Angular). Para descobrir o endereço do seu front, rode o front e veja a linha `Local: http://localhost:XXXX` no terminal.
- **Produção:** informe o endereço do front publicado por variável de ambiente (sem `/` no final):

```bash
Cors__OrigensPermitidas__0=https://endereco-do-front.com
```

- **HTTP x HTTPS:** o front chama `http://localhost:5216`. Em `Development` a API não redireciona para HTTPS, então os perfis `http` e `https` funcionam. Em produção o redirecionamento continua ligado; por isso o front publicado deve chamar a API direto pelo endereço `https://`.
- **`localhost` x `127.0.0.1`:** o navegador trata os dois como endereços diferentes. Abra o front pelo mesmo endereço que está na lista (ex.: `http://localhost:4200`).

  ```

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
