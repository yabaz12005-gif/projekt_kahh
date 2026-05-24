using BaBa_LuxCar.Data;

namespace BaBa_LuxCar.Models
{
    public class Leasingvertrag
    {
        public string LeasingID { get; set; }
        public string FahrzeugID { get; set; }
        public string KundenID { get; set; }
        public DateTime Vertragsbeginn { get; set; }
        public int LaufzeitMonate { get; set; }
        public decimal MonatlicheRate { get; set; }
        public decimal Gesamtbetrag { get; set; }
        public VertragStatus Status { get; set; }

        public Leasingvertrag()
        {
            LeasingID = "L" + Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
            Status = VertragStatus.Aktiv;
        }

        public decimal BerechneGesamtbetrag()
        {
            Gesamtbetrag = LaufzeitMonate * MonatlicheRate;
            return Gesamtbetrag;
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