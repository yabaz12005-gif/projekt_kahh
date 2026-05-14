using BaBa_LuxCar.Data;
using BaBa_LuxCar.Models;

namespace BaBa_LuxCar.Forms
{
    public partial class LeasingvertragForm : Form
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Leasingvertrag Leasingvertrag { get; set; }

        public LeasingvertragForm()
        {
            InitializeComponent();
            Leasingvertrag = new Leasingvertrag();
        }

        private void LeasingvertragForm_Load(object sender, EventArgs e)
        {
            cboFahrzeug.DataSource = DataManager.Fahrzeuge
                .Where(f => f.IstVerfuegbar()).ToList();
            cboFahrzeug.DisplayMember = "GetAnzeigeName";

            cboKunde.DataSource = DataManager.Kunden;
            cboKunde.DisplayMember = "GetFullName";

            dtpBeginn.Value = DateTime.Today;
            nudLaufzeit.Value = 24;

            BerechnePreis();
        }

        private void BerechnePreis()
        {
            if (cboFahrzeug.SelectedItem is Fahrzeug fahrzeug)
            {
                decimal rate = fahrzeug.LeasingRateProMonat;
                decimal gesamt = rate * (int)nudLaufzeit.Value;
                lblRate.Text = $"{rate:F2} €";
                lblGesamt.Text = $"{gesamt:F2} €";
            }
        }

        private void cboFahrzeug_SelectedIndexChanged(object sender, EventArgs e)
        {
            BerechnePreis();
        }

        private void nudLaufzeit_ValueChanged(object sender, EventArgs e)
        {
            BerechnePreis();
        }

        private void btnErstellen_Click(object sender, EventArgs e)
        {
            if (cboKunde.SelectedItem == null || cboFahrzeug.SelectedItem == null)
            {
                MessageBox.Show("Bitte Kunde und Fahrzeug auswählen!",
                    "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Kunde kunde = (Kunde)cboKunde.SelectedItem;
            Fahrzeug fahrzeug = (Fahrzeug)cboFahrzeug.SelectedItem;

            if (!kunde.Fuehrerschein)
            {
                MessageBox.Show("Kunde hat keinen Führerschein!",
                    "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Leasingvertrag.KundenID = kunde.KundenID;
            Leasingvertrag.FahrzeugID = fahrzeug.FahrzeugID;
            Leasingvertrag.Vertragsbeginn = dtpBeginn.Value;
            Leasingvertrag.LaufzeitMonate = (int)nudLaufzeit.Value;
            Leasingvertrag.MonatlicheRate = fahrzeug.LeasingRateProMonat;
            Leasingvertrag.Gesamtbetrag = fahrzeug.LeasingRateProMonat * (int)nudLaufzeit.Value;
            Leasingvertrag.Status = VertragStatus.Aktiv;

            fahrzeug.Status = FahrzeugStatus.Verleast;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnAbbrechen_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}