using BaBa_LuxCar.Data;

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
            MietID = "M" + Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
            Status = VertragStatus.Aktiv;
        }

        public decimal BerechneGesamtpreis(decimal mietpreisProTag)
        {
            int tage = (Enddatum - Startdatum).Days;
            Gesamtpreis = tage * mietpreisProTag;
            return Gesamtpreis;
        }

        public string FahrzeugName
        {
            get
            {
                var f = DataManager.Fahrzeuge.FirstOrDefault(x => x.FahrzeugID == FahrzeugID);
                return f != null ? f.GetAnzeigeName() : FahrzeugID;
            }
        }

        public string KundeName
        {
            get
            {
                var k = DataManager.Kunden.FirstOrDefault(x => x.KundenID == KundenID);
                return k != null ? k.GetFullName() : KundenID;
            }
        }
    }
}