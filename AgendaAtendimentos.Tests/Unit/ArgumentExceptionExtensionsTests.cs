using AgendaAtendimentos.Extensions;

namespace AgendaAtendimentos.Tests.Unit;

public class ArgumentExceptionExtensionsTests
{
    [Fact]
    public void MensagemSemParametro_RemoveSufixoDoParametro()
    {
        var ex = new ArgumentException(
            "Não há expediente nesse dia da semana.", "HorarioInicio");

        Assert.Equal(
            "Não há expediente nesse dia da semana.",
            ex.MensagemSemParametro());
    }
}