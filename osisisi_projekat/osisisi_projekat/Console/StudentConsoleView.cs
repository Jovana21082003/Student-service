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

       
    }
}
