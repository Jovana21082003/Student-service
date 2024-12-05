
using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

using osisisi_projekat.Model;
using osisisi_projekat.Controller;
using osisisi_projekat.DAO;
using osisisi_projekat.Observer;
//using GUI.DTO;
//using GUI.View;

namespace GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        //dodavanje - File
        private void Add_Click(object sender, RoutedEventArgs e)
        {
           
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {

        }



        //Nedostaje Save i Open 

        //izmena - Edit
        public void Update()
        {
           
        }


        //Brisanje - Edit
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
           
        }

        //nedostaje About kod Help
    }
}
