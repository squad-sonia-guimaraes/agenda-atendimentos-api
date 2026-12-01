using AgendaAtendimentos.Data;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;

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
    }
}
