using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using osisisi_projekat.Model;
using osisisi_projekat.DAO;
using osisisi_projekat.Observer;

namespace osisisi_projekat.Controller
{
    public class StudentController
    {
        private readonly StudentDao _studenti;

        public StudentController()
        {
            _studenti = new StudentDao();
           

        }

        public List<Student> GetAllStudenti()
        {
            return _studenti.GetAllStudenti();
        }

        public void Add(Student student)
        {
            _studenti.AddStudent(student);
        }

        public void Delete(int studentId)
        {
            _studenti.RemoveStudent(studentId);
        }

        public void Update(Student student)
        {
            _studenti.UpdateStudent(student);
        }

        public void Subscribe(IObserver observer)
        {
            _studenti.StudentSubject.Subscribe(observer);
        }






    }
}
