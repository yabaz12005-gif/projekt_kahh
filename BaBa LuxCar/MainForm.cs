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
            this.WindowState = FormWindowState.Maximized;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            DataManager.LadenAlles();
            FahrzeugeLaden();
            KundenLaden();
            MietvertraegeLaden();
            LeasingvertraegeLaden();
            StatistikLaden();
        }

        // ── Fahrzeuge ──────────────────────────────────────
        private void FahrzeugeLaden()
        {
            dgvFahrzeuge.DataSource = null;
            dgvFahrzeuge.DataSource = DataManager.Fahrzeuge;

            foreach (DataGridViewRow row in dgvFahrzeuge.Rows)
            {
                if (row.DataBoundItem is Fahrzeug f)
                {
                    switch (f.Status)
                    {
                        case FahrzeugStatus.Verfuegbar:
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                            break;
                        case FahrzeugStatus.Vermietet:
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                            break;
                        case FahrzeugStatus.Verleast:
                            row.DefaultCellStyle.BackColor = Color.LightBlue;
                            break;
                        case FahrzeugStatus.InWartung:
                            row.DefaultCellStyle.BackColor = Color.LightYellow;
                            break;
                    }
                }
            }
            StatistikLaden();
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

        private void txtSuche_TextChanged(object sender, EventArgs e)
        {
            string suchbegriff = txtSuche.Text.ToLower();
            if (string.IsNullOrWhiteSpace(suchbegriff))
            {
                FahrzeugeLaden();
                return;
            }
            var ergebnis = DataManager.Fahrzeuge
                .Where(f => f.Marke.ToLower().Contains(suchbegriff) ||
                            f.Modell.ToLower().Contains(suchbegriff))
                .ToList();
            dgvFahrzeuge.DataSource = null;
            dgvFahrzeuge.DataSource = ergebnis;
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

        private void txtSucheKunde_TextChanged(object sender, EventArgs e)
        {
            string suchbegriff = txtSucheKunde.Text.ToLower();
            if (string.IsNullOrWhiteSpace(suchbegriff))
            {
                KundenLaden();
                return;
            }
            var ergebnis = DataManager.Kunden
                .Where(k => k.Vorname.ToLower().Contains(suchbegriff) ||
                            k.Nachname.ToLower().Contains(suchbegriff) ||
                            k.Email.ToLower().Contains(suchbegriff))
                .ToList();
            dgvKunden.DataSource = null;
            dgvKunden.DataSource = ergebnis;
        }

        // ── Mietverträge ───────────────────────────────────
        private void MietvertraegeLaden()
        {
            dgvMiet.DataSource = null;
            dgvMiet.DataSource = DataManager.Mietvertraege;
            StatistikLaden();
        }

        private void btnNeuMiet_Click(object sender, EventArgs e)
        {
            if (DataManager.Kunden.Count == 0)
            {
                MessageBox.Show("Bitte zuerst einen Kunden anlegen!",
                    "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (DataManager.Fahrzeuge.Count(f => f.IstVerfuegbar()) == 0)
            {
                MessageBox.Show("Keine verfügbaren Fahrzeuge vorhanden!",
                    "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            MietvertragForm form = new MietvertragForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                DataManager.Mietvertraege.Add(form.Mietvertrag);
                DataManager.SpeichernAlles();
                MietvertraegeLaden();
                FahrzeugeLaden();
            }
        }

        private void btnLoeschenMiet_Click(object sender, EventArgs e)
        {
            if (dgvMiet.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bitte einen Vertrag auswählen!",
                    "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Mietvertrag ausgewaehlt = (Mietvertrag)dgvMiet.SelectedRows[0].DataBoundItem;
            DialogResult antwort = MessageBox.Show(
                "Möchten Sie diesen Mietvertrag wirklich löschen?",
                "Löschen bestätigen",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (antwort == DialogResult.Yes)
            {
                Fahrzeug f = DataManager.Fahrzeuge.FirstOrDefault(x => x.FahrzeugID == ausgewaehlt.FahrzeugID);
                if (f != null) f.Status = FahrzeugStatus.Verfuegbar;
                DataManager.Mietvertraege.Remove(ausgewaehlt);
                DataManager.SpeichernAlles();
                MietvertraegeLaden();
                FahrzeugeLaden();
            }
        }

        private void txtSucheMiet_TextChanged(object sender, EventArgs e)
        {
            string suchbegriff = txtSucheMiet.Text.ToLower();
            if (string.IsNullOrWhiteSpace(suchbegriff))
            {
                MietvertraegeLaden();
                return;
            }
            var ergebnis = DataManager.Mietvertraege
                .Where(m => m.KundenID.ToLower().Contains(suchbegriff) ||
                            m.FahrzeugID.ToLower().Contains(suchbegriff))
                .ToList();
            dgvMiet.DataSource = null;
            dgvMiet.DataSource = ergebnis;
        }

        // ── Leasingverträge ────────────────────────────────
        private void LeasingvertraegeLaden()
        {
            dgvLeasing.DataSource = null;
            dgvLeasing.DataSource = DataManager.Leasingvertraege;
            StatistikLaden();
        }

        private void btnNeuLeasing_Click(object sender, EventArgs e)
        {
            if (DataManager.Kunden.Count == 0)
            {
                MessageBox.Show("Bitte zuerst einen Kunden anlegen!",
                    "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (DataManager.Fahrzeuge.Count(f => f.IstVerfuegbar()) == 0)
            {
                MessageBox.Show("Keine verfügbaren Fahrzeuge vorhanden!",
                    "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            LeasingvertragForm form = new LeasingvertragForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                DataManager.Leasingvertraege.Add(form.Leasingvertrag);
                DataManager.SpeichernAlles();
                LeasingvertraegeLaden();
                FahrzeugeLaden();
            }
        }

        private void btnLoeschenLeasing_Click(object sender, EventArgs e)
        {
            if (dgvLeasing.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bitte einen Vertrag auswählen!",
                    "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Leasingvertrag ausgewaehlt = (Leasingvertrag)dgvLeasing.SelectedRows[0].DataBoundItem;
            DialogResult antwort = MessageBox.Show(
                "Möchten Sie diesen Leasingvertrag wirklich löschen?",
                "Löschen bestätigen",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (antwort == DialogResult.Yes)
            {
                Fahrzeug f = DataManager.Fahrzeuge.FirstOrDefault(x => x.FahrzeugID == ausgewaehlt.FahrzeugID);
                if (f != null) f.Status = FahrzeugStatus.Verfuegbar;
                DataManager.Leasingvertraege.Remove(ausgewaehlt);
                DataManager.SpeichernAlles();
                LeasingvertraegeLaden();
                FahrzeugeLaden();
            }
        }

        private void btnNeuKunde_Click_1(object sender, EventArgs e) { }
        private void btnBearbeitenKunde_Click_1(object sender, EventArgs e) { }
        private void btnLoeschenKunde_Click_1(object sender, EventArgs e) { }
        private void btnNeuLeasing_Click_1(object sender, EventArgs e) { }
        private void btnLoeschenLeasing_Click_1(object sender, EventArgs e) { }
        private void txtSuche_TextChanged_1(object sender, EventArgs e) { }

        private void txtSucheMiet_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void lblAktivMiet_Click(object sender, EventArgs e)
        {

        }
        private void StatistikLaden()
        {
            lblVerfuegbar.Text = DataManager.Fahrzeuge
                .Count(f => f.Status == FahrzeugStatus.Verfuegbar).ToString();

            lblVermietet.Text = DataManager.Fahrzeuge
                .Count(f => f.Status == FahrzeugStatus.Vermietet).ToString();

            lblVerleast.Text = DataManager.Fahrzeuge
                .Count(f => f.Status == FahrzeugStatus.Verleast).ToString();

            lblAktivMiet.Text = DataManager.Mietvertraege
                .Count(m => m.Status == VertragStatus.Aktiv).ToString();

            lblAktivLeasing.Text = DataManager.Leasingvertraege
                .Count(l => l.Status == VertragStatus.Aktiv).ToString();

            lblUmsatzMiet.Text = DataManager.Mietvertraege
                .Sum(m => m.Gesamtpreis).ToString("F2") + " €";

            lblUmsatzLeasing.Text = DataManager.Leasingvertraege
                .Sum(l => l.Gesamtbetrag).ToString("F2") + " €";
        }

        private void dgvFahrzeuge_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}