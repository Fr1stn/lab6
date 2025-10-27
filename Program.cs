Console.Write("Введите размер массива N: ");
int N = Convert.ToInt32(Console.ReadLine());
Console.Write("Введите минимальное число K: ");
int K = Convert.ToInt32(Console.ReadLine());
int[] A = new int[N];
for (int i = 0; i < N; i++)
{
    Console.Write($"Введите {i+1} элемент: ");
    A[i] = Convert.ToInt32(Console.ReadLine());
}
int x = 0;
for (int i = 0; i < N; i++)
{
    if (A[i] > K)
    {
        x++;
    }
}
int[] result = new int[x];
int num = 0;
for (int i = 0; i < N; i++)
{
    if (A[i] > K)
    {
        result[num] = A[i];
        num++;
    }
}
Console.WriteLine($"Минимальное число K: {K}");
Console.WriteLine("Числа, большие K:");
if (x > 0)
{
    for (int i = 0; i < x; i++)
    {
        Console.WriteLine(result[i]);
    }
}
else
{
    Console.Write("Таких чисел нет");
}

