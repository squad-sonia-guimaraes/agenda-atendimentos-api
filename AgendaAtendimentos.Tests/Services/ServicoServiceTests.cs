using AgendaAtendimentos.DTOs.Servico;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services;
using Moq;

namespace AgendaAtendimentos.Tests.Services;

public class ServicoServiceTests
{
    private readonly Mock<IServicoRepository> _repository;
    private readonly Mock<IAgendamentoRepository> _agendamentoRepository;
    private readonly ServicoService _service;

    public ServicoServiceTests()
    {
        _repository = new Mock<IServicoRepository>();
        _agendamentoRepository = new Mock<IAgendamentoRepository>();

        _service = new ServicoService(
            _repository.Object,
            _agendamentoRepository.Object);
    }

    [Fact]
    public async Task Cadastrar_ComDadosValidos_DeveCadastrarServico()
    {
        var request = CriarRequest();

        Servico? servicoSalvo = null;

        _repository
            .Setup(r => r.CadastrarAsync(It.IsAny<Servico>()))
            .Callback<Servico>(servico => servicoSalvo = servico)
            .Returns(Task.CompletedTask);

        var resposta = await _service.CadastrarAsync(request, 1);

        Assert.NotNull(servicoSalvo);
        Assert.Equal(1, servicoSalvo!.ProfissionalId);
        Assert.Equal("Manicure", servicoSalvo.NomeServico);
        Assert.Equal(45, resposta.DuracaoMinutos);
        Assert.Equal(80m, resposta.Preco);

        _repository.Verify(
            r => r.SalvarAsync(),
            Times.Once);
    }

    [Theory]
    [InlineData("A")]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Cadastrar_ComNomeCurto_DeveRejeitar(string nome)
    {
        var request = CriarRequest();
        request.NomeServico = nome;

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CadastrarAsync(request, 1));

        _repository.Verify(
            r => r.CadastrarAsync(It.IsAny<Servico>()),
            Times.Never);
    }

    [Fact]
    public async Task Cadastrar_ComNomeMaiorQue100Caracteres_DeveRejeitar()
    {
        var request = CriarRequest();
        request.NomeServico = new string('A', 101);

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CadastrarAsync(request, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(-5)]
    public async Task Cadastrar_ComDuracaoInferiorA5_DeveRejeitar(
        int duracao)
    {
        var request = CriarRequest();
        request.DuracaoMinutos = duracao;

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CadastrarAsync(request, 1));
    }

    [Theory]
    [InlineData(6)]
    [InlineData(12)]
    [InlineData(17)]
    public async Task Cadastrar_ComDuracaoNaoMultiplaDe5_DeveRejeitar(
        int duracao)
    {
        var request = CriarRequest();
        request.DuracaoMinutos = duracao;

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CadastrarAsync(request, 1));
    }

    [Fact]
    public async Task Cadastrar_ComPrecoNegativo_DeveRejeitar()
    {
        var request = CriarRequest();
        request.Preco = -10m;

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CadastrarAsync(request, 1));
    }

    [Fact]
    public async Task Atualizar_ComDadosValidos_DeveAtualizarServico()
    {
        var servico = CriarServico();

        _repository
            .Setup(r => r.BuscarPorIdAsync(1, 1))
            .ReturnsAsync(servico);

        var request = new AtualizarServicoRequest
        {
            NomeServico = "Pedicure",
            DuracaoMinutos = 60,
            Preco = 100m
        };

        var resposta = await _service.AtualizarAsync(1, request, 1);

        Assert.Equal("Pedicure", resposta.NomeServico);
        Assert.Equal(60, servico.DuracaoMinutos);
        Assert.Equal(100m, servico.Preco);

        _repository.Verify(
            r => r.Atualizar(servico),
            Times.Once);

        _repository.Verify(
            r => r.SalvarAsync(),
            Times.Once);
    }

    [Fact]
    public async Task Excluir_SemAgendamentos_DeveExcluirServico()
    {
        var servico = CriarServico();

        _repository
            .Setup(r => r.BuscarPorIdAsync(1, 1))
            .ReturnsAsync(servico);

        _agendamentoRepository
            .Setup(r => r.ServicoPossuiAgendamentosAsync(1, 1))
            .ReturnsAsync(false);

        await _service.ExcluirAsync(1, 1);

        _repository.Verify(
            r => r.Excluir(servico),
            Times.Once);

        _repository.Verify(
            r => r.SalvarAsync(),
            Times.Once);
    }

    [Fact]
    public async Task Excluir_ComAgendamentos_DeveBloquearExclusao()
    {
        var servico = CriarServico();

        _repository
            .Setup(r => r.BuscarPorIdAsync(1, 1))
            .ReturnsAsync(servico);

        _agendamentoRepository
            .Setup(r => r.ServicoPossuiAgendamentosAsync(1, 1))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ExcluirAsync(1, 1));

        _agendamentoRepository.Verify(
            r => r.ServicoPossuiAgendamentosAsync(1, 1),
            Times.Once);

        _repository.Verify(
            r => r.Excluir(It.IsAny<Servico>()),
            Times.Never);

        _repository.Verify(
            r => r.SalvarAsync(),
            Times.Never);
    }

    [Fact]
    public async Task Listar_DeveConsultarSomenteProfissionalAutenticada()
    {
        var servico = CriarServico();

        _repository
            .Setup(r => r.ListarTodosAsync(1))
            .ReturnsAsync(new List<Servico> { servico });

        var resposta = await _service.ListarTodosAsync(1);

        Assert.Single(resposta);
        Assert.Equal("Manicure", resposta[0].NomeServico);

        _repository.Verify(
            r => r.ListarTodosAsync(1),
            Times.Once);
    }

    [Fact]
    public async Task Buscar_ServicoDeOutraProfissional_DeveRejeitar()
    {
        _repository
            .Setup(r => r.BuscarPorIdAsync(1, 2))
            .ReturnsAsync((Servico?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.BuscarPorIdAsync(1, 2));

        _repository.Verify(
            r => r.BuscarPorIdAsync(1, 2),
            Times.Once);
    }

    private static CriarServicoRequest CriarRequest()
    {
        return new CriarServicoRequest
        {
            NomeServico = "Manicure",
            DuracaoMinutos = 45,
            Preco = 80m
        };
    }

    private static Servico CriarServico()
    {
        return new Servico
        {
            ServicoId = 1,
            ProfissionalId = 1,
            NomeServico = "Manicure",
            DuracaoMinutos = 45,
            Preco = 80m
        };
    }
}