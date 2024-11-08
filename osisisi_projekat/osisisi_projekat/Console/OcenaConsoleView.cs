using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.DAO;
using osisisi_projekat.Model;

namespace osisisi_projekat.Console
{
    public class OcenaConsoleView
    {

        private readonly OcenaDAO _oceneDao;
        public OcenaConsoleView(OcenaDAO oceneDao)
        {
            _oceneDao = oceneDao;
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
            System.Console.WriteLine("1: Prikazati sve ocene");
            System.Console.WriteLine("2: Dodati ocenu");
            System.Console.WriteLine("3: Izmeniti ocenu");
            System.Console.WriteLine("4: Ukloniti ocenu");
            System.Console.WriteLine("0: Zatvoriti prozor");
        }

        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    PrikazatiOcenu();
                    break;
                case "2":
                    DodatiOcenu();
                    break;
                case "3":
                    IzmenitiOcenu();
                    break;
                case "4":
                    UklonitiOcenu();
                    break;
            }
        }

        private void PrikazatiOcenu()
        {
            IzlistatiOcene(_oceneDao.GetAllOcene());
        }

        private void IzlistatiOcene(List<OcenaNaIspitu> ocene)
        {
            System.Console.WriteLine("Ocene: ");

            foreach (OcenaNaIspitu o in ocene)
            {
                System.Console.WriteLine(o);
            }
        }

        private void DodatiOcenu()
        {
            OcenaNaIspitu o = UnosOcene();
            _oceneDao.AddOcena(o);
            System.Console.WriteLine("Ocena dodata");
        }

        private OcenaNaIspitu UnosOcene()
        {
            System.Console.WriteLine("Unesi studenta:");
            string studenti = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesi predmet");
            string predmet = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesi ocenu");
            int ocena = ClonsoleViewUtils.SafeGradeInput();

            System.Console.WriteLine("Unesi datum ispita");
            DateTime datum = ClonsoleViewUtils.SafeDateTime();


            return new OcenaNaIspitu(studenti, predmet, ocena, datum );
        }

        private void IzmenitiOcenu()
        {
            int id = InputId();
            OcenaNaIspitu o = UnosOcene();
            o.Id = id;
            OcenaNaIspitu updatedOcena = _oceneDao.UpdateOcena(o);
            if (updatedOcena == null)
            {
                System.Console.WriteLine("Nije pronadjen zahtevana ocena");
                return;
            }

            System.Console.WriteLine("Ocena je izmenjena");
        }

        private int InputId()
        {
            System.Console.WriteLine("Unesite id zeljene katedre: ");
            return ClonsoleViewUtils.SafeInputInt();

        }

        private void UklonitiOcenu()
        {
            int id = InputId();
            OcenaNaIspitu removedOcena = _oceneDao.RemoveOcena(id);
            if (removedOcena is null)
            {
                System.Console.WriteLine("Ocena nije pronadjena");
                return;
            }

            System.Console.WriteLine("Ocena je uklonjena");
        }






    }
}
