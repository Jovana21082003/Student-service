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
        public readonly ProfesorDAO _profesori;
        public readonly PredmetDAO _predmeti;

        public ProfesorController()
        {
            
            _profesori = new ProfesorDAO();
            _predmeti = new PredmetDAO();
            _profesori.ProfesorSubject = new Subject();
        }

        public List<Profesor> GetAllProfesori()
        {
            return _profesori.GetAllProfesori();
                //

        }

       

        public void Add(Profesor profesor)
        {
            _profesori.AddProfesor(profesor);
            _profesori.ProfesorSubject.NotifyObservers();
        }

        public void Delete(int profesorId)
        {
            _profesori.RemoveProfesor(profesorId);
            _profesori.ProfesorSubject.NotifyObservers();
        }

        public Profesor Update(Profesor profesor)
        {
            Profesor retVal=_profesori.UpdateProfesor(profesor);
            _profesori.ProfesorSubject.NotifyObservers();
            return retVal;
        }

        public List<Profesor> GetAllProfesoriNaKatedri (Katedra k)
        {
            _profesori.ProfesorSubject.NotifyObservers();
            return _profesori.getAllNaKatedri(k);
        }
        //NOVO
        public void DodajPredmeteProfesoru(int profesorId, List<int> predmetIds) 
        {
            _profesori.DodajPredmeteProfesoru(profesorId, predmetIds);
            _profesori.ProfesorSubject.NotifyObservers();
        
        }
        //NOVO
        public Profesor GetProfesorById(int profesorId)
        {
            return GetAllProfesori().FirstOrDefault(p => p.Id == profesorId);
        }

        //svi profesori na katedri



        public void Subscribe(IObserver observer)
        {
            _profesori.ProfesorSubject.Subscribe(observer);
        }






    }
}
