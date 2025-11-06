using System;

namespace Example
{
    internal class Program
    {

        static void Main(string[] args)
        {

            int a;
            int b;
            double x;
            double y;


            a = GetIntData("Input num1");
            b = GetIntData("Input num2");
            int result = Lab3_4.Task1(a, b);
            Console.WriteLine($"{result}");


            x = GetDoubleData("Input x");
            y = GetDoubleData("Input y");
            double result2 = Lab5_6.Task1(x, y);
            Console.WriteLine($"{result2}");


            Console.ReadLine();

        }
        //метод, который на вход принимает строку с сообщением для пользователя о том, что нужно ввести. Например "Input num1"
        public static int GetIntData(string inputMessage)
        {   //принятое сообщение выводится в консоль и пользователь вводит число или строку
            Console.WriteLine(inputMessage);
            //переменная, в которой будет храниться сообщение о возможной ошибке конвертации
            string message;
            //вызывается метод конвертации, который делает проверку на возмажность преобразования в int.
            //если не получилось, то возвращает сообщение об ощибке в переменную message
            int result = CheckInputData.ConvertDataToInt(Console.ReadLine(), out message);
            // в консоль выводится сообщение об ошибке, если ошибок не возникло - пустая строка
            Console.WriteLine(message);
            // из метода возвращается результат преобразования
            return result;
        }

        //метод, который на вход принимает строку с сообщением для пользователя о том, что нужно ввести. Например "Input num1"
        public static double GetDoubleData(string inputMessage)
        {   //принятое сообщение выводится в консоль и пользователь вводит число или строку
            Console.WriteLine(inputMessage);
            //переменная, в которой будет храниться сообщение о возможной ошибке конвертации
            string message;
            //вызывается метод конвертации, который делает проверку на возмажность преобразования в int.
            //если не получилось, то возвращает сообщение об ощибке в переменную message
            double result = CheckInputData.ConvertDataToInt(Console.ReadLine(), out message);
            // в консоль выводится сообщение об ошибке, если ошибок не возникло - пустая строка
            Console.WriteLine(message);
            // из метода возвращается результат преобразования
            return result;
        }
    }
}
