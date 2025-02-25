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
                   IzmenitiProfesora();
                    break;
                case "4":
                   UklonitiProfesora();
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

            System.Console.WriteLine("Unos prezimena profesora");
            string prezime = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unos datuma rodjenja");
            DateTime datumR = ClonsoleViewUtils.SafeDateTime(); 
           

            System.Console.WriteLine("Unos kontakt telefona");
            string telefon = ClonsoleViewUtils.SafeIntString();

            System.Console.WriteLine("Unos email-a profesora");
            string email = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite ulicu");
            string ulica = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite broj");
            string broj = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite grad");
            string grad = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite drzavu");
            string drzava = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unos Licne karte profesora");
            string licna = ClonsoleViewUtils.SafeIntString();

            System.Console.WriteLine("Unos zvanja profesora");
            string zvanje = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unos godina staza profesora");
            int godine = ClonsoleViewUtils.SafeInputInt();

            // Adresa adresa = new Adresa(ulica, broj, grad, drzava);

            int i = ClonsoleViewUtils.SafeInputInt();
            return new Profesor(ime, prezime, datumR, telefon, email,  ulica, broj, grad, drzava,licna, zvanje, godine, i);
        }

        private void IzmenitiProfesora()
        {
            int id = InputId();
            Profesor p = UnosProfesora();
            p.Id = id;
            Profesor updatedProfesor = _profesoriDao.UpdateProfesor(p);
            if (updatedProfesor == null)
            {
                System.Console.WriteLine("Nije pronadjen zahtevani profesor");
                return;
            }

            System.Console.WriteLine("Profesor je izmenjen");
        }
        private int InputId()
        {
            System.Console.WriteLine("Unesite id profesora zeljenog profesora: ");
            return ClonsoleViewUtils.SafeInputInt();


        }

        private void UklonitiProfesora()
        {
            int id = InputId();
            Profesor removedProfesor = _profesoriDao.RemoveProfesor(id);
            if (removedProfesor is null)
            {
                System.Console.WriteLine("Profesor nije pronadjen");
                return;
            }

            System.Console.WriteLine("Profesor je uklonjen");
        }

    }
}
