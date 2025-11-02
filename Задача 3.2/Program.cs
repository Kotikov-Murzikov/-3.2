
Console.Write("Введите массу в килограммах: ");
double x = Convert.ToDouble(Console.ReadLine());

double u;
u = x / 100;
double e = Math.Round(u, 0);

Console.WriteLine($"Число полных центнеров равно: {e}");