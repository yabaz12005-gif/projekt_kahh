namespace BaBa_LuxCar.Models
{
    public enum FahrzeugStatus
    {
        Verfuegbar,
        Vermietet,
        Verleast,
        InWartung
    }

    public class Fahrzeug
    {
        public string FahrzeugID { get; set; }
        public string Marke { get; set; }
        public string Modell { get; set; }
        public int Baujahr { get; set; }
        public string Farbe { get; set; }
        public int Kilometerstand { get; set; }
        public decimal LeasingRateProMonat { get; set; }
        public decimal MietpreisProTag { get; set; }
        public FahrzeugStatus Status { get; set; }

        public Fahrzeug()
        {
            FahrzeugID = "F" + Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
            Status = FahrzeugStatus.Verfuegbar;
        }

        public string GetAnzeigeName()
        {
            return $"{Marke} {Modell} ({Baujahr})";
        }

        public bool IstVerfuegbar()
        {
            return Status == FahrzeugStatus.Verfuegbar;
        }

        public override string ToString()
        {
            return GetAnzeigeName();
        }
    }
}