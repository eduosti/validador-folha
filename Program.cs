using System.Globalization;
using Microsoft.VisualBasic.FileIO;

var culture = CultureInfo.GetCultureInfo("pt-BR");
string[] columns = ["id", "bruto", "inss", "irrf", "outros", "liquido_informado"];

if (args.Length != 1)
{
    Console.Error.WriteLine("Uso: dotnet run -- <arquivo.csv>");
    return 2;
}

try
{
    using var parser = new TextFieldParser(args[0]);
    parser.SetDelimiters(";");
    parser.HasFieldsEnclosedInQuotes = true;

    var header = parser.ReadFields();
    if (header is null || !header.SequenceEqual(columns, StringComparer.OrdinalIgnoreCase))
    {
        Console.Error.WriteLine("Cabeçalho esperado: " + string.Join(';', columns));
        return 2;
    }

    var problems = new List<string>();
    var identifiers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    var records = 0;
    var consistent = 0;

    while (!parser.EndOfData)
    {
        var line = parser.LineNumber;
        var fields = parser.ReadFields();
        if (fields is null) break;
        records++;

        if (fields.Length != columns.Length || string.IsNullOrWhiteSpace(fields[0]))
        {
            problems.Add($"Linha {line}: informe um ID e cinco valores.");
            continue;
        }
        if (!identifiers.Add(fields[0]))
        {
            problems.Add($"Linha {line}: ID duplicado.");
            continue;
        }

        var values = new decimal[columns.Length - 1];
        var amountsValid = true;
        for (var column = 1; column < columns.Length; column++)
        {
            if (!decimal.TryParse(fields[column], NumberStyles.AllowDecimalPoint, culture, out var value)
                || value != decimal.Round(value, 2))
            {
                problems.Add($"Linha {line}: {columns[column]} deve ser um valor não negativo com até duas casas decimais.");
                amountsValid = false;
            }
            values[column - 1] = value;
        }
        if (!amountsValid) continue;

        var expected = values[0];
        for (var discount = 1; discount <= 3; discount++)
        {
            if (values[discount] > expected)
            {
                expected = -1;
                break;
            }
            expected -= values[discount];
        }
        if (expected < 0)
        {
            problems.Add($"Linha {line}: os descontos superam o valor bruto.");
        }
        else if (expected != values[4])
        {
            problems.Add($"Linha {line}: líquido esperado {expected.ToString("C", culture)}, informado {values[4].ToString("C", culture)}.");
        }
        else
        {
            consistent++;
        }
    }

    if (records == 0)
    {
        Console.Error.WriteLine("O CSV deve ter pelo menos um registro.");
        return 2;
    }
    foreach (var problem in problems) Console.WriteLine(problem);
    Console.WriteLine($"{consistent} de {records} registro(s) conferido(s) sem divergência.");
    return problems.Count == 0 ? 0 : 1;
}
catch (MalformedLineException error)
{
    Console.Error.WriteLine($"CSV malformado na linha {error.LineNumber}.");
    return 2;
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
{
    Console.Error.WriteLine("Não foi possível abrir ou ler o arquivo CSV.");
    return 2;
}
