using osisisi_projekat.Model;
using osisisi_projekat.Observer;
using osisisi_projekat.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace osisisi_projekat.DAO
{
    public class AdresaDAO
    {

        
            public List<Adresa> _adrese;
            public Storage<Adresa> _storage;
            public bool lockFile = false;

            public Subject AdresaSubject;
            
            public AdresaDAO()
            {

                _storage = new Storage<Adresa>("Adresa.txt");
                _adrese = _storage.Load();
                AdresaSubject = new Subject();
            }
            public int GenerateId()
            {
                if (_adrese.Count == 0) return 0;
                return _adrese[_adrese.Count - 1].Id + 1;
            }

            public Adresa AddAdresa(Adresa p)
            {
                p.Id = GenerateId();
                _adrese.Add(p);
                _storage.Save(_adrese);
            return p;
            }

            public Adresa GetAdresaById(int id)
            {
                return _adrese.Find(v => v.Id == id);
            }
            public Adresa RemoveAdresa(int id)
            {
                Adresa p = GetAdresaById(id);
                if (p == null) return null;

                _adrese.Remove(p);
            _storage.Save(_adrese);
            return p;
            }

           


            public Adresa UpdateAdresa(Adresa p)
            {
                Adresa oldAdresa = GetAdresaById(p.Id);
                if (oldAdresa is null) return null;

                oldAdresa.Id = p.Id;
                oldAdresa.Ulica = p.Ulica;
                oldAdresa.Broj = p.Broj;
                oldAdresa.Grad = p.Grad;
                oldAdresa.Drzava = p.Drzava;
                _storage.Save(_adrese);
                return oldAdresa;
            }

            public List<Adresa> GetAllAdrese()
            {
                return _adrese;
            }

        }
    }
