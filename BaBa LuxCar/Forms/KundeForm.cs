using BaBa_LuxCar.Models;

namespace BaBa_LuxCar.Forms
{
    public partial class KundeForm : Form
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Kunde Kunde { get; set; }

        public KundeForm(Kunde kunde = null)
        {
            InitializeComponent();

            if (kunde != null)
            {
                Kunde = kunde;
                FuelleFelder();
            }
            else
            {
                Kunde = new Kunde();
            }
        }

        private void FuelleFelder()
        {
            txtVorname.Text = Kunde.Vorname;
            txtNachname.Text = Kunde.Nachname;
            txtEmail.Text = Kunde.Email;
            txtTelefon.Text = Kunde.Telefon;
            txtAdresse.Text = Kunde.Adresse;
            chkFuehrerschein.Checked = Kunde.Fuehrerschein;
        }

        private void btnSpeichern_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtVorname.Text) ||
                string.IsNullOrWhiteSpace(txtNachname.Text))
            {
                MessageBox.Show("Bitte Vor- und Nachname eingeben!",
                    "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Bitte eine gültige Email eingeben!",
                    "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Kunde.Vorname = txtVorname.Text;
            Kunde.Nachname = txtNachname.Text;
            Kunde.Email = txtEmail.Text;
            Kunde.Telefon = txtTelefon.Text;
            Kunde.Adresse = txtAdresse.Text;
            Kunde.Fuehrerschein = chkFuehrerschein.Checked;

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