namespace osisisi_projekat.Serialization
{

    public interface ISerializable
    {
        string[] ToCSV();

        void FromCSV(string[] values);
    }
}