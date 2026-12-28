# Validador de folha em CSV

Ferramenta de terminal em C# e .NET 8 que confere se o líquido informado em um CSV corresponde ao bruto menos os descontos registrados. O projeto aplica validação de dados e aritmética decimal a um problema inspirado na calculadora de salário.

## Executar

Com o SDK do .NET 8 instalado, execute na raiz do projeto:

```console
dotnet run -- exemplos/conferido.csv
dotnet run -- exemplos/divergencias.csv
```

O CSV usa ponto e vírgula como separador e vírgula como separador decimal. O cabeçalho esperado é:

```text
id;bruto;inss;irrf;outros;liquido_informado
```

Os exemplos usam IDs e valores fictícios. O programa confere os valores informados em cada linha. Alíquotas e regras tributárias ficam a cargo da fonte que preparou o CSV.

## Verificação

Execute `./testar.ps1` no PowerShell 7. O mesmo script roda no GitHub Actions a cada push e pull request.

| Código de saída | Resultado |
| --- | --- |
| 0 | Registros consistentes |
| 1 | Pelo menos um registro divergente |
| 2 | Uso incorreto ou arquivo inválido |
