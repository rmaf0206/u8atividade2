int termos;
int a = 0;
int b = 1;

Console.WriteLine("Quantos termos deseja visualizar?");
termos = int.Parse(Console.ReadLine());

for (int i = 0; i < termos; i++)
{
    Console.WriteLine(a);
    int temp = a + b;
    a = b;
    b = temp;
}