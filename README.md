# TestesDotnet — xUnit com .NET 8

Projeto de exemplo para aprendizado de testes unitários com **xUnit** no **.NET 8**.

---

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

---

## Executar todos os testes

```bash
dotnet test TestesDotnet.csproj
```

---

## Executar testes de uma classe específica

Use o filtro `--filter ClassName=<NomeDaClasse>`:

```bash
dotnet test TestesDotnet.csproj --filter "ClassName=TestesDotnet.Calculadora.CalculadoraTests"
```

---

## Executar um único teste pelo nome do método

Use o filtro `--filter Method=<NomeDoMetodo>`:

```bash
dotnet test TestesDotnet.csproj --filter "Method=Dividir_PorZero_LancaDivideByZeroException"
```

---

## Executar testes que contenham uma palavra no nome

Use o filtro `--filter Name~<texto>`:

```bash
# Todos os testes cujo nome contenha "Somar"
dotnet test TestesDotnet.csproj --filter "Name~Somar"

# Todos os testes cujo nome contenha "Excecao" ou "Exception"
dotnet test TestesDotnet.csproj --filter "Name~Exception"
```

---

## Executar testes de uma pasta/namespace específico

```bash
dotnet test TestesDotnet.csproj --filter "FullyQualifiedName~TestesDotnet.Calculadora"
```

---

## Executar com saída detalhada

Adicione `-v normal` para ver o nome de cada teste executado:

```bash
dotnet test TestesDotnet.csproj -v normal
```

---
