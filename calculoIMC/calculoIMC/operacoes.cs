namespace calculoIMC;

public class Operacoes
{
    public double CalcularImc(double peso, double altura)
    {
        if (peso <= 0 || altura <= 0)
        {
            throw new ArgumentException("Peso e altura devem ser maiores que zero.");
        }

        double imc = peso / (altura * altura);
        return Math.Round(imc, 2);
    }

    public string ClassificarAbeso(double imc)
    {
        if (imc < 0)
        {
            throw new ArgumentException("O IMC não pode ser negativo.");
        }

        if (imc < 18.5)
        {
            return "Abaixo do peso";
        }

        if (imc < 25.0)
        {
            return "Peso normal";
        }

        if (imc < 30.0)
        {
            return "Sobrepeso";
        }

        if (imc < 35.0)
        {
            return "Obesidade Grau I";
        }

        if (imc < 40.0)
        {
            return "Obesidade Grau II";
        }

        return "Obesidade Grau III";
    }
}