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
            PredmetDAO predmeti = new PredmetDAO();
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
        
            }
    }
}
