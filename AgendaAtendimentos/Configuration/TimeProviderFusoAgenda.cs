namespace AgendaAtendimentos.Configuration;

/// <summary>
/// Fornece a hora atual no fuso configurado para a agenda (padrão: Brasília), independentemente do fuso horário do servidor.
/// </summary>
// sealed class: Impede herança desnecessária
public sealed class TimeProviderFusoAgenda : TimeProvider
{
    public const string ChaveConfiguracao = "Agenda:FusoHorario";

    public const string FusoPadrao = "America/Sao_Paulo";

    private readonly TimeZoneInfo _fuso;

    public TimeProviderFusoAgenda(TimeZoneInfo fuso)
    {
        _fuso = fuso ?? throw new ArgumentNullException(nameof(fuso)); // Evita instância sem fuso configurado
    }

    public override TimeZoneInfo LocalTimeZone => _fuso;
}