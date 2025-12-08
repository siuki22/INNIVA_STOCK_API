using System;
using System.Text;

namespace DecodificarBase64
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Introduce la cadena Base64:");
            string base64 = Console.ReadLine();

            try
            {
                // Convertir Base64 a bytes
                byte[] bytes = Convert.FromBase64String(base64);

                // Convertir bytes a texto normal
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
