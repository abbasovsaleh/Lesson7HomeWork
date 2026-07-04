// Console.Write("Enter a number: ");
// string input = Console.ReadLine();
// if (int.TryParse(input, out int number))
// {
//     for (int i = 0; i < number; i++)
//     {
//         for(int j=0;j<number;j++) Console.Write("*");
//         {
//             Console.WriteLine();
//         }
//     }
// }
// else
// {
//     Console.WriteLine("Invalid input");
// }

// Console.Write("1de 9a qeder vurma cedveli \n ");
// for (int i = 1; i <= 9; i++)
// {
//     for (int j = 1; j <= 9; j++)
//     {
//         Console.Write($"{j}*{i}={j*i}\t");
//     }
//     Console.WriteLine();
// }

// for (int i = 1; i <= 5; i++)
// {
//     for (int j = 1; j <= 5; j++) 
//     {
//         Console.Write(j+ " ");
//     }
//     Console.WriteLine();
// }



// Console.Write("Massivin olcusunu daxil edin: ");
// string input = Console.ReadLine();
// if (int.TryParse(input, out int olcu))
// {
//     int[] massiv = new int[olcu];
//     for (int i = 0; i < olcu; i++)
//     {
//         Console.Write("Massivin elementlerini daxil edin: ");
//         massiv[i] = int.Parse(Console.ReadLine());
//     }
//     Console.Write("\n Massivin elementleri:  ");
//     foreach (int element in massiv)
//     {
//         Console.Write(element + " ");   
//     }
//     Console.WriteLine();
// }
// else
// {
//     Console.WriteLine("Invalid input");
// }


// int[] massiv = [2, 3, 4, 5, 6, 7, 8, 9, 11, 24, 57, 79];
// int counter = 0;
// foreach (int number in massiv)
// {
//     if (number % 2 != 0)
//     {
//         counter++;
//     }
// }
// Console.WriteLine(counter);


// int[] massiv = { 3, 4, 5, 6, 7, 8, 9, 10, 25, 46 };
// double sum = 0;
// foreach(int numbers in massiv)
// {
//     sum += numbers;
// }
// double average = sum/massiv.Length;
// Console.WriteLine($"The average of all massiv is {average}");



// int[] massiv = { 23, 54, 567, 45, 29, 4647, 5, 64, 4321321, 43322 };
// int number=massiv[0];
// int number2 = massiv[0];
// for (int i = 0; i < massiv.Length; i++)
// {
//     if (massiv[i] > number)
//     {
//         number = massiv[i];
//     }
//     else if (massiv[i] < number2)
//     {
//         number2 = massiv[i];
//     }
// }
// Console.WriteLine($"En boyuk eded: {number} ,En kicik eded: {number2}");



// int[] massiv = { 3, 4, 5, 6, 7, 8, 9, 10, 25, 46 };
// int sum = 0;
// for(int i=0; i<massiv.Length; i++)
// {
//     sum += massiv[i];
// }
// Console.WriteLine(sum);


// int[] massiv = { -2, -5, -6, -24, 2, 345, 54322, 312, 435 };
// int counter = 0;
// for (int i = 0; i < massiv.Length; i++)
// {
//     if (massiv[i] < 0)
//     {
//         counter++;
//     }
// }
// Console.WriteLine($"Menfi ededlerin sayi: {counter}");

    
// int[] massiv = { -2, -5, -6, -24, 2, 345, 54322, 312, 435 };
// int counter = 0;
// foreach (int number in massiv)
// {
//     if (number < 0)
//     {
//         counter++;
//     }
// }
// Console.WriteLine(counter);

// int[] massiv = { 3, 4, 5, 6, 7, 8, 9, 10, 25, 46 };
// for (int i = massiv.Length - 1; i >= 0; i--)
// {
//     Console.Write(massiv[i]+ " ");
// }


// int[] massiv = { 3, 4, 5, 6, 7, 8, 9, 10, 25, 46 };
// int number1=

// object name = "Saleh";
// object number = 20;
// object price = 166.6;
// Console.WriteLine($"Name: {name} Number: {number} Price: {price}");


// object number=100;
// int realnumber=(int)number ;
// Console.WriteLine(realnumber);

// object name= 300;
// if (name is int number)
// {
//     Console.Write($"Deyer int-dir : {number}");
//     
// }
// else
// {
//     Console.Write($"Deyer int deyil");
// }


// object[] data = { 10, "Salam", 25, true, 100 };
// int sum = 0;
// foreach(object element in data)
// {
//     if(element is int number)
//     {
//         sum += number;
//     }
//    
// }
// Console.WriteLine(sum);

// for(int i=0; i<3; i++) {
//     for(int j=0; j<5; j++) Console.Write("*");
//     Console.WriteLine();
// }
//
// for(int i=1; i<=4; i++) {
//     for(int j=1; j<=i; j++) Console.Write("*");
//     Console.WriteLine();
// }


// string text="123a";
// bool success=int.TryParse(text,out int result);
// Console.WriteLine($"{success},{result}");

// int[] source={1,2,3};
// int[] target=source;
// target[0]=99;
// Console.WriteLine(source[0]);
// int[] arr1 = {1 ,10, 20, 30 };
// int[] arr2 = { 40, 50, 60 };
// arr1 = arr2;
// arr2[1] = 99;
// arr1[0] = 100;
// Console.WriteLine($"{arr1[1]} {arr2[0]}");

// int Change(int number)
// {
//     number++;
//     return number;
//     int x = 5;
//     x = Change(Change(x));
//     Console.WriteLine(x * x);
// }

// bool a = true;
// bool b = false;
// bool c = true;
// bool result = a || b && !c && b;
// Console. WriteLine(result);

// bool a = true;
// bool b = false;
// bool c = true;
// bool result = a || b && !c && b;
// Console. WriteLine(result);

// int Change(int number)
// {
//     number++;
//     return number;
// }
//
// int x = 5;
// x=Change(Change(x));
// Console.WriteLine(x*x);

// string text = "123a";
// bool success = int.TryParse(text, out int result);
// Console.WriteLine($"{success}, {result}");

int x = 18;
if (x % 2 == 0)
    Console.WriteLine("A");
else if (x % 3 == 0)
    Console. WriteLine("B");
else if (x % 6 == 0)
    Console. WriteLine("C");
else
    Console.WriteLine("D");
Console. WriteLine("E");