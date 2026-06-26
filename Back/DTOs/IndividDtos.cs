namespace Back.DTOs
{
    public class PredmetDetaljiDto
    {
        public int Id { get; set; }
        public string Ime { get; set; } = string.Empty;
        public int Espb { get; set; }
        public int Semestar { get; set; }
        public string Tip { get; set; } = string.Empty;
        public List<object> Oblasti { get; set; } = new();
        public List<object> Materijali { get; set; } = new();
    }

    public class ProlaznostPoRokuDto
    {
        public string Rok { get; set; } = null!;
        public int UkupnoIzaslo { get; set; }
        public int UkupnoPolozilo { get; set; }
        public double ProcenatProlaznosti { get; set; }
    }


    public class AktuelniMaterijalDto
    {
        public int Id { get; set; }
        public string Ime { get; set; } = null!;
        public string Tip { get; set; } = null!;
        public int Godina { get; set; }
        public double Importance { get; set; }
        public bool Zvanican { get; set; }
    }

    public class SrodniPredmetDto
    {
        public int Id { get; set; }
        public string Ime { get; set; } = null!;
        public string? ZajednickaOblast { get; set; }
        public bool? IsMandatory { get; set; }
    }

    public class PredispitnaObavezaDto
    {
        public int Id { get; set; }
        public string Tip { get; set; } = string.Empty;
        public string Ime { get; set; } = string.Empty;
        public int MaxBodova { get; set; }
        public bool Obavezna { get; set; }
    }
}