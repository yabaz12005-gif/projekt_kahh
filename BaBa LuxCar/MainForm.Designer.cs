namespace BaBa_LuxCar
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            panel1 = new Panel();
            btnLoeschen = new Button();
            btnBearbeiten = new Button();
            btnNeu = new Button();
            label1 = new Label();
            txtSuche = new TextBox();
            dgvFahrzeuge = new DataGridView();
            tabPage2 = new TabPage();
            dgvKunden = new DataGridView();
            panel2 = new Panel();
            btnLoeschenKunde = new Button();
            btnBearbeitenKunde = new Button();
            btnNeuKunde = new Button();
            txtSucheKunde = new TextBox();
            label2 = new Label();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            tabPage5 = new TabPage();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFahrzeuge).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKunden).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.AccessibleName = "";
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Location = new Point(0, 3);
            tabControl1.Margin = new Padding(3, 2, 3, 2);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(704, 332);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(panel1);
            tabPage1.Controls.Add(dgvFahrzeuge);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Margin = new Padding(3, 2, 3, 2);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3, 2, 3, 2);
            tabPage1.Size = new Size(696, 304);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Fahrzeuge";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnLoeschen);
            panel1.Controls.Add(btnBearbeiten);
            panel1.Controls.Add(btnNeu);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtSuche);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(3, 2);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(690, 38);
            panel1.TabIndex = 3;
            // 
            // btnLoeschen
            // 
            btnLoeschen.Location = new Point(466, 8);
            btnLoeschen.Margin = new Padding(3, 2, 3, 2);
            btnLoeschen.Name = "btnLoeschen";
            btnLoeschen.Size = new Size(82, 22);
            btnLoeschen.TabIndex = 4;
            btnLoeschen.Text = "Löschen";
            btnLoeschen.UseVisualStyleBackColor = true;
            btnLoeschen.Click += btnLoeschen_Click;
            // 
            // btnBearbeiten
            // 
            btnBearbeiten.Location = new Point(370, 8);
            btnBearbeiten.Margin = new Padding(3, 2, 3, 2);
            btnBearbeiten.Name = "btnBearbeiten";
            btnBearbeiten.Size = new Size(82, 22);
            btnBearbeiten.TabIndex = 3;
            btnBearbeiten.Text = "Bearbeiten";
            btnBearbeiten.UseVisualStyleBackColor = true;
            btnBearbeitenKunde.Click += btnBearbeitenKunde_Click;
            // 
            // btnNeu
            // 
            btnNeu.Location = new Point(271, 8);
            btnNeu.Margin = new Padding(3, 2, 3, 2);
            btnNeu.Name = "btnNeu";
            btnNeu.Size = new Size(82, 22);
            btnNeu.TabIndex = 2;
            btnNeu.Text = "Neu";
            btnNeu.UseVisualStyleBackColor = true;
            btnNeu.Click += btnNeu_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(117, 15);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 1;
            label1.Text = "Suche:";
            // 
            // txtSuche
            // 
            txtSuche.Location = new Point(11, 10);
            txtSuche.Margin = new Padding(3, 2, 3, 2);
            txtSuche.Name = "txtSuche";
            txtSuche.Size = new Size(110, 23);
            txtSuche.TabIndex = 0;
            // 
            // dgvFahrzeuge
            // 
            dgvFahrzeuge.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFahrzeuge.Location = new Point(6, 44);
            dgvFahrzeuge.Margin = new Padding(3, 2, 3, 2);
            dgvFahrzeuge.Name = "dgvFahrzeuge";
            dgvFahrzeuge.RowHeadersWidth = 51;
            dgvFahrzeuge.Size = new Size(687, 258);
            dgvFahrzeuge.TabIndex = 2;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvKunden);
            tabPage2.Controls.Add(panel2);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Margin = new Padding(3, 2, 3, 2);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3, 2, 3, 2);
            tabPage2.Size = new Size(696, 304);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Kunden";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvKunden
            // 
            dgvKunden.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKunden.Location = new Point(0, 52);
            dgvKunden.Name = "dgvKunden";
            dgvKunden.Size = new Size(696, 252);
            dgvKunden.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnLoeschenKunde);
            panel2.Controls.Add(btnBearbeitenKunde);
            panel2.Controls.Add(btnNeuKunde);
            panel2.Controls.Add(txtSucheKunde);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(690, 50);
            panel2.TabIndex = 0;
            // 
            // btnLoeschenKunde
            // 
            btnLoeschenKunde.Location = new Point(495, 19);
            btnLoeschenKunde.Name = "btnLoeschenKunde";
            btnLoeschenKunde.Size = new Size(75, 23);
            btnLoeschenKunde.TabIndex = 4;
            btnLoeschenKunde.Text = "Löschen";
            btnLoeschenKunde.UseVisualStyleBackColor = true;
            btnLoeschenKunde.Click += btnLoeschenKunde_Click;
            // 
            // btnBearbeitenKunde
            // 
            btnBearbeitenKunde.Location = new Point(389, 19);
            btnBearbeitenKunde.Name = "btnBearbeitenKunde";
            btnBearbeitenKunde.Size = new Size(75, 23);
            btnBearbeitenKunde.TabIndex = 3;
            btnBearbeitenKunde.Text = "Bearbeiten";
            btnBearbeitenKunde.UseVisualStyleBackColor = true;
            btnBearbeitenKunde.Click += btnBearbeitenKunde_Click_1;
            // 
            // btnNeuKunde
            // 
            btnNeuKunde.Location = new Point(284, 19);
            btnNeuKunde.Name = "btnNeuKunde";
            btnNeuKunde.Size = new Size(75, 23);
            btnNeuKunde.TabIndex = 2;
            btnNeuKunde.Text = "Neu";
            btnNeuKunde.UseVisualStyleBackColor = true;
            btnNeuKunde.Click += btnNeuKunde_Click;
            // 
            // txtSucheKunde
            // 
            txtSucheKunde.Location = new Point(67, 16);
            txtSucheKunde.Name = "txtSucheKunde";
            txtSucheKunde.Size = new Size(100, 23);
            txtSucheKunde.TabIndex = 1;
            txtSucheKunde.TextChanged += txtSucheKunde_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 19);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 0;
            label2.Text = "Suche:";
            // 
            // tabPage3
            // 
            tabPage3.Location = new Point(4, 24);
            tabPage3.Margin = new Padding(3, 2, 3, 2);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3, 2, 3, 2);
            tabPage3.Size = new Size(696, 304);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Mietverträge";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            tabPage4.Location = new Point(4, 24);
            tabPage4.Margin = new Padding(3, 2, 3, 2);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3, 2, 3, 2);
            tabPage4.Size = new Size(696, 304);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Leasingverträge";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // tabPage5
            // 
            tabPage5.Location = new Point(4, 24);
            tabPage5.Margin = new Padding(3, 2, 3, 2);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3, 2, 3, 2);
            tabPage5.Size = new Size(696, 304);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Statistik";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(tabControl1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            Text = "BaBa LuxCar";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFahrzeuge).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKunden).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TabPage tabPage5;
        private Label label1;
        private TextBox txtSuche;
        private DataGridView dgvFahrzeuge;
        private Panel panel1;
        private Button btnLoeschen;
        private Button btnBearbeiten;
        private Button btnNeu;
        private Panel panel2;
        private TextBox txtSucheKunde;
        private Label label2;
        private Button btnLoeschenKunde;
        private Button btnBearbeitenKunde;
        private Button btnNeuKunde;
        private DataGridView dgvKunden;
    }
}
