namespace TestesDotnet.Calculadora;

public class CalculadoraTests
{
    private readonly Calculadora _calc = new();

    // ============================================================
    // Assert.Equal / Assert.NotEqual
    // Verifica igualdade entre valores simples (int, double, string)
    // ============================================================

    [Fact]
    public void Somar_DoisNumeros_RetornaSomaCorreta()
    {
        // Assert.Equal: valor esperado é o primeiro argumento
        Assert.Equal(8, _calc.Somar(3, 5));
        Assert.NotEqual(10, _calc.Somar(3, 5)); // resultado não é 10
    }

    // ============================================================
    // [Theory] + [InlineData]
    // Executa o mesmo teste com múltiplos conjuntos de dados
    // ============================================================

    [Theory]
    [InlineData(10, 4, 6)]
    [InlineData(0, 5, -5)]
    [InlineData(-3, -3, 0)]
    public void Subtrair_Parametrizado_RetornaDiferencaCorreta(double a, double b, double esperado)
    {
        Assert.Equal(esperado, _calc.Subtrair(a, b));
    }

    // ============================================================
    // Assert.True / Assert.False
    // Verifica condições booleanas
    // ============================================================

    [Fact]
    public void EhPar_NumerosPares_RetornaTrue()
    {
        Assert.True(_calc.EhPar(4));   // 4 é par
        Assert.False(_calc.EhPar(7));  // 7 não é par
    }

    // ============================================================
    // Assert.Throws / Assert.ThrowsAny
    // Garante que uma exceção específica é lançada
    // ============================================================

    [Fact]
    public void Dividir_PorZero_LancaDivideByZeroException()
    {
        // Assert.Throws captura a exceção e retorna para inspeção
        var ex = Assert.Throws<DivideByZeroException>(() => _calc.Dividir(10, 0));

        // Valida também a mensagem da exceção
        Assert.Equal("Não é possível dividir por zero.", ex.Message);
    }

    [Fact]
    public void Raiz_NumeroNegativo_LancaArgumentException()
    {
        // Assert.ThrowsAny aceita a exceção informada OU qualquer subclasse dela
        Assert.ThrowsAny<ArgumentException>(() => _calc.Raiz(-9));
    }

    // ============================================================
    // Assert sobre OBJETOS
    // Verifica propriedades de um objeto retornado
    // ============================================================

    [Fact]
    public void SomarComDetalhes_RetornaResultadoOperacaoCorreto()
    {
        var resultado = _calc.SomarComDetalhes(5, 3);

        // Assert.NotNull: garante que o objeto não é nulo
        Assert.NotNull(resultado);

        // Assert.Equal em propriedades individuais do objeto
        Assert.Equal("Soma", resultado.Operacao);
        Assert.Equal(8, resultado.Valor);

        // Assert.True em propriedade booleana
        Assert.True(resultado.Sucesso);
    }

    [Fact]
    public void SomarComDetalhes_RetornaInstanciaDoTipoCorreto()
    {
        var resultado = _calc.SomarComDetalhes(1, 1);

        // Assert.IsType: verifica tipo exato do objeto
        Assert.IsType<ResultadoOperacao>(resultado);

        // Assert.IsAssignableFrom: verifica se é compatível com o tipo (inclui herança/interface)
        Assert.IsAssignableFrom<object>(resultado);
    }

    // ============================================================
    // Assert sobre LISTAS / COLEÇÕES
    // ============================================================

    [Fact]
    public void SomarComHistorico_AdicionaResultadoNoHistorico()
    {
        _calc.SomarComHistorico(2, 3);
        _calc.SomarComHistorico(10, 5);
        _calc.SomarComHistorico(1, 1);

        // Assert.NotEmpty: garante que a coleção tem ao menos um elemento
        Assert.NotEmpty(_calc.Historico);

        // Assert.Equal: verifica quantidade de itens
        Assert.Equal(3, _calc.Historico.Count);

        // Assert.Contains: verifica se um elemento existe na coleção
        Assert.Contains(5.0, _calc.Historico);
        Assert.Contains(15.0, _calc.Historico);

        // Assert.DoesNotContain: verifica ausência de elemento
        Assert.DoesNotContain(99.0, _calc.Historico);
    }

    [Fact]
    public void SomarComHistorico_HistoricoVazioNoInicio()
    {
        var calcNova = new Calculadora();

        // Assert.Empty: coleção deve estar vazia
        Assert.Empty(calcNova.Historico);
    }

    [Fact]
    public void SomarComHistorico_OrdemDosElementosEstaCorreta()
    {
        _calc.SomarComHistorico(1, 1); // 2
        _calc.SomarComHistorico(2, 2); // 4
        _calc.SomarComHistorico(3, 3); // 6

        // Assert.Equal em coleção compara elemento por elemento na mesma ordem
        Assert.Equal(new[] { 2.0, 4.0, 6.0 }, _calc.Historico);
    }

    [Fact]
    public void SomarComHistorico_TodosElementosSaoPositivos()
    {
        _calc.SomarComHistorico(1, 2);
        _calc.SomarComHistorico(3, 4);

        // Assert.All: aplica uma condição a todos os elementos da coleção
        Assert.All(_calc.Historico, item => Assert.True(item > 0));
    }

    // ============================================================
    // Assert.InRange / Assert.NotInRange
    // Verifica se um valor está dentro (ou fora) de um intervalo
    // ============================================================

    [Fact]
    public void Raiz_De16_EstaNoIntervaloEsperado()
    {
        var resultado = _calc.Raiz(16);

        // Assert.InRange: verifica se o valor está entre mínimo e máximo (inclusivo)
        Assert.InRange(resultado, 3.9, 4.1);
    }

    // ============================================================
    // Assert.Null / Assert.NotNull
    // ============================================================

    [Fact]
    public void SomarComDetalhes_NaoRetornaNulo()
    {
        var resultado = _calc.SomarComDetalhes(0, 0);

        Assert.NotNull(resultado);
        Assert.NotNull(resultado.Operacao);
    }

    // ============================================================
    // Assert.Equivalent (xUnit v2.8+)
    // Compara objetos por valor, ignorando a ordem dos membros
    // ============================================================

    [Fact]
    public void SomarComDetalhes_EquivalenteAoEsperado()
    {
        var resultado = _calc.SomarComDetalhes(4, 6);

        var esperado = new ResultadoOperacao
        {
            Operacao = "Soma",
            Valor = 10,
            Sucesso = true
        };

        // Assert.Equivalent: deep equality por valor (sem precisar sobrescrever Equals)
        Assert.Equivalent(esperado, resultado);
    }
}
