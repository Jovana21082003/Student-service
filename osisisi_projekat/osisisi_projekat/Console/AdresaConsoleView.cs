using osisisi_projekat.DAO;
using osisisi_projekat.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace osisisi_projekat.Console
{
    public class AdresaConsoleView
    {
        private readonly AdresaDAO _adreseDao;
        public AdresaConsoleView(AdresaDAO adreseDao)
        {
            _adreseDao = adreseDao;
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
            System.Console.WriteLine("1: Prikazati sve adrese");
            System.Console.WriteLine("2: Dodati adresu");
            System.Console.WriteLine("3: Izmeniti adresu");
            System.Console.WriteLine("4: Ukloniti adresu");
            System.Console.WriteLine("0: Zatvoriti prozor");
        }

        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    PrikazatiAdresu();
                    break;
                case "2":
                    DodatiAdresu();
                    break;
                case "3":
                    IzmenitiAdresu();
                    break;
                case "4":
                    UklonitiAdresu();
                    break;
            }
        }

        private void PrikazatiAdresu()
        {
            IzlistatiAdrese(_adreseDao.GetAllAdrese());
        }

        private void IzlistatiAdrese(List<Adresa> adrese)
        {
            System.Console.WriteLine("Adrese: ");

            foreach (Adresa v in adrese)
            {
                System.Console.WriteLine(v);
            }
        }

        private void DodatiAdresu()
        {
            Adresa a = UnosAdrese();
            _adreseDao.AddAdresa(a);
            System.Console.WriteLine("Adresa dodat");
        }

        private Adresa UnosAdrese()
        {
            System.Console.WriteLine("Unos ulice");
            string ulica = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unos broja");
            string broj = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unos grada");
            string grad = System.Console.ReadLine() ?? string.Empty;


            System.Console.WriteLine("Unos drzave");
            string drzava = System.Console.ReadLine() ?? string.Empty;

           return new Adresa(ulica, broj, grad, drzava);
        }

        private void IzmenitiAdresu()
        {
            int id = InputId();
            Adresa a = UnosAdrese();
            a.Id = id;
            Adresa updatedAdresa = _adreseDao.UpdateAdresa(a);
            if (updatedAdresa == null)
            {
                System.Console.WriteLine("Nije pronadjen zahtevana Adresa");
                return;
            }

            System.Console.WriteLine("Adresa je izmenjen");
        }

        private int InputId()
        {
            System.Console.WriteLine("Unesite id zeljene adrese: ");
            return ClonsoleViewUtils.SafeInputInt();

        }

        private void UklonitiAdresu()
        {
            int id = InputId();
            Adresa removedAdresa = _adreseDao.RemoveAdresa(id);
            if (removedAdresa is null)
            {
                System.Console.WriteLine("Adresa nije pronadjen");
                return;
            }

            System.Console.WriteLine("Adresa je uklonjen");
        }
    }
}
