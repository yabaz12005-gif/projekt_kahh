namespace BaBa_LuxCar.Models
{
    public enum VertragStatus
    {
        Aktiv,
        Abgeschlossen,
        Storniert
    }

    public class Mietvertrag
    {
        public string MietID { get; set; }
        public string FahrzeugID { get; set; }
        public string KundenID { get; set; }
        public DateTime Startdatum { get; set; }
        public DateTime Enddatum { get; set; }
        public decimal Gesamtpreis { get; set; }
        public VertragStatus Status { get; set; }

        public Mietvertrag()
        {
            MietID = "M" + DateTime.Now.Ticks.ToString().Substring(10, 6);
            Status = VertragStatus.Aktiv;
        }

        public decimal BerechneGesamtpreis(decimal mietpreisProTag)
        {
            int tage = (Enddatum - Startdatum).Days;
            Gesamtpreis = tage * mietpreisProTag;
            return Gesamtpreis;
        }
    }
}