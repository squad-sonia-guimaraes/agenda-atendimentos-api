namespace AgendaAtendimentos.Services.Exceptions;

public class EmailJaCadastradoException()
    : Exception("Já existe uma profissional cadastrada com este e-mail.");

public class CredenciaisInvalidasException()
    : Exception("E-mail ou senha inválidos.");