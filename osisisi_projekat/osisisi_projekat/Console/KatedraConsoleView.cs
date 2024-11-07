using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.DAO;
using osisisi_projekat.Model;

namespace osisisi_projekat.Console
{
    public class KatedraConsoleView
    {
        private readonly KatedraDAO _katedreDao;
        public KatedraConsoleView(KatedraDAO katedreDao)
        {
            _katedreDao = katedreDao;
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
            System.Console.WriteLine("1: Prikazati sve katedre");
            System.Console.WriteLine("2: Dodati katedru");
            System.Console.WriteLine("3: Izmeniti katedru");
            System.Console.WriteLine("4: Ukloniti katedru");
            System.Console.WriteLine("0: Zatvoriti prozor");
        }

        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    PrikazatiKatedru();
                    break;
                case "2":
                    DodatiKatedru();
                    break;
                case "3":
                    IzmenitiKatedru();
                    break;
                case "4":
                    UklonitiKatedru();
                    break;
            }
        }

        private void PrikazatiKatedru()
        {
            IzlistatiKatedre(_katedreDao.GetAllKatedre());
        }

        private void IzlistatiKatedre(List<Katedra> katedre)
        {
            System.Console.WriteLine("Katrede: ");

            foreach (Katedra k in katedre)
            {
                System.Console.WriteLine(k);
            }
        }

        private void DodatiKatedru()
        {
            Katedra k = UnosKatedre();
            _katedreDao.AddKatedra(k);
            System.Console.WriteLine("Katedra dodata");
        }

        private Katedra UnosKatedre()
        {
            System.Console.WriteLine("Unesi sifru:");
            string sifra = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesi naziv");
            string naziv = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesi sefa");
            string sef = System.Console.ReadLine() ?? string.Empty;


            

            return new Katedra(sifra, naziv, sef);
        }

        private void IzmenitiKatedru()
        {
            int id = InputId();
            Katedra k = UnosKatedre();
            k.Id = id;
            Katedra updatedKatedra = _katedreDao.UpdateKatedra(k);
            if (updatedKatedra == null)
            {
                System.Console.WriteLine("Nije pronadjen zahtevana katedra");
                return;
            }

            System.Console.WriteLine("Katedra je izmenjena");
        }

        private int InputId()
        {
            System.Console.WriteLine("Unesite id zeljene katedre: ");
            return ClonsoleViewUtils.SafeInputInt();

        }

        private void UklonitiKatedru()
        {
            int id = InputId();
            Katedra removedKatedra = _katedreDao.RemoveKatedra(id);
            if (removedKatedra is null)
            {
                System.Console.WriteLine("Katedra nije pronadjena");
                return;
            }

            System.Console.WriteLine("Katedraa je uklonjena");
        }
    }
}
