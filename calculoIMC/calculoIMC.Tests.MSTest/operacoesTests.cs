using calculoIMC;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace calculoIMC.Tests.MSTest;

[TestClass]
public class OperacoesTests
{
    private readonly Operacoes _operacoes = new();

    [DataTestMethod]
    [DataRow(70.0, 1.75, 22.86)]
    [DataRow(50.0, 1.70, 17.30)]
    [DataRow(95.0, 1.75, 31.02)]
    public void CalcularImc_EntradasValidas_RetornaImcEsperado(double peso, double altura, double esperado)
    {
        double atual = _operacoes.CalcularImc(peso, altura);

        Assert.AreEqual(esperado, atual, delta: 0.01);
    }

    [DataTestMethod]
    [DataRow(0.0, 1.75)]
    [DataRow(-60.0, 1.75)]
    [DataRow(70.0, 0.0)]
    [DataRow(70.0, -1.75)]
    public void CalcularImc_EntradasInvalidas_LancaExcecao(double peso, double altura)
    {
        Assert.ThrowsException<ArgumentException>(() => _operacoes.CalcularImc(peso, altura));
    }

    [DataTestMethod]
    [DataRow(18.49, "Abaixo do peso")]
    [DataRow(18.50, "Peso normal")]
    [DataRow(24.99, "Peso normal")]
    [DataRow(25.00, "Sobrepeso")]
    [DataRow(29.99, "Sobrepeso")]
    [DataRow(30.00, "Obesidade Grau I")]
    [DataRow(34.99, "Obesidade Grau I")]
    [DataRow(35.00, "Obesidade Grau II")]
    [DataRow(39.99, "Obesidade Grau II")]
    [DataRow(40.00, "Obesidade Grau III")]
    public void ClassificarAbeso_LimitesEFaixas_RetornaClassificacaoCorreta(double imc, string esperado)
    {
        string atual = _operacoes.ClassificarAbeso(imc);

        Assert.AreEqual(esperado, atual);
    }
}