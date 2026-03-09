// See https://aka.ms/new-console-template for more information
// input from user (C)  // output (F) // calc (F)

Console.WriteLine("Enter temperature in Celsius: ");

double celsius = double.Parse(Console.ReadLine());
double fahrenheit = (celsius * 9 / 5) + 32;

Console.WriteLine("Temperature in Fahrenheit: " + fahrenheit);

Console.WriteLine("Choose conversion:");
Console.WriteLine("1 - C to F");
Console.WriteLine("2 - C to K");
Console.WriteLine("3 - F to C");
Console.WriteLine("4 - F to K");
Console.WriteLine("5 - K to C");
Console.WriteLine("6 - K to F");

int choice = int.Parse(Console.ReadLine());
Console.WriteLine("Enter temperature:");
double temp = double.Parse(Console.ReadLine());
double result = 0;

if (choice == 1)
{
    result = (temp * 9 / 5) + 32;
}
else if (choice == 2)
{
    result = temp + 273.15;
}
else if (choice == 3)
{
    result = (temp - 32) * 5 / 9;
}
else if (choice == 4)
{
    result = ((temp - 32) * 5 / 9) + 273.15;
}
else if (choice == 5)
{
    result = temp - 273.15;
}
else if (choice == 6)
{
    result = ((temp - 273.15) * 9 / 5) + 32;
}

Console.WriteLine("Converted temperature: " + result);





//console.ReadLine (); 
//(celsius * 9 / 5) + 32;