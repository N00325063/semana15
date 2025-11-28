using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIBIBLIOTECA
{
    public class BIBLIOTECA15
    {
        int[,,] MatrizEjemplo = new int [10,10,10];
        int[,] Matriznumeros = new int[10,10];
        int[] Vectornumeros = new int [10];
        
        
        public void insertar() 
        {
            for (int i = 0; i < Matriznumeros.GetLength(0); i++)
            { 
             for (int j = 0; j< Matriznumeros.GetLength(1); j++)
             {
                    if (i == j)
                        Matriznumeros[i, j] = 1; 
             }

            }
        }
        public void mostrar() 
        {
            for (int i = 0; i < Matriznumeros.GetLength(0); i++)
            {
                for (int j = 0; j < Matriznumeros.GetLength(1); j++)
                {
                    if (i == j)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(Matriznumeros[i, j] + " ");
                        Console.ResetColor();
                    }
                    if (i != j)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(Matriznumeros[i, j] + " ");
                        Console.ResetColor();
                    }
                    
                  
                }
                Console.WriteLine();
            }
        }
        
    }
}
