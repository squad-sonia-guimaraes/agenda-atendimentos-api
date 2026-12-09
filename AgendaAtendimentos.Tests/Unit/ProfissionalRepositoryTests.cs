using AgendaAtendimentos.Data;
using AgendaAtendimentos.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgendaAtendimentos.Tests.Unit;

public class ProfissionalRepositoryTests
{
    private static ProfissionalRepository CriarRepositorio()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ProfissionalRepository(new AppDbContext(options));
    }

    private static CancellationToken TokenCancelado()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        return cts.Token;
    }

    [Fact]
    public async Task BuscarPorEmailAsync_ComTokenCancelado_DeveInterromperConsulta()
    {
        var repository = CriarRepositorio();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => repository.BuscarPorEmailAsync("ana@email.com", TokenCancelado()));
    }

    [Fact]
    public async Task EmailExisteAsync_ComTokenCancelado_DeveInterromperConsulta()
    {
        var repository = CriarRepositorio();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => repository.EmailExisteAsync("ana@email.com", TokenCancelado()));
    }
}
