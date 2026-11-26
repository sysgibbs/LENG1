```CSharp

using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}

int number;
number =  1;

int Number = 53;

const float PI = 3.14f; // float
decimal account = 232.23m;


Console.WriteLine(PI);

* Overflow

byte num = 255;
num += 1;
Console.WriteLine(num);

try{

checked{
    byte number = 255;
    number += 1;
}
}

catch (OverflowException){
    Console.WriteLine("The number overflowed.");
}

//* You may actually ise short instead of byte if you know it will overflow
short number = 255;
number +=1;
Console.WriteLine(number);

    byte number = 4;
            int count  = 5;
            float totalPrice = 20.95f;
            Console.WriteLine(totalPrice);

    namespace Variables
{
    class Program{
        static void Main(string[] args){

            var number = 4;
            var count  = 5;
            var totalPrice = 20.95f;
            var character = 'A';
            var person = "German";
            var isLiving = 31.43m;


            // Console.WriteLine(number);
            // Console.WriteLine(count);
            // Console.WriteLine(totalPrice);
            // Console.WriteLine(character);
            // Console.WriteLine(person);
            Console.WriteLine($"{isLiving} is a: {isLiving.GetType().Name}");

        }
    }
}


////



namespace MaxValues{
    class Program{
        static void Main(string[] args){
            Console.WriteLine("{0} / {1}", decimal.MinValue, decimal.MaxValue);
            Console.WriteLine("{0} / {1}", double.MinValue, double.MaxValue);
            Console.WriteLine("{0} / {1}", float.MinValue, float.MaxValue);
            Console.WriteLine("{0} / {1}", int.MinValue, int.MaxValue);
            Console.WriteLine("{0} / {1}", byte.MinValue, byte.MaxValue);
        }
    }
}


//  Implicit data type converetion since int is less than any other num value
///  byte  → short → int → long → float → double
/// byte → short → int → long → float → double
/// char  → int   → long → float → double

        int myInt = 9;
        float myConvertionTo = myInt;
        Console.WriteLine($"{myInt} is a: {myConvertionTo.GetType().Name}");


// Explicit data type convertion, woks as follows

        float myFloat = 9.4f;
        int myConvertion  = (int)myFloat;
        Console.WriteLine($"{myFloat} is a: {myConvertion.GetType().Name}");



/// Convertir de numero a string y viceversa:

int miNumero = 43;
string miString = Convert.ToString(miNumero);
Console.WriteLine($"{miString} es un {miString.GetType().Name}");

///


string miCadena = "23232";
int miNumero = Convert.ToInt32(miCadena);
Console.WriteLine($"{miNumero} es un {miNumero.GetType().Name}");

//

         try
            {

            string str = "true";
            bool isValid = Convert.ToBoolean(str);
            Console.WriteLine(isValid.GetType());

            }
            catch (OverflowException)
            {
                Console.WriteLine("The number could not be converted to a byte");
            }


            namespace TypeConversion
{
    class Program
    {
        static void Main(string[] args)
        {

   var num1 = 10;
   var num2 = 2;
   var result = (float)num1 / (float)num2;

   Console.WriteLine(result);

        }
    }
}




```
