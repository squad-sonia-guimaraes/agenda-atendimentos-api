# Agenda Atendimentos API

API REST desenvolvida em **.NET 10** com **Entity Framework Core** e **SQLite** para o gerenciamento de profissionais, clientes, serviços, expedientes e agendamentos de atendimentos.

---

## Para pensar antes de começar

- **Quem é a profissional:** Profissional autônoma ou prestadora de serviços individuais (como estética, saúde, consultoria ou beleza) que realiza atendimentos com hora marcada e precisa organizar sua rotina sem depender de anotações manuais ou mensagens soltas.
- **Qual é o problema:** O controle manual de horários (em cadernos, planilhas ou conversas informais) gera conflitos de agenda, esquecimentos, falta de clareza sobre os dias e horários disponíveis e perda de histórico dos clientes e serviços realizados.
- **Frase-guia:** Organizar a rotina de atendimentos de profissionais autônomas em um só lugar, evitando conflitos de horário. Permitir que cada profissional cadastre seus serviços, clientes e expedientes de forma simples e segura. Garantir agilidade no agendamento e rastreabilidade dos atendimentos realizados.

---

## Problema, Público, MVP e Escopo Futuro

### Problema
Profissionais que trabalham com hora marcada enfrentam dificuldades para conciliar o cadastro de clientes, o catálogo de serviços, a definição dos dias/horários de trabalho e a marcação de atendimentos sem sobreposição de horários ou perda de dados.

### Público-alvo
Profissionais autônomas e pequenas prestadoras de serviço que gerenciam a própria agenda de atendimentos e precisam de uma ferramenta direta para controlar horários e clientes.

### Escopo do MVP
O Produto Mínimo Viável (MVP) concentra as funcionalidades essenciais para operar uma agenda funcional e segura:
- **Autenticação e isolamento:** cadastro e login de profissionais com autenticação via JWT, garantindo que cada profissional acesse e gerencie apenas seus próprios dados.
- **Gestão de Clientes:** cadastro, consulta, atualização e remoção de clientes da profissional.
- **Gestão de Serviços:** cadastro e manutenção dos serviços oferecidos (nome, duração, valor/descrição).
- **Gestão de Expediente:** definição dos dias da semana e intervalos de início e fim em que a profissional atende.
- **Gestão de Agendamentos:** criação, listagem, atualização de status e cancelamento/remoção de agendamentos vinculando cliente, profissional e serviço, com validação de horário.

### Fora do MVP (Extras / Evoluções Futuras)
Funcionalidades que agregam valor, mas foram deixadas fora do MVP para priorizar a entrega do fluxo principal com qualidade dentro do prazo:
- **Cálculo automático de horários livres (slots disponíveis):** exige cruzar em tempo real o expediente da profissional, a duração de cada serviço e os agendamentos já marcados.
- **Bloqueio de horários de almoço, pausas e folgas pontuais/feriados:** aumenta a complexidade das regras de exceção de calendário além do expediente semanal padrão.
- **Notificações e lembretes automáticos (e-mail/WhatsApp):** depende de integração com serviços externos de mensageria.
- **Agendamento público pelo próprio cliente:** requer fluxo separado de visualização sem autenticação completa da profissional.

---

## Modelo de Dados e Relacionamentos

### Visão Geral dos Relacionamentos
- **Profissional (1) ── (N) Expediente:** uma profissional possui vários registros de expediente (um por dia da semana em que atende); cada expediente pertence a uma única profissional.
- **Profissional (1) ── (N) Cliente:** uma profissional gerencia vários clientes.
- **Profissional (1) ── (N) Servico:** uma profissional oferece vários serviços.
- **Profissional (1) ── (N) Agendamento:** uma profissional realiza vários agendamentos.
- **Cliente (N) ── (N) Servico (via `Agendamento`):** um cliente pode contratar vários serviços ao longo do tempo e um serviço pode ser agendado por vários clientes. A entidade **`Agendamento`** atua como **tabela intermediária com dados próprios** (data/hora do atendimento, status do agendamento, observações e vínculo com a profissional).

### Diagrama Entidade-Relacionamento (Mermaid)

```mermaid
erDiagram
    PROFISSIONAL ||--o{ EXPEDIENTE : "define"
    PROFISSIONAL ||--o{ CLIENTE : "gerencia"
    PROFISSIONAL ||--o{ SERVICO : "oferece"
    PROFISSIONAL ||--o{ AGENDAMENTO : "realiza"
    CLIENTE ||--o{ AGENDAMENTO : "participa"
    SERVICO ||--o{ AGENDAMENTO : "compõe"

    PROFISSIONAL {
        int Id PK
        string Nome
        string Email
        string SenhaHash
    }

    EXPEDIENTE {
        int Id PK
        int ProfissionalId FK
        int DiaSemana
        time HoraInicio
        time HoraFim
    }

    CLIENTE {
        int Id PK
        int ProfissionalId FK
        string Nome
        string Telefone
        string Email
    }

    SERVICO {
        int Id PK
        int ProfissionalId FK
        string Nome
        decimal Preco
        int DuracaoMinutos
    }

    AGENDAMENTO {
        int Id PK
        int ProfissionalId FK
        int ClienteId FK
        int ServicoId FK
        datetime DataHora
        string Status
        string Observacoes
    }