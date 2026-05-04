using BaBa_LuxCar.Models;
using System.Text.Json;

namespace BaBa_LuxCar.Data
{
    public static class DataManager
    {
        public static List<Fahrzeug> Fahrzeuge = new List<Fahrzeug>();
        public static List<Kunde> Kunden = new List<Kunde>();
        public static List<Mietvertrag> Mietvertraege = new List<Mietvertrag>();
        public static List<Leasingvertrag> Leasingvertraege = new List<Leasingvertrag>();

        private static string pfadFahrzeuge = "fahrzeuge.json";
        private static string pfadKunden = "kunden.json";
        private static string pfadMietvertraege = "mietvertraege.json";
        private static string pfadLeasing = "leasingvertraege.json";

        public static void SpeichernAlles()
        {
            var optionen = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(pfadFahrzeuge, JsonSerializer.Serialize(Fahrzeuge, optionen));
            File.WriteAllText(pfadKunden, JsonSerializer.Serialize(Kunden, optionen));
            File.WriteAllText(pfadMietvertraege, JsonSerializer.Serialize(Mietvertraege, optionen));
            File.WriteAllText(pfadLeasing, JsonSerializer.Serialize(Leasingvertraege, optionen));
        }

        public static void LadenAlles()
        {
            if (File.Exists(pfadFahrzeuge))
                Fahrzeuge = JsonSerializer.Deserialize<List<Fahrzeug>>(File.ReadAllText(pfadFahrzeuge));

            if (File.Exists(pfadKunden))
                Kunden = JsonSerializer.Deserialize<List<Kunde>>(File.ReadAllText(pfadKunden));

            if (File.Exists(pfadMietvertraege))
                Mietvertraege = JsonSerializer.Deserialize<List<Mietvertrag>>(File.ReadAllText(pfadMietvertraege));

            if (File.Exists(pfadLeasing))
                Leasingvertraege = JsonSerializer.Deserialize<List<Leasingvertrag>>(File.ReadAllText(pfadLeasing));

            if (Fahrzeuge.Count == 0)
                BeispieldatenLaden();
        }

        private static void BeispieldatenLaden()
        {
            Fahrzeuge.Add(new Fahrzeug { Marke = "Lamborghini", Modell = "Huracán", Baujahr = 2022, Farbe = "Gelb", Kilometerstand = 5000, MietpreisProTag = 890, LeasingRateProMonat = 2499, Status = FahrzeugStatus.Verfuegbar });
            Fahrzeuge.Add(new Fahrzeug { Marke = "Ferrari", Modell = "488 GTB", Baujahr = 2021, Farbe = "Rot", Kilometerstand = 8000, MietpreisProTag = 750, LeasingRateProMonat = 2100, Status = FahrzeugStatus.Verfuegbar });
            Fahrzeuge.Add(new Fahrzeug { Marke = "Porsche", Modell = "911 Turbo", Baujahr = 2023, Farbe = "Schwarz", Kilometerstand = 3000, MietpreisProTag = 650, LeasingRateProMonat = 1899, Status = FahrzeugStatus.Vermietet });
            Fahrzeuge.Add(new Fahrzeug { Marke = "McLaren", Modell = "720S", Baujahr = 2022, Farbe = "Blau", Kilometerstand = 6000, MietpreisProTag = 820, LeasingRateProMonat = 2300, Status = FahrzeugStatus.Verfuegbar });
            Fahrzeuge.Add(new Fahrzeug { Marke = "Bentley", Modell = "Continental GT", Baujahr = 2023, Farbe = "Weiß", Kilometerstand = 2000, MietpreisProTag = 600, LeasingRateProMonat = 1750, Status = FahrzeugStatus.Verleast });
        }
    }
}