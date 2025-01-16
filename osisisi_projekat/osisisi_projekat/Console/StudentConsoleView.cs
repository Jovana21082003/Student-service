using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.DAO;
using osisisi_projekat.Model;

namespace osisisi_projekat.Console
{
    public class StudentConsoleView
    {

        private readonly StudentDao _studentiDao;

        public StudentConsoleView(StudentDao studentiDao)
        {
            _studentiDao = studentiDao;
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
            System.Console.WriteLine("1: Prikazati sve studente");
            System.Console.WriteLine("2: Dodati studenta");
            System.Console.WriteLine("3: Izmeniti studenta");
            System.Console.WriteLine("4: Ukloniti studenta");
            System.Console.WriteLine("0: Zatvoriti prozor");

        }
        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    PrikazatiStudenta();
                    break;
                case "2":
                    DodatiStudenta();
                    break;
                case "3":
                    IzmenitiStudenta();
                    break;
                case "4":
                    UklonitiStudenta();
                    break;
            }
        }

        private void PrikazatiStudenta()
        {

            IzlistatiStudente(_studentiDao.GetAllStudenti());

        }

        private void IzlistatiStudente(List<Student> studenti)
        {

            System.Console.WriteLine("Studenti: ");

            foreach (Student s in studenti)
            {
                System.Console.WriteLine(s);
            }

        }

        private void DodatiStudenta()
        {
            Student s = UnosStudenta();
            _studentiDao.AddStudent(s);
            System.Console.WriteLine("Student je dodat");
        }

        private Student UnosStudenta()
        {

            System.Console.WriteLine("Unesite ime studenta ");
            string ime = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite prezime studenta ");
            string prezime = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite datum rodjenja");
            DateTime dat = ClonsoleViewUtils.SafeDateTime();

            System.Console.WriteLine("Unesite ulicu");
            string ulica = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite broj");
            string broj = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite grad");
            string grad = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite drzavu");
            string drzava = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite kontakt telefona");
            string telefon = ClonsoleViewUtils.SafeIntString();


            System.Console.WriteLine("Unesite email");
            string email = System.Console.ReadLine() ?? string.Empty;


            System.Console.WriteLine("Unesite smer studiranja");
            string smer = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite broj upisa");
            string brojUpisa = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite godina upisa");
            string godinaUpisa = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite status finansiranja");
            Status status = ClonsoleViewUtils.SafeStatus();
            Status _statusStudiranja = 0;
            if (status.ToString() == "BUDZET")
            {
                _statusStudiranja = (Status)0;
            }
            else _statusStudiranja = (Status)1;

            System.Console.WriteLine("Unos godine studiranja");
            GodinaStudiranja godina = ClonsoleViewUtils.SafeGodina();
            GodinaStudiranja _trenutnaGodina = 0;
            if (godina.ToString() == "PRVA")
            {
                _trenutnaGodina = (GodinaStudiranja)0;
            }
            else if (godina.ToString() == "DRUGA")
            {
                _trenutnaGodina = (GodinaStudiranja)1;
            }
            else if (godina.ToString() == "TRECA")
            {
                _trenutnaGodina = (GodinaStudiranja)2;
            }
            else _trenutnaGodina = (GodinaStudiranja)3;


          
            return new Student(ime, prezime, dat, telefon, email, ulica, broj, grad, drzava, smer, brojUpisa, godinaUpisa, godina, _statusStudiranja);

        }

        private void IzmenitiStudenta()
        {
            int id = InputId();
            Student s = UnosStudenta();
            s.Id = id;
            Student updatedStudent = _studentiDao.UpdateStudent(s);
            if (updatedStudent == null)
            {
                System.Console.WriteLine("Nije pronadjen zahtevani student");
                return;
            }

            System.Console.WriteLine("Student je izmenjen");
        }
        private int InputId()
        {
            System.Console.WriteLine("Unesite id studenta:");
            return ClonsoleViewUtils.SafeInputInt();


        }

        private void UklonitiStudenta()
        {
            int id = InputId();
            Student removedStudent = _studentiDao.RemoveStudent(id);
            if (removedStudent is null)
            {
                System.Console.WriteLine("Student nije pronadjen");
                return;
            }

            System.Console.WriteLine("Student je uklonjen");
        }




    }
}
