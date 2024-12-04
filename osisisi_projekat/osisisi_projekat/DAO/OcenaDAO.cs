using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.Model;
using osisisi_projekat.Observer;
using osisisi_projekat.Storage;


namespace osisisi_projekat.DAO
{
    public class OcenaDAO
    {

        private readonly List<OcenaNaIspitu> _ocene;
        private readonly Storage<OcenaNaIspitu> _storage;

        public Subject OcenaSubject;

        public OcenaDAO()
        {

            
            _storage = new Storage<OcenaNaIspitu>("Ocene.txt");
            _ocene = _storage.Load();
        }
        private int GenerateId()
        {
            if (_ocene.Count == 0) return 0;
            return _ocene[_ocene.Count - 1].Id + 1;
        }

        public OcenaNaIspitu AddOcena(OcenaNaIspitu o)
        {
            o.Id = GenerateId();
            _ocene.Add(o);
            _storage.Save(_ocene);
            return o;
        }

        private OcenaNaIspitu GetOcenaById(int id)
        {
            return _ocene.Find(o => o.Id == id);
        }
        public OcenaNaIspitu RemoveOcena(int id)
        {
            OcenaNaIspitu o = GetOcenaById(id);
            if (o == null) return null;

            _ocene.Remove(o);
            _storage.Save(_ocene);
            return o;
        }

        public OcenaNaIspitu UpdateOcena(OcenaNaIspitu o)
        {
            OcenaNaIspitu oldOcena = GetOcenaById(o.Id);
            if (oldOcena is null) return null;

            oldOcena.Id = o.Id;
            oldOcena.StudentId = o.StudentId;
            oldOcena.PredmetId = o.PredmetId;
            oldOcena.Ocena = o.Ocena;
            oldOcena.DatumIspita = o.DatumIspita;

            _storage.Save(_ocene);
            return oldOcena;
        }

        public List<OcenaNaIspitu> GetAllOcene()
        {
            return _ocene;
        }



    }
}
