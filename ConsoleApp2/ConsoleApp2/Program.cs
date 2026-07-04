

Console.Write("Meblegi daxil edin (AZN): ");
string amount = Console.ReadLine();

bool isValidAmount = short.TryParse(amount, out short castedAmount);

if (isValidAmount && castedAmount > 0 && castedAmount <= 5000)
{
    Console.Write("Mezenne sech\n(1 - USD, 2 - EUR, 3 - TRY): ");
    string exchange = Console.ReadLine();

    bool isValidExchange = byte.TryParse(exchange, out byte castedExchange);

    if (isValidExchange && castedExchange > 0 && castedExchange <= 3)
    {
        if (castedExchange == 1) // USD
        {
            float usdConstant = 1.7f;

            Console.Write(castedAmount / usdConstant);
            Console.Write("$");
        }
        else if (castedExchange == 2) // EUR
        {
            float eurConstant = 1.97f;

            Console.Write(castedAmount / eurConstant);
            Console.Write("€");
        }
        else if (castedExchange == 3) // TRY
        {
            float tryConstant = 0.0368f;

            Console.Write(castedAmount / tryConstant);
            Console.Write("TRY");
        }
    }
    else
    {
        Console.WriteLine("Mezenne novu duzgun daxil edilmeyib!");
    }
}
else
{
    Console.WriteLine("Mebleg duzgun daxil edilmeyib!");
}


Console.Write("1 tam eded daxil edin: ");
string number=Console.ReadLine();
bool isVAlidnumber=int.TryParse(number, out int validamount);
if (isVAlidnumber)
{
    if (validamount > 0)
    {
        Console.WriteLine("Bu musbet ededdir!!");
    }
    else if (validamount < 0)
    {
        Console.WriteLine("Bu menfi ededdir!!");
    }
    else
    {
        Console.WriteLine("Bu eded sifirdir!");
    }
}
else
{
    Console.WriteLine("Eded duzgun daxil edilmeyib");
}



Console.WriteLine("Birinci ededi daxil edin: ");
string input = Console.ReadLine();
Console.WriteLine("Ikinci ededi daxil edin: ");
string input2 = Console.ReadLine();
bool isVAlid1=int.TryParse(input,out int number1);
bool isVAlid2 = int.TryParse(input2,out int number2);
if (isVAlid1 && isVAlid2)
{
    if (number1 > number2)
    {
        Console.Write("Birinci eded ikinci ededden boyukdur!! ");
    }
    else if (number1 < number2)
    {
        Console.Write("Ikinci eded birinci ededden boyukdur!! ");
    }
    else
    {
        Console.Write("Ededler beraberdir");
    }
}
else
{
    Console.WriteLine("Eded duzgun daxil edilmeyib!");
}
