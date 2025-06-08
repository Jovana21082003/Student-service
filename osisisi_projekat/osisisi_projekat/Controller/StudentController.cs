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
        public readonly StudentDao _studenti;

        public StudentController()
        {
            _studenti = new StudentDao();
            _studenti.StudentSubject = new Subject();

        }

        public List<Student> GetAllStudenti()
        {
            return _studenti.GetAllStudenti();
        }

        public void Add(Student student)
        {
            _studenti.AddStudent(student);
            _studenti.StudentSubject.NotifyObservers();

        }

        public void Delete(int studentId)
        {
            _studenti.RemoveStudent(studentId);
            _studenti.StudentSubject.NotifyObservers();
        }

        public  Student Update(Student student)
        {
            
            Student retVal = _studenti.UpdateStudent(student);
            _studenti.StudentSubject.NotifyObservers();
            return retVal;
        }

        public void Subscribe(IObserver observer)
        {
            _studenti.StudentSubject.Subscribe(observer);
        }


        public Student GetStudentById(int id)
        {
            return _studenti.GetStudentById(id);
        }

        

    }
}
