namespace Back.DTOs
{
    public class MaterijalPreporukaDto
    {
        public int Id { get; set; }
        public string Ime { get; set; } = null!;
        public string Tip { get; set; } = null!;
        public int BrojZajednickihOblasti { get; set; }
        public List<string> NaziviOblasti { get; set; } = new();
    }

    public class MaterijalPreporukaJednostavnaDto
    {
        public int Id { get; set; }
        public string Ime { get; set; } = null!;
        public string Tip { get; set; } = null!;
        public double Vrednost { get; set; }
    }
}
