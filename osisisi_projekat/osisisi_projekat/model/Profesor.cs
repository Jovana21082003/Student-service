using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using osisisi_projekat.DAO;
using osisisi_projekat.Serialization;

namespace osisisi_projekat.Model
{
    public class Profesor : Osoba, ISerializable
    {

        public int Id { get; set; }

        private int _katedraId;

        public int KatedraId
        {

            get { return _katedraId; }
            set { _katedraId = value; }
        }

        private Katedra _katedra;

        public void setKatedra(Katedra k)
        {
            _katedra = k;
        }

        public Katedra getKatedra()
        {
            return _katedra;
        }

        private string _fullName;

        public string FullName
        {

            get { return _fullName; }
            set { _fullName = value; }
        }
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
            //
            if (_spisakPredmeta == null)
            {
                _spisakPredmeta = new List<Predmet>();
            }

            return _spisakPredmeta;
        }
       


        public Profesor(int id,String ime, String prz, DateTime datR, String kontTelefon, String email, string ulica, string broj, string grad, string drzava, String brLicne, String zvanje, int godStaza, int k)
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
            _katedraId = k;
            _katedra = new Katedra();


        }
        

        public Profesor(String ime, String prz, DateTime datR, String kontTelefon, String email, string ulica, string broj, string grad, string drzava, String brLicne, String zvanje, int godStaza, int k)
        {
            _ime = ime;
            _prezime = prz;
            _datumRodjenja = datR;
            _kontaktTelefon = kontTelefon;
            _email = email;
            _adresa = new Adresa(ulica, broj,grad,drzava);
            _brLicne = brLicne;
            _zvanje = zvanje;
            _godineStaza = godStaza;
            _spisakPredmeta = new List<Predmet>();
            _katedraId = k;
            _katedra = new Katedra();


        }

        public Profesor() {

            _katedra = new Katedra();
        }

        public override string ToString()
        {
            String poruka_prof = "Profesor: \n" + "id je: " + Id + " ime: "+ _ime + "\n prezime: "  + _prezime +  " \n datum rodjenja: "+_datumRodjenja.ToString()+"\n kontakt telefon: "+_kontaktTelefon+ "\n adresa: " + _adresaId + "\n email: "+_email +"\n zvanje: " + _zvanje + "\n godine staza: "+ _godineStaza  + "\n broj licne karte je: "+_brLicne ;
            poruka_prof += "\n Lista predmeta koju predaje je: "; 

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
                _adresaId.ToString(),
                _brLicne,
                 _zvanje,
                 _godineStaza.ToString(),
                 _katedraId.ToString()
                


        };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            _ime = values[1];
            _prezime = values[2];
            _datumRodjenja = DateTime.Parse(values[3]);
            _kontaktTelefon = values[4];
            _email = values[5];
            _adresaId = int.Parse(values[6]);
            _brLicne = values[7];
            _zvanje = values[8];
            _godineStaza = int.Parse(values[9]);
            _katedraId = int.Parse(values[10]);


        }

      


    }
}
