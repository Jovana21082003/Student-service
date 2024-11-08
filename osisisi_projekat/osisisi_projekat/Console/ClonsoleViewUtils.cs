using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.Model;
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

        public static Semestar SafeSemestar()
        {
            Semestar s;

            string rawInput = System.Console.ReadLine() ?? string.Empty;

            while (!Enum.TryParse(rawInput, out s))
            {
                System.Console.WriteLine("Nje dobro unet semestar. Molimo Vas da unesete semestar (LETNJI ili ZIMSKI): ");
                rawInput = System.Console.ReadLine() ?? string.Empty;
            }

            return s;

        }

        public static GodinaStudiranja SafeGodina()
        {
            GodinaStudiranja g;

            string rawInput = System.Console.ReadLine() ?? string.Empty;

            while (!Enum.TryParse(rawInput, out g))
            {
                System.Console.WriteLine("Nje dobro uneta godina. Molimo Vas da unesete godina (PRVA ili DRUGA ili TRECA ili CETVRTA): ");
                rawInput = System.Console.ReadLine() ?? string.Empty;
            }

            return g;

        }

        public static Status SafeStatus() {

            Status s;

            string rawInput = System.Console.ReadLine() ?? string.Empty;

            while (!Enum.TryParse(rawInput, out s))
            {
                System.Console.WriteLine("Nje dobro unet status studiranja. Molimo Vas da unesete nacin finansiranja (BUDZET ili SAMOFINANSIRANJE): ");
                rawInput = System.Console.ReadLine() ?? string.Empty;
            }

            return s;


        }

        public static double SafeInputDouble()
        {
            double input;

            string rawInput = System.Console.ReadLine() ?? string.Empty;

            while (!double.TryParse(rawInput, out input))
            {
                System.Console.WriteLine("Uneti broj nije validan. Molimo pokušajte ponovo:");

                rawInput = System.Console.ReadLine() ?? string.Empty;
            }

            return input;
        }

        public static string SafeTwoLetterInput() //provera za indekse mora 2 slova npr RA
        {
            string input;

            
            input = System.Console.ReadLine() ?? string.Empty;

            // Provera da li unos ima tačno 2 slova
            while (input.Length != 2 || !input.All(char.IsLetter))
            {
                System.Console.WriteLine("Unos nije validan. Molimo Vas da unesete tačno dva slova.");
                input = System.Console.ReadLine() ?? string.Empty;
            }

            return input;
        }

        public static int SafeGradeInput() // da ocena bude izmedju 6 i 10
        {
            int grade;

            string input = System.Console.ReadLine() ?? string.Empty;

            
            while (!int.TryParse(input, out grade) || grade < 6 || grade > 10)
            {
                System.Console.WriteLine("Unos nije validan. Molimo Vas da unesete ocenu između 6 i 10.");
                input = System.Console.ReadLine() ?? string.Empty;
            }

            return grade;
        }

        public static string SafeIntString() // da se u licnoj karti i u broju telefona nalze samo brojevi
        {

            string input = System.Console.ReadLine() ?? string.Empty;
            bool _sviBrojevi =input.All(char.IsDigit);


            while (!_sviBrojevi)
            {
                System.Console.WriteLine("Unos nije validan. Molimo Vas da unesete pravilan unos, samo brojevi mogu da se nalaze u unosu");
                input = System.Console.ReadLine() ?? string.Empty;
                _sviBrojevi = input.All(char.IsDigit); // Ažuriramo proveru

            }

            return input;
        }




    }
}
