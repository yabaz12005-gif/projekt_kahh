using BaBa_LuxCar.Data;
using BaBa_LuxCar.Forms;
using BaBa_LuxCar.Models;

namespace BaBa_LuxCar
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.Load += MainForm_Load;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            DataManager.LadenAlles();
            FahrzeugeLaden();
            KundenLaden();
        }

        // ── Fahrzeuge ──────────────────────────────────────
        private void FahrzeugeLaden()
        {
            dgvFahrzeuge.DataSource = null;
            dgvFahrzeuge.DataSource = DataManager.Fahrzeuge;
        }

        private void btnNeu_Click(object sender, EventArgs e)
        {
            FahrzeugForm form = new FahrzeugForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                DataManager.Fahrzeuge.Add(form.Fahrzeug);
                DataManager.SpeichernAlles();
                FahrzeugeLaden();
            }
        }

        private void btnBearbeiten_Click(object sender, EventArgs e)
        {
            if (dgvFahrzeuge.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bitte ein Fahrzeug auswählen!",
                    "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Fahrzeug ausgewaehlt = (Fahrzeug)dgvFahrzeuge.SelectedRows[0].DataBoundItem;
            FahrzeugForm form = new FahrzeugForm(ausgewaehlt);
            if (form.ShowDialog() == DialogResult.OK)
            {
                DataManager.SpeichernAlles();
                FahrzeugeLaden();
            }
        }

        private void btnLoeschen_Click(object sender, EventArgs e)
        {
            if (dgvFahrzeuge.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bitte ein Fahrzeug auswählen!",
                    "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Fahrzeug ausgewaehlt = (Fahrzeug)dgvFahrzeuge.SelectedRows[0].DataBoundItem;
            DialogResult antwort = MessageBox.Show(
                $"Möchten Sie {ausgewaehlt.GetAnzeigeName()} wirklich löschen?",
                "Löschen bestätigen",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (antwort == DialogResult.Yes)
            {
                DataManager.Fahrzeuge.Remove(ausgewaehlt);
                DataManager.SpeichernAlles();
                FahrzeugeLaden();
            }
        }

        // ── Kunden ─────────────────────────────────────────
        private void KundenLaden()
        {
            dgvKunden.DataSource = null;
            dgvKunden.DataSource = DataManager.Kunden;
        }

        private void btnNeuKunde_Click(object sender, EventArgs e)
        {
            KundeForm form = new KundeForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                DataManager.Kunden.Add(form.Kunde);
                DataManager.SpeichernAlles();
                KundenLaden();
            }
        }

        private void btnBearbeitenKunde_Click(object sender, EventArgs e)
        {
            if (dgvKunden.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bitte einen Kunden auswählen!",
                    "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Kunde ausgewaehlt = (Kunde)dgvKunden.SelectedRows[0].DataBoundItem;
            KundeForm form = new KundeForm(ausgewaehlt);
            if (form.ShowDialog() == DialogResult.OK)
            {
                DataManager.SpeichernAlles();
                KundenLaden();
            }
        }

        private void btnLoeschenKunde_Click(object sender, EventArgs e)
        {
            if (dgvKunden.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bitte einen Kunden auswählen!",
                    "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Kunde ausgewaehlt = (Kunde)dgvKunden.SelectedRows[0].DataBoundItem;
            DialogResult antwort = MessageBox.Show(
                $"Möchten Sie {ausgewaehlt.GetFullName()} wirklich löschen?",
                "Löschen bestätigen",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (antwort == DialogResult.Yes)
            {
                DataManager.Kunden.Remove(ausgewaehlt);
                DataManager.SpeichernAlles();
                KundenLaden();
            }
        }

        private void txtSucheKunde_TextChanged(object sender, EventArgs e) { }
        private void btnNeuKunde_Click_1(object sender, EventArgs e) { }
        private void btnBearbeitenKunde_Click_1(object sender, EventArgs e) { }
        private void btnLoeschenKunde_Click_1(object sender, EventArgs e) { }
    }
}