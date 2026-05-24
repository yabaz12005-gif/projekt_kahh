namespace BaBa_LuxCar.Models
{
    public class Kunde
    {
        public string KundenID { get; set; }
        public string Vorname { get; set; }
        public string Nachname { get; set; }
        public string Email { get; set; }
        public string Telefon { get; set; }
        public string Adresse { get; set; }
        public bool Fuehrerschein { get; set; }

        public Kunde()
        {
            KundenID = "K" + Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
        }

        public string GetFullName()
        {
            return $"{Vorname} {Nachname}";
        }

        public override string ToString()
        {
            return GetFullName();
        }
    }
}