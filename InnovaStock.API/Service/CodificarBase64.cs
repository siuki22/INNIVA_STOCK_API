using System;
using System.Text;

namespace DecodificarBase64
{
    class Program
    {
        static void Main(string[] args)
        {
            string base64 = Console.ReadLine();

            try
            {
                byte[] bytes = Convert.FromBase64String(base64);

                string texto = Encoding.UTF8.GetString(bytes);

                Console.WriteLine("\nResultado decodificado:");
                Console.WriteLine(texto);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: la cadena no es Base64 válida.");
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nPresiona una tecla para salir...");
            Console.ReadKey();
        }
    }
}
