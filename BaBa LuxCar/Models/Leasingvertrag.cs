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
            LeasingID = "L" + DateTime.Now.Ticks.ToString().Substring(10, 6);
            Status = VertragStatus.Aktiv;
        }

        public decimal BerechneGesamtbetrag()
        {
            Gesamtbetrag = LaufzeitMonate * MonatlicheRate;
            return Gesamtbetrag;
        }
    }
}