using AgendaAtendimentos.DTOs.Servico;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services;
using Moq;

namespace AgendaAtendimentos.Tests.Unit;

public class ServicoServiceTests
{
    private readonly Mock<IServicoRepository> _servicoRepoMock;
    private readonly Mock<IAgendamentoRepository> _agendamentoRepoMock;
    private readonly ServicoService _service;

    public ServicoServiceTests()
    {
        _servicoRepoMock = new Mock<IServicoRepository>();
        _agendamentoRepoMock = new Mock<IAgendamentoRepository>();
        _service = new ServicoService(_servicoRepoMock.Object, _agendamentoRepoMock.Object);
    }

    [Fact]
    public async Task CadastrarAsync_ComDadosValidos_DeveCadastrarESalvarRetornandoResponse()
    {
        var request = new CriarServicoRequest
        {
            NomeServico = "  Limpeza  \t de   Pele  ",
            DuracaoMinutos = 60,
            Preco = 150.00m
        };

        Servico? servicoPersistido = null;
        _servicoRepoMock
            .Setup(r => r.CadastrarAsync(It.IsAny<Servico>()))
            .Callback<Servico>(s =>
            {
                s.ServicoId = 10;
                servicoPersistido = s;
            })
            .Returns(Task.CompletedTask);

        _servicoRepoMock
            .Setup(r => r.SalvarAsync())
            .Returns(Task.CompletedTask);

        var resultado = await _service.CadastrarAsync(request, profissionalId: 7);

        Assert.Equal(10, resultado.ServicoId);
        Assert.Equal("Limpeza de Pele", resultado.NomeServico);
        Assert.Equal(60, resultado.DuracaoMinutos);
        Assert.Equal(150.00m, resultado.Preco);
        Assert.NotNull(servicoPersistido);
        Assert.Equal(7, servicoPersistido!.ProfissionalId);
        _servicoRepoMock.Verify(r => r.CadastrarAsync(It.IsAny<Servico>()), Times.Once);
        _servicoRepoMock.Verify(r => r.SalvarAsync(), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(12)]
    [InlineData(59)]
    public async Task CadastrarAsync_ComDuracaoInvalida_DeveLancarArgumentExceptionApontandoCampo(int duracaoInvalida)
    {
        var request = new CriarServicoRequest
        {
            NomeServico = "Corte de Cabelo",
            DuracaoMinutos = duracaoInvalida,
            Preco = 80m
        };

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CadastrarAsync(request, profissionalId: 1));

        Assert.Equal(nameof(CriarServicoRequest.DuracaoMinutos), ex.ParamName);
        _servicoRepoMock.Verify(r => r.CadastrarAsync(It.IsAny<Servico>()), Times.Never);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(15)]
    [InlineData(30)]
    [InlineData(45)]
    [InlineData(120)]
    public async Task CadastrarAsync_ComDuracaoMultiplaDeCinco_DevePermitirCadastro(int duracaoValida)
    {
        var request = new CriarServicoRequest
        {
            NomeServico = "Massagem",
            DuracaoMinutos = duracaoValida,
            Preco = 0m
        };

        var resultado = await _service.CadastrarAsync(request, profissionalId: 1);

        Assert.Equal(duracaoValida, resultado.DuracaoMinutos);
        Assert.Equal(0m, resultado.Preco);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-1)]
    [InlineData(-100)]
    public async Task CadastrarAsync_ComPrecoNegativo_DeveLancarArgumentExceptionApontandoCampo(decimal precoNegativo)
    {
        var request = new CriarServicoRequest
        {
            NomeServico = "Manicure",
            DuracaoMinutos = 45,
            Preco = precoNegativo
        };

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CadastrarAsync(request, profissionalId: 1));

        Assert.Equal(nameof(CriarServicoRequest.Preco), ex.ParamName);
        _servicoRepoMock.Verify(r => r.CadastrarAsync(It.IsAny<Servico>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("A")]
    [InlineData(" A ")]
    public async Task CadastrarAsync_ComNomeInvalido_DeveLancarArgumentExceptionApontandoCampo(string nomeInvalido)
    {
        var request = new CriarServicoRequest
        {
            NomeServico = nomeInvalido,
            DuracaoMinutos = 30,
            Preco = 50m
        };

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CadastrarAsync(request, profissionalId: 1));

        Assert.Equal(nameof(CriarServicoRequest.NomeServico), ex.ParamName);
    }

    [Fact]
    public async Task CadastrarAsync_ComNomeMaiorQue100Caracteres_DeveLancarArgumentExceptionApontandoCampo()
    {
        var request = new CriarServicoRequest
        {
            NomeServico = new string('x', 101),
            DuracaoMinutos = 30,
            Preco = 50m
        };

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CadastrarAsync(request, profissionalId: 1));

        Assert.Equal(nameof(CriarServicoRequest.NomeServico), ex.ParamName);
    }

    [Fact]
    public async Task AtualizarAsync_ComDuracaoOuPrecoInvalido_DeveLancarArgumentExceptionSemSalvar()
    {
        var request = new AtualizarServicoRequest
        {
            NomeServico = "Escova",
            DuracaoMinutos = 13,
            Preco = 70m
        };

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.AtualizarAsync(1, request, profissionalId: 1));

        Assert.Equal(nameof(AtualizarServicoRequest.DuracaoMinutos), ex.ParamName);
        _servicoRepoMock.Verify(r => r.Atualizar(It.IsAny<Servico>()), Times.Never);
        _servicoRepoMock.Verify(r => r.SalvarAsync(), Times.Never);
    }

    [Fact]
    public async Task BuscarPorIdAsync_QuandoServicoNaoPertenceAoProfissional_DeveLancarKeyNotFoundException()
    {
        _servicoRepoMock
            .Setup(r => r.BuscarPorIdAsync(99, 2))
            .ReturnsAsync((Servico?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.BuscarPorIdAsync(99, profissionalId: 2));
    }

    [Fact]
    public async Task ExcluirAsync_QuandoServicoPossuiAgendamentosPendentes_DeveLancarInvalidOperationExceptionENaoExcluir()
    {
        var servico = new Servico
        {
            ServicoId = 5,
            ProfissionalId = 3,
            NomeServico = "Design de Sobrancelhas",
            DuracaoMinutos = 30,
            Preco = 60m
        };

        _servicoRepoMock
            .Setup(r => r.BuscarPorIdAsync(5, 3))
            .ReturnsAsync(servico);

        _agendamentoRepoMock
            .Setup(a => a.ServicoPossuiAgendamentosPendentesAsync(5, 3))
            .ReturnsAsync(true);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.ExcluirAsync(servicoId: 5, profissionalId: 3));

        Assert.Contains("agendamentos", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.True(servico.Ativo);
        _servicoRepoMock.Verify(r => r.SalvarAsync(), Times.Never);
    }

    [Fact]
    public async Task ExcluirAsync_QuandoNaoPossuiAgendamentosPendentes_DeveInativarESalvar()
    {
        var servico = new Servico
        {
            ServicoId = 5,
            ProfissionalId = 3,
            NomeServico = "Design de Sobrancelhas",
            DuracaoMinutos = 30,
            Preco = 60m
        };

        _servicoRepoMock
            .Setup(r => r.BuscarPorIdAsync(5, 3))
            .ReturnsAsync(servico);

        _agendamentoRepoMock
            .Setup(a => a.ServicoPossuiAgendamentosPendentesAsync(5, 3))
            .ReturnsAsync(false);

        await _service.ExcluirAsync(servicoId: 5, profissionalId: 3);

        _agendamentoRepoMock.Verify(a => a.ServicoPossuiAgendamentosPendentesAsync(5, 3), Times.Once);
        Assert.False(servico.Ativo);
        _servicoRepoMock.Verify(r => r.Atualizar(servico), Times.Once);
        _servicoRepoMock.Verify(r => r.SalvarAsync(), Times.Once);
    }

    [Fact]
    public async Task ExcluirAsync_QuandoServicoDeOutroProfissional_DeveLancarKeyNotFoundException()
    {
        _servicoRepoMock
            .Setup(r => r.BuscarPorIdAsync(5, 99))
            .ReturnsAsync((Servico?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.ExcluirAsync(servicoId: 5, profissionalId: 99));

        _agendamentoRepoMock.Verify(
            a => a.ServicoPossuiAgendamentosPendentesAsync(It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task CadastrarAsync_QuandoServicoDuplicado_DeveLancarInvalidOperationExceptionENaoSalvar()
    {
        _servicoRepoMock
            .Setup(r => r.ExisteServicoDuplicadoAsync("Manicure", 30, 50m, 7, null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CadastrarAsync(new CriarServicoRequest
            {
                NomeServico = "  Manicure ",
                DuracaoMinutos = 30,
                Preco = 50m
            }, profissionalId: 7));

        _servicoRepoMock.Verify(r => r.CadastrarAsync(It.IsAny<Servico>()), Times.Never);
        _servicoRepoMock.Verify(r => r.SalvarAsync(), Times.Never);
    }
}
