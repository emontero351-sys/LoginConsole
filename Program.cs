using System;
using System.ComponentModel.Design;


namespace LoginConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SISTEMA LOGIN");
            Console.WriteLine("INGRESE SU USUARIO");

            string usuario = Console.ReadLine();
            Console.WriteLine("INGRESE CONTRASENA: ");
            int password = int.Parse(Console.ReadLine());

            if ((usuario == "jperez") && (password == 123456))
            {
                Console.WriteLine("Bienvenido al Sistema");

            }
            else { Console.WriteLine("Error de acceso"); }


        }
    }
}
