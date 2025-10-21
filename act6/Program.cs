using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act6
{
    internal class Program
    {
        private static Boolean login(string user, string password)
        {
          
            if (user == "usuario2DAM" && password == "pass2DAM")
            {
               return true;
            }
            else
            {  
            return false;
            }  
        }
        static void Main(string[] args)
        {
            int contador = 0;
            do
            {
                Console.WriteLine("Escribe el usuario:");
                string usuar = Console.ReadLine();
                Console.WriteLine("Escribe la contraseña:");
                string contra = Console.ReadLine();
                Boolean accedido= login(usuar, contra);
                if (accedido)
                {
                    Console.WriteLine("Ha accedido al programa");
                    break;
                }
                else
                {
                    Console.WriteLine("Usuario o contraseña erroneos");
                }
                contador++;

            } while (contador != 3);
            if (contador == 3)
            {
                Console.WriteLine("Ha superado el numero de intentos");
            }

        }
    }
}
