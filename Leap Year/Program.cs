Console.WriteLine("Type in a year and I will tell if its a Leap year");
Console.Write(">> ");
int num = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"Year entered: {num}");

if (num > 400) ;
{
    int check = num / 4;
    int check2 = num / 100;
int check3 = num / 400;
    int modcheck = check % 2;
    int modcheck2 = check2 % 2;
int modcheck3 = check3 % 2;
    if (modcheck == 1 || modcheck2 == 1 || modcheck3 == 1)
    {
        Console.WriteLine("Divisible by 4: Yes");
        Console.WriteLine("Divisible by 100: Yes");
 Console.WriteLine("Divisible by 400: Yes");
 Console.WriteLine("It's a Leap year! :)");
    }
    else
    {
        Console.WriteLine("Divisible by 4: No");
        Console.WriteLine("Divisible by 100: No");
 Console.WriteLine("Divisible by 400: No");
       Console.WriteLine("It's not a Leap year :(");
}


}