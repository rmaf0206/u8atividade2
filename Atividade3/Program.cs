int numero = 0;
int soma = 0;

Console.WriteLine("Digite números positivos (negativo para parar):");
numero = int.Parse(Console.ReadLine());

while (numero >= 0)
{
    soma += numero;
    numero = int.Parse(Console.ReadLine());
}

Console.WriteLine("Soma total: " + soma);