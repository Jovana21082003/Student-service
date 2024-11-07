using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.Serialization;

namespace osisisi_projekat.Model
{
    public class Profesor : Osoba, ISerializable
    {

        public int Id { get; set; }


        private String _brLicne;

        public string BrLicne {

            get { return _brLicne; }
            set { _brLicne = value; }
        }

        private string _zvanje;

        public string Zvanje {

            get { return _zvanje; }
            set { _zvanje = value; }
        }

        private int _godineStaza;

        public int GodineStaza {

            get { return _godineStaza; }
            set { _godineStaza = value; }
        }
        private List<Predmet> _spisakPredmeta;

        public void setSpisakPredmeta(List<Predmet>p)
        {
            _spisakPredmeta = p;
        }

        public List<Predmet> getSpisakPredmeta()
        {
            return _spisakPredmeta;
        }
        public Profesor(String ime, String prz, DateTime datR, String kontTelefon, String email, String ulica, String broj, String grad, String drzava, String pID, String brLicne, String zvanje, int godStaza) {

            _ime = ime;
            _prezime = prz;
            _datumRodjenja = datR;
            _kontaktTelefon = kontTelefon;
            _email = email;
            _adresa = new Adresa(ulica, broj, grad, drzava);
            _brLicne = brLicne;
            _zvanje = zvanje;
            _godineStaza = godStaza;
            _spisakPredmeta = new List<Predmet>();
        }
        public Profesor(String ime, String prz, DateTime datR, String kontTelefon, String email, String brLicne, String zvanje, int godStaza)
        {

            _ime = ime;
            _prezime = prz;
            _datumRodjenja = datR;
            _kontaktTelefon = kontTelefon;
            _email = email;
            _adresa = new Adresa();
            _brLicne = brLicne;
            _zvanje = zvanje;
            _godineStaza = godStaza;
            _spisakPredmeta = new List<Predmet>();
        }

        public Profesor(int id, String ime, String prz, DateTime datR, String kontTelefon, String email, String ulica, String broj, String grad, String drzava, String brLicne, String zvanje, int godStaza)
        {
            Id = id;
            _ime = ime;
            _prezime = prz;
            _datumRodjenja = datR;
            _kontaktTelefon = kontTelefon;
            _email = email;
            _adresa = new Adresa(ulica, broj, grad, drzava);
            _brLicne = brLicne;
            _zvanje = zvanje;
            _godineStaza = godStaza;
            _spisakPredmeta = new List<Predmet>();


        } 

        public Profesor() { }

        public override string ToString()
        {
            String poruka_prof = "Profesor: " + _ime + " "  + _prezime +  "datum rodjenja: "+_datumRodjenja.ToString()+"Kontakt telefon "+_kontaktTelefon+" Email"+_email +" zvanje: " + _zvanje + ", godine staza"+ _godineStaza  + "Broj licne karte je:"+_brLicne ;
            poruka_prof += "Lista predmeta koju predaje je: "; 

            return poruka_prof;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                 Id.ToString(),
                 _ime,
                 _prezime,
                 _datumRodjenja.ToString(),
                 _kontaktTelefon,
                 _email,
                // _adresa.ToString(),
                 _brLicne,
                 _zvanje,
                 _godineStaza.ToString()



        };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            _ime = values[1];
            _prezime = values[2];
            if (DateTime.TryParse(values[3], out DateTime datumRodjenja))
            {
                _datumRodjenja = datumRodjenja;
            }
            else
            {
                System.Console.WriteLine($"Nevalidan datum rođenja: {values[3]}");
                _datumRodjenja = DateTime.MinValue; // Postavite podrazumevanu vrednost ako je datum nevalidan
            }
            _kontaktTelefon = values[4];
            _email = values[5];
            // Da li treba ovde da se navodi adresa 
            _brLicne = values[6];
            _zvanje = values[7];
            _godineStaza = int.Parse(values[8]);


        }


    }
}
