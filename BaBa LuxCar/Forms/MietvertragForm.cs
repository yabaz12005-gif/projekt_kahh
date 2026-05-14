using BaBa_LuxCar.Data;
using BaBa_LuxCar.Models;

namespace BaBa_LuxCar.Forms
{
    public partial class MietvertragForm : Form
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Mietvertrag Mietvertrag { get; set; }

        public MietvertragForm()
        {
            InitializeComponent();
            Mietvertrag = new Mietvertrag();
        }

        private void MietvertragForm_Load(object sender, EventArgs e)
        {
            cboFahrzeug.DataSource = DataManager.Fahrzeuge
                .Where(f => f.IstVerfuegbar()).ToList();
            cboFahrzeug.DisplayMember = "GetAnzeigeName";

            cboKunde.DataSource = DataManager.Kunden;
            cboKunde.DisplayMember = "GetFullName";

            dtpStart.Value = DateTime.Today;
            dtpEnde.Value = DateTime.Today.AddDays(1);

            BerechnePreis();
        }

        private void BerechnePreis()
        {
            if (cboFahrzeug.SelectedItem is Fahrzeug fahrzeug)
            {
                int tage = (dtpEnde.Value - dtpStart.Value).Days;
                if (tage > 0)
                    lblPreis.Text = $"{tage * fahrzeug.MietpreisProTag:F2} €";
                else
                    lblPreis.Text = "0,00 €";
            }
        }

        private void cboFahrzeug_SelectedIndexChanged(object sender, EventArgs e)
        {
            BerechnePreis();
        }

        private void dtpStart_ValueChanged(object sender, EventArgs e)
        {
            BerechnePreis();
        }

        private void dtpEnde_ValueChanged(object sender, EventArgs e)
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

            if (dtpEnde.Value <= dtpStart.Value)
            {
                MessageBox.Show("Enddatum muss nach Startdatum liegen!",
                    "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int tage = (dtpEnde.Value - dtpStart.Value).Days;

            Mietvertrag.KundenID = kunde.KundenID;
            Mietvertrag.FahrzeugID = fahrzeug.FahrzeugID;
            Mietvertrag.Startdatum = dtpStart.Value;
            Mietvertrag.Enddatum = dtpEnde.Value;
            Mietvertrag.Gesamtpreis = tage * fahrzeug.MietpreisProTag;
            Mietvertrag.Status = VertragStatus.Aktiv;

            fahrzeug.Status = FahrzeugStatus.Vermietet;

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