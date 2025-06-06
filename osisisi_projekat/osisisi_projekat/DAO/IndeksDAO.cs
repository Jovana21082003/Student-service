using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.Model;
using osisisi_projekat.Observer;
using osisisi_projekat.Storage;

namespace osisisi_projekat.DAO
{
    public class IndeksDAO
    {
        private readonly List<Indeks> _indexi;
        private readonly Storage<Indeks> _storage;
        public Subject IndeksSubject;
        public IndeksDAO()
        {

            _storage = new Storage<Indeks>("Indeksi.txt");
            _indexi = _storage.Load();
        }

        public int GenerateId()
        {
            if (_indexi.Count == 0) return 0;
            return _indexi[_indexi.Count - 1].Id + 1;
        }

        public Indeks AddIndeks(Indeks i)
        {
            i.Id = GenerateId();
            _indexi.Add(i);
            _storage.Save(_indexi);
            return i;
        }

        public Indeks GetIndeksById(int id)
        {
            return _indexi.Find(i => i.Id == id);
        }
        public Indeks RemoveIndeks(int id)
        {
            Indeks i = GetIndeksById(id);
            if (i == null) return null;

            _indexi.Remove(i);
            _storage.Save(_indexi);
            return i;
        }

        public Indeks UpdateIndeks(Indeks i)
        {
            Indeks oldIndeks = GetIndeksById(i.Id);
            if (oldIndeks is null) return null;

            oldIndeks.Id = i.Id;
            oldIndeks.Smer = i.Smer;
            oldIndeks.BrojUpisa = i.BrojUpisa;
            oldIndeks.GodUpisa = i.GodUpisa;
            
            _storage.Save(_indexi);
            return oldIndeks;
        }

        public List<Indeks> GetAllIndeksi()
        {
            return _indexi;
        }
        //ovo je dodato
        public void Reload()
        {
            _indexi.Clear();
            _indexi.AddRange(_storage.Load());
        }




    }
}
