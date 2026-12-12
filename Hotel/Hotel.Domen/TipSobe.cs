namespace Hotel.Domen;

public class TipSobe
{
    public int Id { get; set; }
    public string Naziv { get; set; } = "";
    public int Kapacitet { get; set; }

    // 1:N - jedan tip sobe ima vise soba
    public List<Soba> Sobe { get; set; } = [];
}
