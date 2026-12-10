namespace Hotel.Domen
{
    public class TipSobe
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = "";
        public int Kapacitet { get; set; }

        public List<Soba> Sobe { get; set; } = [];
    }
}
