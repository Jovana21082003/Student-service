using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace osisisi_projekat.Console
{
    static class ClonsoleViewUtils
    {
        public static int SafeInputInt()
        {
            int input;

            string rawInput = System.Console.ReadLine() ?? string.Empty;

            while (!int.TryParse(rawInput, out input))
            {
                System.Console.WriteLine("Nje dobro unet broj: ");

                rawInput = System.Console.ReadLine() ?? string.Empty;
            }

            return input;
        }

        public static DateTime SafeDateTime()
        {
            DateTime datum;

            string rawInput = System.Console.ReadLine() ?? string.Empty;

            while(!DateTime.TryParse(rawInput, out datum))
            {
                System.Console.WriteLine("Nje dobro unet datum: ");
                rawInput = System.Console.ReadLine() ?? string.Empty;
            }

            return datum;

        }
    }
}
