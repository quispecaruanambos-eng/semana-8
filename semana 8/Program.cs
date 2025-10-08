using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            do {
                Console.WriteLine("1.sumar");
                Console.WriteLine("2.restar");
                Console.WriteLine("3.multiplicar");
                Console.WriteLine("4.dividir");
                Console.WriteLine("5.salir");
                opcion = int.Parse(Console.ReadLine());//opcion = 1
                switch (opcion)
                {
                    case 1:sumar(); break;
                    case 2:
                        Console.WriteLine("ingrese el N° 1:");
                        int n1 = int.Parse(Console.ReadLine());
                        Console.WriteLine("ingrese el N° 2:");
                        int n2 = int.Parse(Console.ReadLine());
                        restar(n1,n2); break;

                    case 3:float R = multiplicar();// R = 25;
                        Console.WriteLine("la multiplicaicion es " + R);
                        break;
                    case 4:float D = dividir();// D = 2;
                        Console.WriteLine("la division es" + D);
                            break;
                    case 5: Console.WriteLine("saliendo.."); break;
                    default:Console.WriteLine("opcion no valida!");break;
                }
                Console.ReadKey();// esperar
            }while (opcion!=5);//  5 != 5 (false)
        }
        static void sumar() //pidan 2 numeros, por teclado, lo sumen y muestre el resultado
        {
            Console.WriteLine("ingrese el N° 1:");
            int n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el N° 2:");
            int n2 = int.Parse(Console.ReadLine());
            Console.WriteLine("la suma es " + (n1 + n2));
        }
        static void restar(float numero1 , float numero2) 
        {
            Console.WriteLine("la resta es " + (numero1 - numero2));
        }
        static float multiplicar() 
        {
            Console.WriteLine("ingrese el N° 1:");
            float n1 = float.Parse(Console.ReadLine());//n1=5
            Console.WriteLine("ingrese el N° 2:");
            float n2 = float.Parse(Console.ReadLine());//n2=5
            //resultado = 25
            float resultado = n1 * n2;
            return resultado; //siempre debe existir un return
        }
        static float dividir() 
        {
            Console.WriteLine("ingrese el N° 1:");
            float n1 = float.Parse(Console.ReadLine());//n1=4
            Console.WriteLine("ingrese el N° 2:");
            float n2 = float.Parse(Console.ReadLine());//n2=2
            //resultado = 8
            float resultado = n1 / n2;
            return resultado; //siempre debe existir un return
        }



    }
}
