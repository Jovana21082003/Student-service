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
    public class AdresaController
    {
        private readonly AdresaDAO _adrese;

        public AdresaController()
        {
            _adrese = new AdresaDAO();
        }

        public List<Adresa> GetAllAdrese()
        {
            return _adrese.GetAllAdrese();
        }

        public void Add(Adresa adresa)
        {
            _adrese.AddAdresa(adresa);
        }

        public void Update(Adresa adresa)
        {
            _adrese.AddAdresa(adresa);
        }

        public void Delete(int adresaId)
        {
            _adrese.RemoveAdresa(adresaId);
        }


        public void Subscribe(IObserver observer)
        {
            _adrese.AdresaSubject.Subscribe(observer);
        }






    }
}