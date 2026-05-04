using BaBa_LuxCar.Models;

namespace BaBa_LuxCar.Forms
{
    public partial class FahrzeugForm : Form
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Fahrzeug Fahrzeug { get; set; }

        public FahrzeugForm(Fahrzeug fahrzeug = null)
        {
            InitializeComponent();

            if (fahrzeug != null)
            {
                Fahrzeug = fahrzeug;
                FuelleFelder();
            }
            else
            {
                Fahrzeug = new Fahrzeug();
            }
        }

        private void FuelleFelder()
        {
            txtMarke.Text = Fahrzeug.Marke;
            txtModell.Text = Fahrzeug.Modell;
            txtBaujahr.Text = Fahrzeug.Baujahr.ToString();
            txtFarbe.Text = Fahrzeug.Farbe;
            txtKm.Text = Fahrzeug.Kilometerstand.ToString();
            txtMietpreis.Text = Fahrzeug.MietpreisProTag.ToString();
            txtLeasing.Text = Fahrzeug.LeasingRateProMonat.ToString();
            cboStatus.SelectedItem = Fahrzeug.Status.ToString();
        }

        private void btnSpeichern_Click(object sender, EventArgs e)
        {
            // Eingabeprüfung
            if (string.IsNullOrWhiteSpace(txtMarke.Text) ||
                string.IsNullOrWhiteSpace(txtModell.Text))
            {
                MessageBox.Show("Bitte Marke und Modell eingeben!",
                    "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtBaujahr.Text, out int baujahr) || baujahr < 1990 || baujahr > 2026)
            {
                MessageBox.Show("Baujahr muss zwischen 1990 und 2026 liegen!",
                    "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtMietpreis.Text, out decimal mietpreis) || mietpreis <= 0)
            {
                MessageBox.Show("Mietpreis muss größer als 0 sein!",
                    "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtLeasing.Text, out decimal leasing) || leasing <= 0)
            {
                MessageBox.Show("Leasingrate muss größer als 0 sein!",
                    "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Daten speichern
            Fahrzeug.Marke = txtMarke.Text;
            Fahrzeug.Modell = txtModell.Text;
            Fahrzeug.Baujahr = baujahr;
            Fahrzeug.Farbe = txtFarbe.Text;
            Fahrzeug.Kilometerstand = int.TryParse(txtKm.Text, out int km) ? km : 0;
            Fahrzeug.MietpreisProTag = mietpreis;
            Fahrzeug.LeasingRateProMonat = leasing;
            Fahrzeug.Status = (FahrzeugStatus)Enum.Parse(typeof(FahrzeugStatus), cboStatus.SelectedItem.ToString());

            DialogResult = DialogResult.OK;
            Close();
        }

        private void InitializeComponent()
        {
            btnAbbrechen = new Button();
            btnSpeichern = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtMarke = new TextBox();
            txtModell = new TextBox();
            txtBaujahr = new TextBox();
            txtFarbe = new TextBox();
            txtKm = new TextBox();
            txtMietpreis = new TextBox();
            txtLeasing = new TextBox();
            cboStatus = new ComboBox();
            SuspendLayout();
            // 
            // btnAbbrechen
            // 
            btnAbbrechen.Location = new Point(20, 350);
            btnAbbrechen.Name = "btnAbbrechen";
            btnAbbrechen.Size = new Size(94, 29);
            btnAbbrechen.TabIndex = 8;
            btnAbbrechen.Text = "Abbrechen";
            btnAbbrechen.UseVisualStyleBackColor = true;
            btnAbbrechen.Click += btnAbbrechen_Click_1;
            // 
            // btnSpeichern
            // 
            btnSpeichern.Location = new Point(206, 350);
            btnSpeichern.Name = "btnSpeichern";
            btnSpeichern.Size = new Size(94, 29);
            btnSpeichern.TabIndex = 9;
            btnSpeichern.Text = "Speichern";
            btnSpeichern.UseVisualStyleBackColor = true;
            btnSpeichern.Click += btnSpeichern_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 10;
            label1.Text = "Marke:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 60);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 11;
            label2.Text = "Modell:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 100);
            label3.Name = "label3";
            label3.Size = new Size(50, 15);
            label3.TabIndex = 12;
            label3.Text = "Baujahr:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 140);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 13;
            label4.Text = "Farbe:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 180);
            label5.Name = "label5";
            label5.Size = new Size(90, 15);
            label5.TabIndex = 14;
            label5.Text = "Kilometerstand:";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 220);
            label6.Name = "label6";
            label6.Size = new Size(83, 15);
            label6.TabIndex = 15;
            label6.Text = "Mietpreis/Tag:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(20, 260);
            label7.Name = "label7";
            label7.Size = new Size(110, 15);
            label7.TabIndex = 16;
            label7.Text = "Leasingrate/Monat:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(20, 300);
            label8.Name = "label8";
            label8.Size = new Size(45, 15);
            label8.TabIndex = 17;
            label8.Text = "Status: ";
            // 
            // txtMarke
            // 
            txtMarke.Location = new Point(150, 20);
            txtMarke.Name = "txtMarke";
            txtMarke.Size = new Size(150, 23);
            txtMarke.TabIndex = 18;
            // 
            // txtModell
            // 
            txtModell.Location = new Point(150, 60);
            txtModell.Name = "txtModell";
            txtModell.Size = new Size(150, 23);
            txtModell.TabIndex = 19;
            // 
            // txtBaujahr
            // 
            txtBaujahr.Location = new Point(150, 100);
            txtBaujahr.Name = "txtBaujahr";
            txtBaujahr.Size = new Size(150, 23);
            txtBaujahr.TabIndex = 20;
            // 
            // txtFarbe
            // 
            txtFarbe.Location = new Point(150, 140);
            txtFarbe.Name = "txtFarbe";
            txtFarbe.Size = new Size(150, 23);
            txtFarbe.TabIndex = 21;
            // 
            // txtKm
            // 
            txtKm.Location = new Point(150, 180);
            txtKm.Name = "txtKm";
            txtKm.Size = new Size(150, 23);
            txtKm.TabIndex = 22;
            // 
            // txtMietpreis
            // 
            txtMietpreis.Location = new Point(150, 220);
            txtMietpreis.Name = "txtMietpreis";
            txtMietpreis.Size = new Size(150, 23);
            txtMietpreis.TabIndex = 23;
            // 
            // txtLeasing
            // 
            txtLeasing.Location = new Point(150, 260);
            txtLeasing.Name = "txtLeasing";
            txtLeasing.Size = new Size(150, 23);
            txtLeasing.TabIndex = 24;
            // 
            // cboStatus
            // 
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[] { "Verfuegbar", "Vermietet", "Verleast", "InWartung" });
            cboStatus.Location = new Point(150, 300);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(150, 23);
            cboStatus.TabIndex = 25;
            // 
            // FahrzeugForm
            // 
            ClientSize = new Size(602, 457);
            Controls.Add(cboStatus);
            Controls.Add(txtLeasing);
            Controls.Add(txtMietpreis);
            Controls.Add(txtKm);
            Controls.Add(txtFarbe);
            Controls.Add(txtBaujahr);
            Controls.Add(txtModell);
            Controls.Add(txtMarke);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSpeichern);
            Controls.Add(btnAbbrechen);
            Name = "FahrzeugForm";
            Load += FahrzeugForm_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        private void btnAbbrechen_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void FahrzeugForm_Load(object sender, EventArgs e)
        {

        }
        private Button btnAbbrechen;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtMarke;
        private TextBox txtModell;
        private TextBox txtBaujahr;
        private TextBox txtFarbe;
        private TextBox txtKm;
        private TextBox txtMietpreis;
        private TextBox txtLeasing;
        private ComboBox cboStatus;
        private Button btnSpeichern;

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnAbbrechen_Click_1(object sender, EventArgs e)
        {

        }
    }
}