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
            Semestar semestar = ClonsoleViewUtils.SafeSemestar();
            Semestar semestar1;
            if (semestar.ToString() == "LETNJI")
            {
                semestar1 = (Semestar)0;
            }
            else semestar1 = (Semestar)1;

            System.Console.WriteLine("Unos imena i prezimena profesora");
            string profesor = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unos godine studiranja");
            GodinaStudiranja godina = ClonsoleViewUtils.SafeGodina();
            GodinaStudiranja _godina = 0;
            if (godina.ToString() == "PRVA")
            {
                _godina = (GodinaStudiranja) 0;
            }
            else if (godina.ToString() == "DRUGA")
            {
                _godina = (GodinaStudiranja)1;
            }
            else if (godina.ToString() == "TRECA")
            {
                _godina = (GodinaStudiranja)2;
            }
            else _godina = (GodinaStudiranja)3;

            System.Console.WriteLine("Unos broja ESPB poena");
            int broj = ClonsoleViewUtils.SafeInputInt();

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
            System.Console.WriteLine("Unesite id zeljenog predmeta: ");
            return ClonsoleViewUtils.SafeInputInt();
            
            
        }

        private void UklonitiPredmet()
        {
            int id = InputId();
            Predmet removedPredmet = _predmetiDao.RemovePredmet(id);
            if (removedPredmet is null)
            {
                System.Console.WriteLine("Predmet nije pronadjen");
                return;
            }

            System.Console.WriteLine("Predmet je uklonjen");
        }

    }
}
