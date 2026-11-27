using calculoIMC;
using Xunit;

namespace calculoIMC.tests.XUnit;

public class OperacoesTeste
{
    private readonly Operacoes _operacoes = new();

    [Theory]
    [InlineData(70.0, 1.75, 22.86)]
    [InlineData(50.0, 1.70, 17.30)]
    [InlineData(95.0, 1.75, 31.02)]
    public void CalcularImc_EntradasValidas_RetornaImcEsperado(double peso, double altura, double esperado)
    {
        double atual = _operacoes.CalcularImc(peso, altura);

        Assert.Equal(esperado, atual, precision: 2);
    }

    [Theory]
    [InlineData(0.0, 1.75)]
    [InlineData(-60.0, 1.75)]
    [InlineData(70.0, 0.0)]
    [InlineData(70.0, -1.75)]
    public void CalcularImc_EntradasInvalidas_LancaExcecao(double peso, double altura)
    {
        Assert.Throws<ArgumentException>(() => _operacoes.CalcularImc(peso, altura));
    }

    [Theory]
    [InlineData(18.49, "Abaixo do peso")]
    [InlineData(18.50, "Peso normal")]
    [InlineData(24.99, "Peso normal")]
    [InlineData(25.00, "Sobrepeso")]
    [InlineData(29.99, "Sobrepeso")]
    [InlineData(30.00, "Obesidade Grau I")]
    [InlineData(34.99, "Obesidade Grau I")]
    [InlineData(35.00, "Obesidade Grau II")]
    [InlineData(39.99, "Obesidade Grau II")]
    [InlineData(40.00, "Obesidade Grau III")]
    public void ClassificarAbeso_LimitesEFaixas_RetornaClassificacaoCorreta(double imc, string esperado)
    {
        string atual = _operacoes.ClassificarAbeso(imc);

        Assert.Equal(esperado, atual);
    }
}