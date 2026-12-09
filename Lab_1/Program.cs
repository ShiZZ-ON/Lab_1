//высокий
//Console.WriteLine("Введи x ");
//double x = double.Parse(Console.ReadLine());
//double k = (Math.Sqrt(Math.Pow(3 + x, 6) - Math.Log(x))) / (Math.Exp(0) + Math.Asin(6 * x * x));
//Console.WriteLine($"k = {k:F2}");
//база
//Console.WriteLine("Введи y ");
//double y = double.Parse(Console.ReadLine());
//Console.WriteLine("Введи r ");
//double r = double.Parse(Console.ReadLine());
//double w = Math.Exp(y + r) + 7.2 * Math.Sin(r);
//Console.WriteLine($"w = {w:f2}");
//средний
//Console.Write("Введите y:");
//double y = double.Parse(Console.ReadLine());
//Console.Write("Введите p:");
//double p = double.Parse(Console.ReadLine());
//double n = (3 * y * y + Math.Sqrt(y + 1)) / (Math.Log(p + y) + Math.Exp(p));
//Console.WriteLine($"W={n:F2}");



//вариант 19 высокий

Console.WriteLine("Щя найдём D, ану");
Console.Write("Введи K пожалуйста: ");
    double k = double.Parse(Console.ReadLine());
Console.Write("Введи R: ");
    double r = double.Parse(Console.ReadLine());
Console.Write("Введи B теперь: ");
    double b = double.Parse(Console.ReadLine());
Console.Write("Введи ещё A: ");
    double a = double.Parse(Console.ReadLine());
Console.Write("Введи X на последок: ");
    double x = double.Parse(Console.ReadLine());
Console.Write("Ну ладно, введи Y ещё: ");
    double y = double.Parse(Console.ReadLine());

double D = (Math.Pow(k, -a * r * x) - a * Math.Sqrt(6) - Math.Cos(3 * a * b)) / Math.Pow(Math.Sin(a * Math.Asin(x) + Math.Log(y)), 2);
Console.WriteLine($"D = {D:F2}");
