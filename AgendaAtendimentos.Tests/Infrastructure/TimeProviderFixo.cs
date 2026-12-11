namespace AgendaAtendimentos.Tests.Infrastructure;

// Relógio fixo para os testes não dependerem da data real
public class TimeProviderFixo : TimeProvider
{
    public static readonly DateTime AgoraPadrao = new(2026, 11, 1, 8, 0, 0);

    private readonly DateTimeOffset _agora;

    public TimeProviderFixo(DateTime agora)
    {
        _agora = new DateTimeOffset(agora, TimeSpan.Zero);
    }

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

    public override DateTimeOffset GetUtcNow() => _agora;
}
