using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace osisisi_projekat.Storage.Serialization
{
    internal interface ISerializable
    {
        string[] ToCSV();

        void FromCSV(string[] values);
    }
}
