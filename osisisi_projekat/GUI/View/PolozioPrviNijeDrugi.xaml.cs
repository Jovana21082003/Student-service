using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using osisisi_projekat.Controller;
using osisisi_projekat.Model;
using System.Diagnostics;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for PolozioPrviNijeDrugi.xaml
    /// </summary>
    /// 

    public partial class PolozioPrviNijeDrugi : Window
    {
        StudentPredmetController studentpredmetcontoller;
        public List<Student> Studenti { get; set; }
        public PolozioPrviNijeDrugi(Predmet p1, Predmet p2)
        {
            InitializeComponent();
            studentpredmetcontoller = new StudentPredmetController();
            Studenti = new List<Student>();
            Studenti = studentpredmetcontoller.PaoDrugi(p1, p2);
            DataContext = this;
            
        }

    }
}
