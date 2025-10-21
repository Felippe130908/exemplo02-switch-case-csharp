using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exemplo02_cores
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //01° passo - declarar as variaveis
            string cor;

            //02 ° passo - entrada
            Console.Write("Digite uma cor em inglês: ");
            cor = Console.ReadLine().ToUpper();

            //03° passo - saida
            switch (cor)
            {
                case "GREEN":
                    Console.WriteLine("A tradução é VERDE");
                    break;

                case "BLUE":
                    Console.WriteLine("A tradução é AZUL");
                    break;

                case "RED":
                    Console.WriteLine("A tradução é VERMELHO");
                    break;

                case "YELLOW":
                    Console.WriteLine("A tradução é AMARELO");
                    break;

                default:
                    Console.WriteLine("Cor não identificada");
                    break;
            }



            Console.ReadKey();
        }
    }
}
