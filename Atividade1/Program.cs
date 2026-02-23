int numero;
int pares = 0;
int impares = 0;

Console.WriteLine("Digite números (0 para parar):");
numero = int.Parse(Console.ReadLine());

while (numero != 0)
{
    if (numero % 2 == 0)
        pares++;
    else
        impares++;

    numero = int.Parse(Console.ReadLine());
}

Console.WriteLine("Quantidade de pares: " + pares);
Console.WriteLine("Quantidade de ímpares: " + impares);