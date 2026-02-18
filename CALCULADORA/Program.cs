using System;

namespace PSeInt
{
    class calculadora
    {

        static void Main(string[] args)
        {
            double a=0;
            double b=0;
            int opcion;
            double resultado;
            do
            {
                Console.WriteLine("Calculadora");
                Console.WriteLine("1) Suma:");
                Console.WriteLine("2) Resta:");
                Console.WriteLine("3) Multiplicacion:");
                Console.WriteLine("4) Division:");
                Console.WriteLine("5) Modulo:");
                Console.WriteLine("6) Salir:");
                Console.WriteLine("Seleccione una Opcion (1-6)");
                opcion = int.Parse(Console.ReadLine());
                if (opcion >= 1 && opcion <= 5)
                {
                    Console.WriteLine("Ingrese primer numero:");
                    a = Double.Parse(Console.ReadLine());
                    Console.WriteLine("Ingrese segundo numero");
                    b = Double.Parse(Console.ReadLine());
                }
                switch (opcion)
                {
                    case 1:
                        resultado = a + b;
                        Console.WriteLine("El resultado de la suma es:" + resultado);
                        break;
                    case 2:
                        resultado = a - b;
                        Console.WriteLine("El resultado de la resta es:" + resultado);
                        break;
                    case 3:
                        resultado = a * b;
                        Console.WriteLine("El resultado de su multiplicacion es:" + resultado);
                        break;
                    case 4:
                        if (b != 0)
                        {
                            resultado = a / b;
                            Console.WriteLine("El resultado de su division es:" + resultado);
                        }
                        else
                        {
                            Console.WriteLine("Error: No se puede dividir por 0");
                        }
                        break;
                    case 5:
                        if (b != 0)
                        {
                            resultado = a % b;
                            Console.WriteLine("El resultado del modulo es:" + resultado);
                        }
                        else
                        {
                            Console.WriteLine("Error: No se puede calcular el modulo con una division de 0");
                        }
                        break;
                    case 6:
                        Console.WriteLine("Saliendo del Programa");
                        break;
                    default:
                        Console.WriteLine("Error: Opcion no valida");
                        return;
                }
                Console.ReadKey();
                Console.WriteLine("");

            } while (opcion != 6);
        }

    }

}