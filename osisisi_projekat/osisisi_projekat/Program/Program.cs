using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.Console;
using osisisi_projekat.DAO;
using osisisi_projekat.Model;

namespace osisisi_projekat.Program
{

    class Program
    {
        static void Main(string[] args)
        {
            /* PredmetDAO predmeti = new PredmetDAO();
             PredmetConsolView view = new PredmetConsolView(predmeti);
             view.RunMenu();

             ProfesorDAO profesori = new ProfesorDAO();
             ProfesorConsoleView view1 = new ProfesorConsoleView(profesori);
             view1.RunMenu();

             AdresaDAO adrese = new AdresaDAO();
             AdresaConsoleView view2 = new AdresaConsoleView(adrese);
             view2.RunMenu();

               StudentDao studenti = new StudentDao();   
               StudentConsoleView view3 = new StudentConsoleView(studenti);
               view3.RunMenu();

             IndeksDAO indeksi = new IndeksDAO();
             IndeksConsoleView view4 = new IndeksConsoleView(indeksi);
             view4.RunMenu(); 



             KatedraDAO katedre = new KatedraDAO();
             KatedraConsoleView view5 = new KatedraConsoleView(katedre);
             view5.RunMenu();


            OcenaDAO ocene= new OcenaDAO();
             OcenaConsoleView view6 = new OcenaConsoleView(ocene);
             view6.RunMenu();

             StudentPredmetDAO studentPredmet = new StudentPredmetDAO();




             */


            ProfesorDAO profesorDAO = new ProfesorDAO();
            PredmetDAO predmetDAO = new PredmetDAO();

            // Kreiraj profesora
            Profesor profesor = new Profesor { Ime = "Marko", Prezime = "Markovic" };
            profesorDAO.AddProfesor(profesor);

            // Kreiraj predmet
            Predmet predmet = new Predmet { NazivPredmeta = "Matematika" };
            predmetDAO.AddPredmet(predmet);

            Predmet predmet1 = new Predmet { NazivPredmeta = "oisisi" };
            predmetDAO.AddPredmet(predmet1);

            // Dodaj predmet profesoru
            List<int> predmetIds = new List<int> { predmet.Id };
            profesorDAO.DodajPredmeteProfesoru(profesor.Id, predmetIds);
            List<int> predmet1Ids = new List<int> { predmet1.Id };
            profesorDAO.DodajPredmeteProfesoru(profesor.Id, predmet1Ids);


            // Ispis da vidimo šta se desilo
            Profesor profesorSaPredmetima = profesorDAO.GetProfesorById(profesor.Id);
            System.Console.WriteLine($"Profesor {profesorSaPredmetima.Ime} predaje sledeće predmete:");

            if (profesorSaPredmetima.getSpisakPredmeta().Any())
            {
                foreach (var p in profesorSaPredmetima.getSpisakPredmeta())
                {
                    System.Console.WriteLine($"- {p.NazivPredmeta}");
                }
            }
            else
            {
                System.Console.WriteLine("Profesor trenutno nema predmete.");
            }







        }

    }
}
