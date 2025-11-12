using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipoVariaveis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Value Type --Stack
            System.Boolean binario = false; // 1 byte
            System.Int16 numero1 = 1; // 2 byte
            System.Int32 numero2 = 2; // 4 byte
            System.Int64 numero3 = 3; // 8 byte
            System.Double numero4 = 1.5;

            System.Char c = 'a';
            System.String Nome = "Fulano";

            // Apelidos --Alias

            bool binario2 = true;
            short numero10;
            int numero11;
            long numero12;
            double numero13;

            char c1;
            string nome;
            Console.WriteLine(binario);

        }
    }
}
