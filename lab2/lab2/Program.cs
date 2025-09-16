// Дано число. Если оно от -10 до 10 не включительно, то увеличить его на 5, иначе уменьшить на 10. 


Console.WriteLine("Введите целое число");
int num = Convert.ToInt32(Console.ReadLine());
if (num > -10 & num < 10)
{
    num = num + 5;
    Console.WriteLine("От -10 до 10");
}
else {  num = num - 10;
    Console.WriteLine("Остальное");
}
Console.WriteLine(num);