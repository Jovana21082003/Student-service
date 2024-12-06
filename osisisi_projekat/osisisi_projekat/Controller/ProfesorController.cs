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
    public class ProfesorController
    {
        private readonly ProfesorDAO _profesori;

        public ProfesorController()
        {
            _profesori = new ProfesorDAO();
        }

        public List<Profesor> GetAllProfesori()
        {
            return _profesori.GetAllProfesori();
        }

        public void Add(Profesor profesor)
        {
            _profesori.AddProfesor(profesor);
        }

        public void Delete(int profesorId)
        {
            _profesori.RemoveProfesor(profesorId);
        }

        public void Update(Profesor profesor)
        {
            _profesori.UpdateProfesor(profesor);
        }
        public void Subscribe(IObserver observer)
        {
            _profesori.ProfesorSubject.Subscribe(observer);
        }






    }
}
