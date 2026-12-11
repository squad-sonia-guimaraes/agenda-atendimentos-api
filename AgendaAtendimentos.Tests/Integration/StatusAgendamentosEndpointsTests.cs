using System.Net;
using System.Net.Http.Json;
using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.DTOs.Agendamento;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Tests.Infrastructure;

namespace AgendaAtendimentos.Tests.Integration;

public class StatusAgendamentosEndpointsTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    private const string Rota = "/api/agendamentos";

    public StatusAgendamentosEndpointsTests(
        CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private async Task<(HttpClient Client, int AgendamentoId)>
        PrepararAgendamentoAsync(bool agendamentoPassado = false)
    {
        var client = _factory.CreateClient();

        var auth = await _factory.CadastrarEAutenticarAsync(client);

        // Segunda-feira anterior ou posterior ao relógio fixo.
        var horarioInicio = agendamentoPassado
            ? new DateTime(2026, 10, 26, 10, 0, 0)
            : new DateTime(2026, 12, 7, 10, 0, 0);

        var agendamento = new Agendamento
        {
            ProfissionalId = auth.ProfissionalId,
            HorarioInicio = horarioInicio,
            HorarioFim = horarioInicio.AddMinutes(45),
            ValorAtendimento = 80m,
            StatusAgendamento = StatusAgendamento.Agendado
        };

        await _factory.ExecutarComDbAsync(async db =>
        {
            var cliente = new Cliente
            {
                ProfissionalId = auth.ProfissionalId,
                NomeCliente = "Cliente Teste",
                Telefone = "11999990000"
            };

            var servico = new Servico
            {
                ProfissionalId = auth.ProfissionalId,
                NomeServico = "Manicure",
                DuracaoMinutos = 45,
                Preco = 80m
            };

            var expediente = new Expediente
            {
                ProfissionalId = auth.ProfissionalId,
                DiaSemana = DayOfWeek.Monday,
                HoraInicio = new TimeOnly(9, 0),
                HoraFim = new TimeOnly(12, 0)
            };

            db.Clientes.Add(cliente);
            db.Servicos.Add(servico);
            db.Expedientes.Add(expediente);

            await db.SaveChangesAsync();

            agendamento.ClienteId = cliente.ClienteId;
            agendamento.ServicoId = servico.ServicoId;

            db.Agendamentos.Add(agendamento);

            await db.SaveChangesAsync();
        });

        return (client, agendamento.AgendamentoId);
    }

    private static Task<HttpResponseMessage> AtualizarStatusAsync(
        HttpClient client,
        int agendamentoId,
        int novoStatus)
    {
        return client.PutAsJsonAsync(
            $"{Rota}/{agendamentoId}/status",
            new { StatusAgendamento = novoStatus });
    }

    private async Task<HttpResponseMessage> CriarNoMesmoHorarioAsync(
        HttpClient client,
        int agendamentoId)
    {
        int clienteId = 0;
        int servicoId = 0;
        DateTime horarioInicio = default;

        await _factory.ExecutarComDbAsync(async db =>
        {
            var agendamento = await db.Agendamentos
                .FindAsync(agendamentoId);

            Assert.NotNull(agendamento);

            clienteId = agendamento!.ClienteId;
            servicoId = agendamento.ServicoId;
            horarioInicio = agendamento.HorarioInicio;
        });

        return await client.PostAsJsonAsync(Rota, new
        {
            ClienteId = clienteId,
            ServicoId = servicoId,
            HorarioInicio = horarioInicio
        });
    }

    private Task AlterarStatusNoBancoAsync(
        int agendamentoId,
        StatusAgendamento novoStatus)
    {
        return _factory.ExecutarComDbAsync(async db =>
        {
            var agendamento = await db.Agendamentos
                .FindAsync(agendamentoId);

            Assert.NotNull(agendamento);

            agendamento!.StatusAgendamento = novoStatus;

            await db.SaveChangesAsync();
        });
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public async Task AtualizarStatus_ComTransicaoPermitida_DeveRetornar200(
        int novoStatus)
    {
        var (client, id) =
            await PrepararAgendamentoAsync(agendamentoPassado: true);

        using (client)
        {
            var response = await AtualizarStatusAsync(
                client, id, novoStatus);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var resultado = await response.Content
                .ReadFromJsonAsync<StatusAgendamentoResponse>();

            Assert.NotNull(resultado);
            Assert.Equal(id, resultado!.AgendamentoId);

            Assert.Equal(
                (StatusAgendamento)novoStatus,
                resultado.StatusAgendamento);
        }
    }

    [Fact]
    public async Task AtualizarStatus_DevePersistirAlteracao()
    {
        var (client, id) =
            await PrepararAgendamentoAsync(agendamentoPassado: true);

        using (client)
        {
            var response = await AtualizarStatusAsync(
                client, id, 2);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var consulta = await client.GetAsync($"{Rota}/{id}");

            Assert.Equal(HttpStatusCode.OK, consulta.StatusCode);

            var agendamento = await consulta.Content
                .ReadFromJsonAsync<AgendamentoResponse>();

            Assert.NotNull(agendamento);

            Assert.Equal(
                StatusAgendamento.Concluido,
                agendamento!.StatusAgendamento);
        }
    }

    [Fact]
    public async Task AtualizarStatus_AgendamentoInexistente_DeveRetornar404()
    {
        var (client, _) = await PrepararAgendamentoAsync();

        using (client)
        {
            var response = await AtualizarStatusAsync(
                client, 99999, 2);

            Assert.Equal(
                HttpStatusCode.NotFound,
                response.StatusCode);
        }
    }

    [Fact]
    public async Task AtualizarStatus_DeOutraProfissional_DeveRetornar404()
    {
        var (clientA, id) = await PrepararAgendamentoAsync();

        using (clientA)
        using (var clientB = _factory.CreateClient())
        {
            await _factory.CadastrarEAutenticarAsync(
                clientB,
                "Outra Profissional");

            var response = await AtualizarStatusAsync(
                clientB, id, 2);

            Assert.Equal(
                HttpStatusCode.NotFound,
                response.StatusCode);
        }
    }

    [Fact]
    public async Task AtualizarStatus_SemToken_DeveRetornar401()
    {
        using var client = _factory.CreateClient();

        var response = await AtualizarStatusAsync(
            client, 99999, 2);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task AtualizarStatus_ComTransicaoProibida_DeveRetornar409()
    {
        var (client, id) =
            await PrepararAgendamentoAsync(agendamentoPassado: true);

        using (client)
        {
            var primeiraResposta = await AtualizarStatusAsync(
                client, id, 2);

            Assert.Equal(
                HttpStatusCode.OK,
                primeiraResposta.StatusCode);

            var response = await AtualizarStatusAsync(
                client, id, 3);

            Assert.Equal(
                HttpStatusCode.Conflict,
                response.StatusCode);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(99)]
    [InlineData(-1)]
    public async Task AtualizarStatus_ComValorInvalido_DeveRetornar400(
        int novoStatus)
    {
        var (client, id) = await PrepararAgendamentoAsync();

        using (client)
        {
            var response = await AtualizarStatusAsync(
                client, id, novoStatus);

            Assert.Equal(
                HttpStatusCode.BadRequest,
                response.StatusCode);
        }
    }

    [Fact]
    public async Task AtualizarStatus_Cancelado_DeveLiberarHorario()
    {
        var (client, id) = await PrepararAgendamentoAsync();

        using (client)
        {
            var atualizacao = await AtualizarStatusAsync(
                client, id, 3);

            Assert.Equal(
                HttpStatusCode.OK,
                atualizacao.StatusCode);

            var novaReserva = await CriarNoMesmoHorarioAsync(
                client, id);

            Assert.Equal(
                HttpStatusCode.Created,
                novaReserva.StatusCode);
        }
    }

    [Theory]
    [InlineData(StatusAgendamento.Concluido)]
    [InlineData(StatusAgendamento.Faltou)]
    public async Task AgendamentoFinalizado_DeveManterHorarioOcupado(
        StatusAgendamento novoStatus)
    {
        var (client, id) = await PrepararAgendamentoAsync();

        using (client)
        {
            // Prepara o estado diretamente no banco para
            // testar somente a regra de disponibilidade.
            await AlterarStatusNoBancoAsync(id, novoStatus);

            var novaReserva = await CriarNoMesmoHorarioAsync(
                client, id);

            Assert.Equal(
                HttpStatusCode.Conflict,
                novaReserva.StatusCode);
        }
    }

    [Theory]
    [InlineData(StatusAgendamento.Concluido)]
    [InlineData(StatusAgendamento.Faltou)]
    public async Task AtualizarStatus_AgendamentoFuturo_DeveRetornar409(
        StatusAgendamento novoStatus)
    {
        var (client, id) = await PrepararAgendamentoAsync();

        using (client)
        {
            var response = await AtualizarStatusAsync(
                client,
                id,
                (int)novoStatus);

            Assert.Equal(
                HttpStatusCode.Conflict,
                response.StatusCode);
        }
    }
}