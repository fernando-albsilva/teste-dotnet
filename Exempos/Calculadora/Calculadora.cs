namespace TestesDotnet.Calculadora;

public class Calculadora
{
    public double Somar(double a, double b) => a + b;

    public double Subtrair(double a, double b) => a - b;

    public double Multiplicar(double a, double b) => a * b;

    public double Dividir(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("Não é possível dividir por zero.");

        return a / b;
    }

    public double Potencia(double base_, double expoente) => Math.Pow(base_, expoente);

    public double Raiz(double numero)
    {
        if (numero < 0)
            throw new ArgumentException("Não é possível calcular raiz de número negativo.");

        return Math.Sqrt(numero);
    }

    public double Modulo(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("Não é possível calcular módulo com divisor zero.");

        return a % b;
    }

    public bool EhPar(int numero) => numero % 2 == 0;

    public IList<double> Historico { get; } = new List<double>();

    public double SomarComHistorico(double a, double b)
    {
        var resultado = a + b;
        Historico.Add(resultado);
        return resultado;
    }

    public ResultadoOperacao SomarComDetalhes(double a, double b)
    {
        var resultado = a + b;
        return new ResultadoOperacao
        {
            Operacao = "Soma",
            Valor = resultado,
            Sucesso = true
        };
    }
}

public class ResultadoOperacao
{
    public string Operacao { get; set; } = string.Empty;
    public double Valor { get; set; }
    public bool Sucesso { get; set; }
}
