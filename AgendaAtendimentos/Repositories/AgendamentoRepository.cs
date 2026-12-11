using AgendaAtendimentos.Data;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgendaAtendimentos.Repositories;

public class AgendamentoRepository : IAgendamentoRepository
{
    private readonly AppDbContext _db;

    public AgendamentoRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task CadastrarAsync(Agendamento agendamento)
    {
        await _db.Agendamentos.AddAsync(agendamento);
    }

    public async Task<List<Agendamento>> ListarPorDataAsync(
        DateTime data,
        int profissionalId)
    {
        var inicioDia = data.Date;
        var fimDia = inicioDia.AddDays(1);

        return await _db.Agendamentos
            .AsNoTracking()
            .Include(a => a.Cliente)
            .Include(a => a.Servico)
            .Where(a =>
                a.ProfissionalId == profissionalId &&
                a.HorarioInicio >= inicioDia &&
                a.HorarioInicio < fimDia)
            .OrderBy(a => a.HorarioInicio)
            .ToListAsync();
    }

    public async Task<Agendamento?> BuscarPorIdAsync(
        int agendamentoId,
        int profissionalId)
    {
        return await _db.Agendamentos
            .FirstOrDefaultAsync(a =>
                a.AgendamentoId == agendamentoId &&
                a.ProfissionalId == profissionalId);
    }

    public async Task<Agendamento?> BuscarDetalhesPorIdAsync(
        int agendamentoId,
        int profissionalId)
    {
        return await _db.Agendamentos
            .AsNoTracking()
            .Include(a => a.Cliente)
            .Include(a => a.Servico)
            .FirstOrDefaultAsync(a =>
                a.AgendamentoId == agendamentoId &&
                a.ProfissionalId == profissionalId);
    }

    public async Task<bool> VerificarConflitoAsync(
        DateTime horarioInicio,
        DateTime horarioFim,
        int profissionalId)
    {
        return await _db.Agendamentos
            .AnyAsync(a =>
                a.ProfissionalId == profissionalId &&
                a.StatusAgendamento != StatusAgendamento.Cancelado &&
                a.HorarioInicio < horarioFim && // Impede horarios sobrepostos 
                a.HorarioFim > horarioInicio);
    }

    public async Task<bool> ClientePossuiAgendamentosPendentesAsync(
        int clienteId,
        int profissionalId)
    {
        return await _db.Agendamentos
            .AnyAsync(a =>
                a.ClienteId == clienteId &&
                a.ProfissionalId == profissionalId &&
                a.StatusAgendamento == StatusAgendamento.Agendado);
    }

    public async Task<bool> ServicoPossuiAgendamentosPendentesAsync(
        int servicoId,
        int profissionalId)
    {
        return await _db.Agendamentos
            .AnyAsync(a =>
                a.ServicoId == servicoId &&
                a.ProfissionalId == profissionalId &&
                a.StatusAgendamento == StatusAgendamento.Agendado);
    }

    public async Task<IReadOnlyList<Agendamento>> ObterConcluidosPorMesAsync(
        int profissionalId,
        int mes,
        int ano,
        CancellationToken cancellationToken = default)
    {
        var inicioDoMes = new DateTime(ano, mes, 1, 0, 0, 0, DateTimeKind.Unspecified);
        var inicioDoProximoMes = inicioDoMes.AddMonths(1);

        return await _db.Agendamentos
            .AsNoTracking()
            .Where(a =>
                a.ProfissionalId == profissionalId &&
                a.StatusAgendamento == StatusAgendamento.Concluido &&
                a.HorarioInicio >= inicioDoMes &&
                a.HorarioInicio < inicioDoProximoMes)
            .OrderBy(a => a.HorarioInicio)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Agendamento>> ListarPendentesAPartirDeAsync(
        DateTime aPartirDe,
        int profissionalId)
    {
        return await _db.Agendamentos
            .AsNoTracking()
            .Where(a =>
                a.ProfissionalId == profissionalId &&
                a.StatusAgendamento == StatusAgendamento.Agendado &&
                a.HorarioInicio >= aPartirDe)
            .OrderBy(a => a.HorarioInicio)
            .ToListAsync();
    }

    public async Task SalvarAlteracoesAsync()
    {
        await _db.SaveChangesAsync();
    }
}