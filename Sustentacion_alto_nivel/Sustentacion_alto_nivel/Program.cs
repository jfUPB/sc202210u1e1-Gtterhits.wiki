using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sustentacion_alto_nivel
{
    class Program
    {
        static void Main(string[] args)
        {
            //Cargar pixeles 
            int R0 = 8192; // RAM[0]=8192
            int R1 = 8192; // RAM[1]=8192

            int *j = 16384; // ref. a direccion del SCREEN en la memoria RAM

            READKBDF:
                int R24576 = int.Parse(Console.ReadLine()); //ref. a RAM[24576] o KBD = output teclado
                int Button_f = 70;
                int Output_kbd = R24576 - Button_f; //si el output teclado es 70 osea 'f', entonces salta y dibuja los pixeles de negro
                if (Output_kbd == 0)
                    goto DRAWBLACK;
                else
                    goto READKBDF;

            DRAWBLACK:
                if (R0 <= 0) //si RAM[0]<=0, error y salta al final
                    goto END;
                else
                {
                    for (int i = R0; i > 0; i--)
                    {
                        *j = -1; //pone RAM[j]=-1   
                        j = j + 1; //siguiente direccion
                    }
                }

            READKBDC:
                R24576 = int.Parse(Console.ReadLine()); //ref. a RAM[24576] o KBD = output teclado
                int Button_c = 67;
                Output_kbd = R24576 - Button_c; //si el output teclado es 67 osea 'c', entonces salta y dibuja los pixeles de negro
                if (Output_kbd == 0)
                    goto DRAWWHITE;
                else
                    goto READKBDC;
 
            DRAWWHITE:
                if (R1 <= 0) //si RAM[1]<=0, error y salta al final
                    goto END;
                else
                {
                    for (int i = R1; i > 0; i--)
                    {
                        *j = 0; //pone RAM[j]=0   
                        j = j + 1; //siguiente direccion
                    }
                }
                goto READKBDF;

            END:
                goto END;

        }
    }
}
