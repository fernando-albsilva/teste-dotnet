namespace TestesDotnet.Servicos;

// Entidade de domínio usada pelo serviço
public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public bool Ativo { get; set; }
}

// Interface do repositório (dependência que será substituída pelo NSubstitute)
public interface IProdutoRepository
{
    Produto? BuscarPorId(int id);
    IList<Produto> ListarTodos();
    void Salvar(Produto produto);
    bool Existe(int id);
}

// Interface de logger (outra dependência substituível)
public interface ILogger
{
    void Log(string mensagem);
}

// Serviço que depende do repositório e do logger
public class ProdutoService
{
    private readonly IProdutoRepository _repository;
    private readonly ILogger _logger;

    public ProdutoService(IProdutoRepository repository, ILogger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public Produto? ObterProduto(int id)
    {
        var produto = _repository.BuscarPorId(id);

        if (produto is null)
            _logger.Log($"Produto {id} não encontrado.");

        return produto;
    }

    public IList<Produto> ListarAtivos()
    {
        return _repository.ListarTodos()
            .Where(p => p.Ativo)
            .ToList();
    }

    public void AtualizarPreco(int id, decimal novoPreco)
    {
        if (novoPreco <= 0)
            throw new ArgumentException("Preço deve ser maior que zero.");

        if (!_repository.Existe(id))
            throw new InvalidOperationException($"Produto {id} não encontrado.");

        var produto = _repository.BuscarPorId(id)!;
        produto.Preco = novoPreco;
        _repository.Salvar(produto);
        _logger.Log($"Preço do produto {id} atualizado para {novoPreco}.");
    }
}
