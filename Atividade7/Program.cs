List<string> produtos = new List<string>();
string produto;

Console.WriteLine("Digite os produtos (digite 'fim' para encerrar):");
produto = Console.ReadLine();

while (produto != "fim")
{
    produtos.Add(produto);
    produto = Console.ReadLine();
}

produtos.Sort();

Console.WriteLine("Produtos que começam com a letra A:");

foreach (string item in produtos)
{
    if (item.StartsWith("A"))
        Console.WriteLine(item);
}