namespace BaBa_LuxCar.Forms
{
    partial class MietvertragForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            cboKunde = new ComboBox();
            cboFahrzeug = new ComboBox();
            dtpStart = new DateTimePicker();
            dtpEnde = new DateTimePicker();
            lblPreis = new Label();
            btnErstellen = new Button();
            btnAbbrechen = new Button();
            SuspendLayout();

            label1.AutoSize = true;
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 0;
            label1.Text = "Kunde:";

            label2.AutoSize = true;
            label2.Location = new Point(20, 60);
            label2.Name = "label2";
            label2.Size = new Size(71, 20);
            label2.TabIndex = 1;
            label2.Text = "Fahrzeug:";

            label3.AutoSize = true;
            label3.Location = new Point(20, 101);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 2;
            label3.Text = "Startdatum:";

            label4.AutoSize = true;
            label4.Location = new Point(20, 142);
            label4.Name = "label4";
            label4.Size = new Size(80, 20);
            label4.TabIndex = 3;
            label4.Text = "Enddatum:";

            label5.AutoSize = true;
            label5.Location = new Point(20, 189);
            label5.Name = "label5";
            label5.Size = new Size(94, 20);
            label5.TabIndex = 4;
            label5.Text = "Gesamtpreis:";

            cboKunde.FormattingEnabled = true;
            cboKunde.Location = new Point(147, 22);
            cboKunde.Name = "cboKunde";
            cboKunde.Size = new Size(200, 28);
            cboKunde.TabIndex = 5;

            cboFahrzeug.FormattingEnabled = true;
            cboFahrzeug.Location = new Point(147, 57);
            cboFahrzeug.Name = "cboFahrzeug";
            cboFahrzeug.Size = new Size(200, 28);
            cboFahrzeug.TabIndex = 6;
            cboFahrzeug.SelectedIndexChanged += cboFahrzeug_SelectedIndexChanged;

            dtpStart.Location = new Point(147, 101);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(250, 27);
            dtpStart.TabIndex = 7;
            dtpStart.ValueChanged += dtpStart_ValueChanged;

            dtpEnde.Location = new Point(147, 142);
            dtpEnde.Name = "dtpEnde";
            dtpEnde.Size = new Size(250, 27);
            dtpEnde.TabIndex = 8;
            dtpEnde.ValueChanged += dtpEnde_ValueChanged;

            lblPreis.AutoSize = true;
            lblPreis.Location = new Point(150, 189);
            lblPreis.Name = "lblPreis";
            lblPreis.Size = new Size(48, 20);
            lblPreis.TabIndex = 9;
            lblPreis.Text = "0,00 €";

            btnErstellen.Location = new Point(20, 261);
            btnErstellen.Name = "btnErstellen";
            btnErstellen.Size = new Size(178, 29);
            btnErstellen.TabIndex = 10;
            btnErstellen.Text = "Vertrag erstellen";
            btnErstellen.UseVisualStyleBackColor = true;
            btnErstellen.Click += btnErstellen_Click;

            btnAbbrechen.Location = new Point(220, 261);
            btnAbbrechen.Name = "btnAbbrechen";
            btnAbbrechen.Size = new Size(177, 29);
            btnAbbrechen.TabIndex = 11;
            btnAbbrechen.Text = "Abbrechen";
            btnAbbrechen.UseVisualStyleBackColor = true;
            btnAbbrechen.Click += btnAbbrechen_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAbbrechen);
            Controls.Add(btnErstellen);
            Controls.Add(lblPreis);
            Controls.Add(dtpEnde);
            Controls.Add(dtpStart);
            Controls.Add(cboFahrzeug);
            Controls.Add(cboKunde);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "MietvertragForm";
            Text = "Neuer Mietvertrag";
            Load += MietvertragForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox cboKunde;
        private ComboBox cboFahrzeug;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnde;
        private Label lblPreis;
        private Button btnErstellen;
        private Button btnAbbrechen;
    }
}