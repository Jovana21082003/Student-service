using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.DAO;
using osisisi_projekat.Model;

namespace osisisi_projekat.Console
{
    public class ProfesorConsoleView
    {
        private readonly ProfesorDAO _profesoriDao;
        public ProfesorConsoleView(ProfesorDAO profesoriDao)
        {
            _profesoriDao = profesoriDao;
        }

        public void RunMenu()
        {
            while (true)
            {
                ShowMenu();
                string userInput = System.Console.ReadLine() ?? "0";
                if (userInput == "0") break;
                HandleMenuInput(userInput);
            }
        }

        private void ShowMenu()
        {
            System.Console.WriteLine("\nPrikazati opciju: ");
            System.Console.WriteLine("1: Prikazati sve profesore");
            System.Console.WriteLine("2: Dodati profesora");
            System.Console.WriteLine("3: Izmeniti profesora");
            System.Console.WriteLine("4: Ukloniti profesora");
            System.Console.WriteLine("0: Zatvoriti prozor");
        }

        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    PrikazatiProfesore();
                    break;
                case "2":
                    DodatiProfesora();
                    break;
                case "3":
                   // IzmenitiProfesora();
                    break;
                case "4":
                   // UklonitiProfesora();
                    break;
            }
        }

        private void PrikazatiProfesore()
        {
            IzlistatiProfesore(_profesoriDao.GetAllProfesori());
        }

        private void IzlistatiProfesore(List<Profesor> profesori)
        {
            System.Console.WriteLine("Profesori: ");
            string header = $"ID {"",6} | Ime {"",21} | Prezime {"",21} | Profesor {"",21}| Datum Rodjenja {"",21} | Kontakt telefon {"",26}| Email {"",26}| Broj Licne {"",26} | Zvanje {"",26}| Godine Staza {"",26}";
            System.Console.WriteLine(header);
            foreach (Profesor v in profesori)
            {
                System.Console.WriteLine(v);
            }
        }

        private void DodatiProfesora()
        {
            Profesor p = UnosProfesora();
            _profesoriDao.AddProfesor(p);
            System.Console.WriteLine("Profesor dodat");
        }

        private Profesor UnosProfesora()
        {
            System.Console.WriteLine("Unos imena profesora");
            string ime = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unos imena profesora");
            string prezime = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unos datuma rodjenja");
            string datum = System.Console.ReadLine() ?? string.Empty;
            DateTime datumR = DateTime.Parse(datum);

            System.Console.WriteLine("Unos kontakt telefona");
            string telefon = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unos email-a profesora");
            string email = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unos Licne karte profesora");
            string licna = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unos zvanja profesora");
            string zvanje = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unos goina staza profesora");
            int godine = ClonsoleViewUtils.SafeInputInt();




            return new Profesor();
        }
    }
}
