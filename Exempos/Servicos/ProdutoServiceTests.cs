using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace TestesDotnet.Servicos;

public class ProdutoServiceTests
{
    // ── Substitutos criados uma vez e reutilizados nos testes ──
    private readonly IProdutoRepository _repository = Substitute.For<IProdutoRepository>();
    private readonly ILogger _logger = Substitute.For<ILogger>();
    private readonly ProdutoService _service;

    public ProdutoServiceTests()
    {
        _service = new ProdutoService(_repository, _logger);
    }

    // ============================================================
    // Returns() — configura o valor de retorno do substituto
    // ============================================================

    [Fact]
    public void ObterProduto_ProdutoExiste_RetornaProduto()
    {
        // Arrange: configura o substituto para retornar um produto ao receber id=1
        var produtoEsperado = new Produto { Id = 1, Nome = "Notebook", Preco = 3500m, Ativo = true };
        _repository.BuscarPorId(1).Returns(produtoEsperado);

        // Act
        var resultado = _service.ObterProduto(1);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal("Notebook", resultado.Nome);
        Assert.Equal(3500m, resultado.Preco);
    }

    // ============================================================
    // Returns(null) — simula recurso não encontrado
    // ============================================================

    [Fact]
    public void ObterProduto_ProdutoNaoExiste_RetornaNull()
    {
        // Arrange: substituto retorna null para qualquer id
        _repository.BuscarPorId(Arg.Any<int>()).Returns((Produto?)null);

        // Act
        var resultado = _service.ObterProduto(99);

        // Assert: resultado nulo
        Assert.Null(resultado);
    }

    // ============================================================
    // Received() — verifica se um método foi chamado
    // ============================================================

    [Fact]
    public void ObterProduto_ProdutoNaoExiste_LogaMensagem()
    {
        // Arrange
        _repository.BuscarPorId(Arg.Any<int>()).Returns((Produto?)null);

        // Act
        _service.ObterProduto(42);

        // Assert: verifica que o logger foi chamado exatamente 1 vez com qualquer string
        _logger.Received(1).Log(Arg.Any<string>());
    }

    [Fact]
    public void ObterProduto_ProdutoExiste_NaoLogaMensagem()
    {
        // Arrange
        _repository.BuscarPorId(1).Returns(new Produto { Id = 1, Nome = "Mouse" });

        // Act
        _service.ObterProduto(1);

        // Assert: garante que o logger NÃO foi chamado
        _logger.DidNotReceive().Log(Arg.Any<string>());
    }

    // ============================================================
    // Arg.Is() — verifica argumento específico na chamada
    // ============================================================

    [Fact]
    public void ObterProduto_ProdutoNaoExiste_LogaMensagemComIdCorreto()
    {
        // Arrange
        _repository.BuscarPorId(7).Returns((Produto?)null);

        // Act
        _service.ObterProduto(7);

        // Assert: verifica que o logger recebeu uma mensagem contendo "7"
        _logger.Received(1).Log(Arg.Is<string>(msg => msg.Contains("7")));
    }

    // ============================================================
    // Returns() em listas — simula coleção retornada pelo repositório
    // ============================================================

    [Fact]
    public void ListarAtivos_RetornaApenasAtivos()
    {
        // Arrange: repositório retorna lista com ativos e inativos
        _repository.ListarTodos().Returns(new List<Produto>
        {
            new() { Id = 1, Nome = "Ativo A",   Ativo = true },
            new() { Id = 2, Nome = "Inativo B", Ativo = false },
            new() { Id = 3, Nome = "Ativo C",   Ativo = true },
        });

        // Act
        var resultado = _service.ListarAtivos();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.All(resultado, p => Assert.True(p.Ativo));
        Assert.DoesNotContain(resultado, p => p.Nome == "Inativo B");
    }

    // ============================================================
    // Throws() — simula exceção lançada pelo substituto
    // ============================================================

    [Fact]
    public void AtualizarPreco_RepositorioLancaExcecao_PropagaExcecao()
    {
        // Arrange: simula falha no repositório
        _repository.Existe(Arg.Any<int>()).Throws(new Exception("Falha na base de dados."));

        // Act & Assert
        Assert.Throws<Exception>(() => _service.AtualizarPreco(1, 100m));
    }

    // ============================================================
    // Validação de regra de negócio (sem mock necessário)
    // ============================================================

    [Fact]
    public void AtualizarPreco_PrecoZero_LancaArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() => _service.AtualizarPreco(1, 0));
        Assert.Equal("Preço deve ser maior que zero.", ex.Message);
    }

    // ============================================================
    // Received() com Salvar — verifica fluxo completo de atualização
    // ============================================================

    [Fact]
    public void AtualizarPreco_ProdutoExiste_SalvaELoga()
    {
        // Arrange
        var produto = new Produto { Id = 5, Nome = "Teclado", Preco = 200m };
        _repository.Existe(5).Returns(true);
        _repository.BuscarPorId(5).Returns(produto);

        // Act
        _service.AtualizarPreco(5, 250m);

        // Assert: Salvar deve ter sido chamado com o produto atualizado
        _repository.Received(1).Salvar(Arg.Is<Produto>(p => p.Preco == 250m));

        // Assert: logger deve ter sido acionado
        _logger.Received(1).Log(Arg.Is<string>(msg => msg.Contains("5") && msg.Contains("250")));
    }

    // ============================================================
    // DidNotReceive() — garante que Salvar NÃO é chamado quando produto não existe
    // ============================================================

    [Fact]
    public void AtualizarPreco_ProdutoNaoExiste_NaoSalva()
    {
        // Arrange
        _repository.Existe(99).Returns(false);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _service.AtualizarPreco(99, 100m));

        // Salvar nunca deve ser chamado se o produto não existe
        _repository.DidNotReceive().Salvar(Arg.Any<Produto>());
    }
}
