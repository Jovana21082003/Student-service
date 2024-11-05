using osisisi_projekat.DAO;
using osisisi_projekat.Model;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters;

namespace osisisi_projekat.Console
{
    public class PredmetConsolView
    {
        private readonly PredmetDAO _predmetiDao;
        public PredmetConsolView(PredmetDAO predmetiDao)
        {
            _predmetiDao = predmetiDao;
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
            System.Console.WriteLine("1: Prikazati sve predmete");
            System.Console.WriteLine("2: Dodati predmet");
            System.Console.WriteLine("3: Izmeniti predmet");
            System.Console.WriteLine("4: Ukloniti predmet");
            System.Console.WriteLine("5: Prikazati predmete");
            System.Console.WriteLine("0: Zatvoriti prozor");
        }

        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    PrikazatiPredmete();
                    break;
                case "2":
                    DodatiPredmet();
                    break;
                case "3":
                    IzmenitiPredmet();
                    break;
                case "4":
                    UklonitiPredmet();
                    break;
            }
        }

        private void PrikazatiPredmete()
        {
            IzlistatiPredmeti(_predmetiDao.GetAllPredmeti());
        }

        private void IzlistatiPredmeti(List<Predmet>predmeti)
        {
            System.Console.WriteLine("Predmeti: ");
            string header = $"ID {"",6} | Naziv {"",21} | Semestar {"",21} | Profesor {"",21}| Godina Studiranja {"",21} | ESPB poeni {"",26}";
            System.Console.WriteLine(header);
            foreach (Predmet v in predmeti)
            {
                System.Console.WriteLine(v);
            }
        }

        private void DodatiPredmet()
        {
            Predmet p = UnosPredmeta();
            _predmetiDao.AddPredmet(p);
            System.Console.WriteLine("Predmet dodat");
        }

        private Predmet UnosPredmeta()
        {
            System.Console.WriteLine("Unos imena predmeta");
            string name = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unos sifre predmeta");
            string sifra = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unos semestra studiranja ");
            //Treba da natera korisnika da unese ili letnji ili zimski semestar
            string semestar = System.Console.ReadLine();
            Semestar semestar1;
            if (semestar == "LETNJI")
            {
                semestar1 = (Semestar)0;
            }
            else semestar1 = (Semestar)1;

            System.Console.WriteLine("Unos imena i prezimena profesora");
            string profesor = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unos godine studiranja");
            string godina = System.Console.ReadLine() ?? string.Empty;
            GodinaStudiranja _godina = 0;
            if (godina == "PRVA")
            {
                _godina = (GodinaStudiranja) 0;
            }
            else if (godina == "DRUGA")
            {
                _godina = (GodinaStudiranja)1;
            }
            else if (godina == "TRECA")
            {
                _godina = (GodinaStudiranja)2;
            }
            else _godina = (GodinaStudiranja)3;

            System.Console.WriteLine("Unos broja ESPB poena");
            int broj = 10;
            //UVESTI OGRANICENJA ZA BROJ

            return new Predmet(sifra,name, semestar1, profesor, _godina, broj);
        }

        private void IzmenitiPredmet()
        {
            int id = InputId();
            Predmet predmet = UnosPredmeta();
            predmet.Id = id;
            Predmet updatedPredmet = _predmetiDao.UpdatePredmet(predmet);
            if (updatedPredmet == null)
            {
                System.Console.WriteLine("Nije pronadjen zahtevani predmet");
                return;
            }

            System.Console.WriteLine("Predmet je izmenjen");
        }

        private int InputId()
        {
            System.Console.WriteLine("Enter vehicle id: ");
            // return ConsoleViewUtils.SafeInputInt();
            //TREBA UVESTI PROVERU
            return 0;
        }

        private void UklonitiPredmet()
        {
            int id = InputId();
            Predmet removedVehicle = _predmetiDao.RemovePredmet(id);
            if (removedVehicle is null)
            {
                System.Console.WriteLine("Vehicle not found");
                return;
            }

            System.Console.WriteLine("Vehicle removed");
        }

    }
}
