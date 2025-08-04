using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Xml.Linq;
using osisisi_projekat.Model;

namespace GUI.DTO
{
    public class IndeksDTO
    {
        public int Id { get; set; }

        protected string _smer;
        public string Smer
        {
            get { return _smer; }
            set { _smer = value; }
        }

        protected string _brojUpisa;
        public string BrojUpisa
        {
            get { return _brojUpisa; }
            set { _brojUpisa = value; }
        }

        private string _godUpisa;
        public string GodUpisa
        {
            get { return _godUpisa; }
            set { _godUpisa = value; }
        }

        public Indeks ToIndeks()
        {
            return new Indeks(Id, _smer, _brojUpisa, _godUpisa);
        }

        public IndeksDTO()
        {
        }


        public IndeksDTO(Indeks i)
        {
            Id = i.Id;
            _smer = i.Smer;
            _brojUpisa = i.BrojUpisa;
            _godUpisa = i.GodUpisa;
            
        }

    }
}
