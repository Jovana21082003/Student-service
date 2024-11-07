using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.Console;
using osisisi_projekat.DAO;

namespace osisisi_projekat.Program
{

    class Program
    {
        static void Main(string[] args)
        {
            //PredmetDAO predmeti = new PredmetDAO();
            //PredmetConsolView view = new PredmetConsolView(predmeti);
            //view.RunMenu();

            // ProfesorDAO profesori = new ProfesorDAO();
            //ProfesorConsoleView view1 = new ProfesorConsoleView(profesori);
            //view1.RunMenu();

            //ProfesorDAO profesori = new ProfesorDAO();
            //ProfesorConsoleView view1 = new ProfesorConsoleView(profesori);
            //view1.RunMenu();

            /*  StudentDao studenti = new StudentDao();   
              StudentConsoleView view = new StudentConsoleView(studenti);
              view.RunMenu();

            IndeksDAO indeksi = new IndeksDAO();
            IndeksConsoleView view = new IndeksConsoleView(indeksi);
            view.RunMenu(); 

            KatedraDAO katedre = new KatedraDAO();
            KatedraConsoleView view = new KatedraConsoleView(katedre);
            view.RunMenu();
            */

            OcenaDAO ocene= new OcenaDAO();
            OcenaConsoleView view = new OcenaConsoleView(ocene);
            view.RunMenu();
        }
    }
}
