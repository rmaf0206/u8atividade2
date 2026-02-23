Random random = new Random();
int numeroSecreto = random.Next(1, 101);
int palpite;

do
{
    Console.WriteLine("Digite seu palpite:");
    palpite = int.Parse(Console.ReadLine());

    if (palpite > numeroSecreto)
        Console.WriteLine("O número é menor.");
    else if (palpite < numeroSecreto)
        Console.WriteLine("O número é maior.");

} while (palpite != numeroSecreto);

Console.WriteLine("Você acertou!");