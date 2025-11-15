Console.WriteLine("Enter Number Of The Month");
int Months  = Convert.ToInt32 (Console.ReadLine());
if (Months == 1)
{
    Console.WriteLine($"{Months}=January Days Of Month:31");
}
else if (Months == 2)
{
    Console.WriteLine($"{Months}=February Days Of Month:28");
}
else if (Months == 3)
{
    Console.WriteLine($"{Months}=March Days Of Month:31");
}
else if (Months == 4)
{
    Console.WriteLine($"{Months}=April Days Of Month:30");
}
else if (Months == 5)
{
    Console.WriteLine($"{Months}=May Days Of Month:31");
}
else if (Months == 6)
{
    Console.WriteLine($"{Months}=June Days Of Month:30");
}
else if (Months == 7)
{
    Console.WriteLine($"{Months}=July Days Of Month:31");
}
else if (Months == 8)
{
    Console.WriteLine($"{Months}=August Days Of Month:31");
}
else if (Months == 9)
{
    Console.WriteLine($"{Months}=September Days Of Month:30");
}
else if (Months == 10)
{
    Console.WriteLine($"{Months}=October Days Of Month:31");
}
else if (Months == 11)
{
    Console.WriteLine($"{Months}=November Days Of Month:30");
}
else if (Months == 12)
{
    Console.WriteLine($"{Months}=Decmber Days Of Month:31");
}
else
{
    Console.WriteLine(" Invaild ");
}

