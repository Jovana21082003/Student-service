using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.DAO;
using osisisi_projekat.Model;

namespace osisisi_projekat.Console
{
    public class IndeksConsoleView
    {
        private readonly IndeksDAO _indeksiDao;
        public IndeksConsoleView(IndeksDAO indeksiDao)
        {
            _indeksiDao = indeksiDao;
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
            System.Console.WriteLine("1: Prikazati sve indekse");
            System.Console.WriteLine("2: Dodati indeks");
            System.Console.WriteLine("3: Izmeniti indeks");
            System.Console.WriteLine("4: Ukloniti indeks");
            System.Console.WriteLine("0: Zatvoriti prozor");
        }

        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    PrikazatiIndekse();
                    break;
                case "2":
                    DodatiIndeks();
                    break;
                case "3":
                    IzmenitiIndeks();
                    break;
                case "4":
                    UklonitiIndeks();
                    break;
            }
        }

        private void PrikazatiIndekse()
        {
            IzlistatiIndekse(_indeksiDao.GetAllIndeksi());
        }

        private void IzlistatiIndekse(List<Indeks> indeksi)
        {
            System.Console.WriteLine("Indeksi: ");

            foreach (Indeks i in indeksi)
            {
                System.Console.WriteLine(i);
            }
        }

        private void DodatiIndeks()
        {
            Indeks i = UnosIndeksa();
            _indeksiDao.AddIndeks(i);
            System.Console.WriteLine("Indeks uspesno dodat");
        }

        private Indeks UnosIndeksa()
        {
            System.Console.WriteLine("Unesite smer:");
            string smer = ClonsoleViewUtils.SafeTwoLetterInput();

            System.Console.WriteLine("Unesite broja indeksa");
            string brInd= System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite godinu upisa");
            string godina = System.Console.ReadLine() ?? string.Empty;


           

            return new Indeks(smer, brInd, godina);
        }

        private void IzmenitiIndeks()
        {
            int id = InputId();
            Indeks i = UnosIndeksa();
            i.Id = id;
            Indeks updatedIndeks = _indeksiDao.UpdateIndeks(i);
            if (updatedIndeks == null)
            {
                System.Console.WriteLine("Nije pronadjen Indeks");
                return;
            }

            System.Console.WriteLine("Indeks je izmenjen");
        }

        private int InputId()
        {
            System.Console.WriteLine("Unesite id indeksa: ");
            return ClonsoleViewUtils.SafeInputInt();

        }

        private void UklonitiIndeks()
        {
            int id = InputId();
            Indeks removedIndeks = _indeksiDao.RemoveIndeks(id);
            if (removedIndeks is null)
            {
                System.Console.WriteLine("Indeks nije pronadjen");
                return;
            }

            System.Console.WriteLine("Indeks je uklonjen");
        }




    }
}
