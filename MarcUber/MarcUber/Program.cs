using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarcUber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opção;
            int[] valor;
            valor = new int[10];
            int i;
            int[] comissão;
            
            do
            {
                Console.Write("Qual opção você deseja (0 a 4): ");
                opção = int.Parse(Console.ReadLine());


                if (opção == 1)
                {
                    do
                    {
                        Console.Write("Digite o número da moto (1 a 10): ");
                        i = int.Parse(Console.ReadLine());

                    }
                    while (i < 1 || i >=10);

                    Console.Write("Digite o valor que ele recebeu: ");
                    valor[i] += int.Parse(Console.ReadLine());
                    
                }


                if (opção == 2)
                {
                    for (i =1; i < 11; i++)
                    {
                        Console.WriteLine("Moto: {0} - R$ {1}", i, valor[i]);
                    }
                    Console.WriteLine("Total: R${0}", valor);
                    Console.Write(valor);
                }


                if (opção == 3)
                {
                    for (i = 1; i <= 10; i++)
                    {
                        Console.WriteLine("Moto: {0} - R$ {1}", i, valor[i]);
                    }


                }
                if (opção == 4)
                    {  } 

                
                 







            }
            while (opção != 0);

        }
    }
}
