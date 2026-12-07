using System.ComponentModel.DataAnnotations;
using AgendaAtendimentos.DTOs.Servico;

namespace AgendaAtendimentos.Tests.Unit;

public class ServicoValidationAttributesTests
{
    [Theory]
    [InlineData("Corte", 30, 50, true)]
    [InlineData("Corte", 7, 50, false)]
    [InlineData("Corte", 4, 50, false)]
    [InlineData("   ", 30, 50, false)]
    [InlineData("A", 30, 50, false)]
    [InlineData("Corte", 30, -1, false)]
    public void CriarServicoRequest_DataAnnotations_DevemValidarRegrasEApontarCampo(
        string nome,
        int duracao,
        decimal preco,
        bool esperadoValido)
    {
        var dto = new CriarServicoRequest
        {
            NomeServico = nome,
            DuracaoMinutos = duracao,
            Preco = preco
        };

        var resultados = new List<ValidationResult>();
        var valido = Validator.TryValidateObject(dto, new ValidationContext(dto), resultados, validateAllProperties: true);

        Assert.Equal(esperadoValido, valido);
        if (!esperadoValido)
        {
            Assert.NotEmpty(resultados);
            Assert.All(resultados, r => Assert.NotEmpty(r.MemberNames));
        }
    }
}
