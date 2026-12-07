using AgendaAtendimentos.Data;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgendaAtendimentos.Repositories
{
    public class ExpedienteRepository : IExpedienteRepository
    {
        private readonly AppDbContext _context;

        public ExpedienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Expediente> CriarExpediente(Expediente expediente)
        {
            _context.Expedientes.Add(expediente);
            await _context.SaveChangesAsync();
            return expediente;
        }

        public async Task<Expediente?> ObterPorId(int id, int profissionalId)
        {
            return await _context.Expedientes
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id && e.ProfissionalId == profissionalId);
        }

        public async Task<IEnumerable<Expediente>> ObterPorProfissionalId(int profissionalId)
        {
            return await _context.Expedientes
                .AsNoTracking()
                .Where(e => e.ProfissionalId == profissionalId)
                .OrderBy(e => e.DiaSemana)
                .ThenBy(e => e.HoraInicio)
                .ToListAsync();
        }

        public async Task<Expediente> AtualizarExpediente(Expediente expediente)
        {
            _context.Expedientes.Update(expediente);
            await _context.SaveChangesAsync();
            return expediente;
        }

        public async Task<bool> ExisteExpedienteNoDia(int profissionalId, DayOfWeek diaSemana, int? ignorarExpedienteId = null)
        {
            return await _context.Expedientes
                .AsNoTracking()
                .AnyAsync(e =>
                    e.ProfissionalId == profissionalId &&
                    e.DiaSemana == diaSemana &&
                    (!ignorarExpedienteId.HasValue || e.Id != ignorarExpedienteId.Value));
        }

        public async Task RemoverExpediente(Expediente expediente)
        {
            _context.Expedientes.Remove(expediente);
            await _context.SaveChangesAsync();
        }
    }
}