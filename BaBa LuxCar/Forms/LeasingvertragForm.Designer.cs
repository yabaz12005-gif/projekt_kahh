namespace BaBa_LuxCar.Forms
{
    partial class LeasingvertragForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cboKunde = new ComboBox();
            cboFahrzeug = new ComboBox();
            dtpBeginn = new DateTimePicker();
            nudLaufzeit = new NumericUpDown();
            label6 = new Label();
            btnErstellen = new Button();
            btnAbbrechen = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            lblRate = new Label();
            lblGesamt = new Label();
            ((System.ComponentModel.ISupportInitialize)nudLaufzeit).BeginInit();
            SuspendLayout();
            // 
            // cboKunde
            // 
            cboKunde.FormattingEnabled = true;
            cboKunde.Location = new Point(129, 16);
            cboKunde.Name = "cboKunde";
            cboKunde.Size = new Size(121, 23);
            cboKunde.TabIndex = 0;
            cboKunde.Text = "Kunde:";
            // 
            // cboFahrzeug
            // 
            cboFahrzeug.FormattingEnabled = true;
            cboFahrzeug.Location = new Point(129, 45);
            cboFahrzeug.Name = "cboFahrzeug";
            cboFahrzeug.Size = new Size(121, 23);
            cboFahrzeug.TabIndex = 1;
            cboFahrzeug.Text = "Fahrzeug:";
            // 
            // dtpBeginn
            // 
            dtpBeginn.Location = new Point(129, 74);
            dtpBeginn.Name = "dtpBeginn";
            dtpBeginn.Size = new Size(200, 23);
            dtpBeginn.TabIndex = 2;
            // 
            // nudLaufzeit
            // 
            nudLaufzeit.Location = new Point(130, 105);
            nudLaufzeit.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            nudLaufzeit.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudLaufzeit.Name = "nudLaufzeit";
            nudLaufzeit.Size = new Size(120, 23);
            nudLaufzeit.TabIndex = 3;
            nudLaufzeit.Value = new decimal(new int[] { 24, 0, 0, 0 });
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(18, 172);
            label6.Name = "label6";
            label6.Size = new Size(84, 15);
            label6.TabIndex = 5;
            label6.Text = "Gesamtbetrag:";
            // 
            // btnErstellen
            // 
            btnErstellen.Location = new Point(18, 228);
            btnErstellen.Name = "btnErstellen";
            btnErstellen.Size = new Size(75, 23);
            btnErstellen.TabIndex = 6;
            btnErstellen.Text = "Vertrag erstellen";
            btnErstellen.UseVisualStyleBackColor = true;
            btnErstellen.Click += btnErstellen_Click;
            // 
            // btnAbbrechen
            // 
            btnAbbrechen.Location = new Point(129, 228);
            btnAbbrechen.Name = "btnAbbrechen";
            btnAbbrechen.Size = new Size(75, 23);
            btnAbbrechen.TabIndex = 7;
            btnAbbrechen.Text = "Abbrechen";
            btnAbbrechen.UseVisualStyleBackColor = true;
            btnAbbrechen.Click += btnAbbrechen_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 15);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 8;
            label1.Text = "Kunde:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 45);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 9;
            label2.Text = "Fahrzeug:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 76);
            label3.Name = "label3";
            label3.Size = new Size(89, 15);
            label3.TabIndex = 10;
            label3.Text = "Vertragsbeginn;";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 107);
            label4.Name = "label4";
            label4.Size = new Size(90, 15);
            label4.TabIndex = 11;
            label4.Text = "Laufzeit (Mon.):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 139);
            label5.Name = "label5";
            label5.Size = new Size(96, 15);
            label5.TabIndex = 12;
            label5.Text = "Monatliche Rate:";
            // 
            // lblRate
            // 
            lblRate.AutoSize = true;
            lblRate.Location = new Point(129, 140);
            lblRate.Name = "lblRate";
            lblRate.Size = new Size(37, 15);
            lblRate.TabIndex = 13;
            lblRate.Text = "0,00 €";
            // 
            // lblGesamt
            // 
            lblGesamt.AutoSize = true;
            lblGesamt.Location = new Point(129, 172);
            lblGesamt.Name = "lblGesamt";
            lblGesamt.Size = new Size(37, 15);
            lblGesamt.TabIndex = 14;
            lblGesamt.Text = "0,00 €";
            // 
            // LeasingvertragForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblGesamt);
            Controls.Add(lblRate);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnAbbrechen);
            Controls.Add(btnErstellen);
            Controls.Add(label6);
            Controls.Add(nudLaufzeit);
            Controls.Add(dtpBeginn);
            Controls.Add(cboFahrzeug);
            Controls.Add(cboKunde);
            Name = "LeasingvertragForm";
            Text = "LeasingvertragForm";
            Load += LeasingvertragForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudLaufzeit).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboKunde;
        private ComboBox cboFahrzeug;
        private DateTimePicker dtpBeginn;
        private NumericUpDown nudLaufzeit;
        private Label lblRate;
        private Label lblGesamt;
        private Label label6;
        private Button btnErstellen;
        private Button btnAbbrechen;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
     
    }
}