namespace AgendaAtendimentos.Extensions;

public static class ArgumentExceptionExtensions
{
    // No .NET, ArgumentException.Message acrescenta " (Parameter 'campo')"
    // quando ParamName é informado. Aqui devolvemos só a mensagem para o usuário.
    public static string MensagemSemParametro(this ArgumentException ex)
    {
        if (string.IsNullOrWhiteSpace(ex.ParamName))
        {
            return ex.Message;
        }

        return ex.Message.Replace($" (Parameter '{ex.ParamName}')", string.Empty);
    }
}