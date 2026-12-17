namespace Talisman
{
    partial class scelta_giocatori
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.nud_giocatori = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_conferma = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nud_giocatori)).BeginInit();
            this.SuspendLayout();
            // 
            // nud_giocatori
            // 
            this.nud_giocatori.Location = new System.Drawing.Point(96, 129);
            this.nud_giocatori.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.nud_giocatori.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nud_giocatori.Name = "nud_giocatori";
            this.nud_giocatori.Size = new System.Drawing.Size(120, 20);
            this.nud_giocatori.TabIndex = 0;
            this.nud_giocatori.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nud_giocatori.ValueChanged += new System.EventHandler(this.nud_giocatori_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(86, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Inserire il numero di giocatori";
            // 
            // btn_conferma
            // 
            this.btn_conferma.Location = new System.Drawing.Point(119, 202);
            this.btn_conferma.Name = "btn_conferma";
            this.btn_conferma.Size = new System.Drawing.Size(75, 23);
            this.btn_conferma.TabIndex = 2;
            this.btn_conferma.Text = "conferma";
            this.btn_conferma.UseVisualStyleBackColor = true;
            this.btn_conferma.Click += new System.EventHandler(this.btn_conferma_Click);
            // 
            // scelta_giocatori
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(312, 289);
            this.Controls.Add(this.btn_conferma);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nud_giocatori);
            this.Name = "scelta_giocatori";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.nud_giocatori)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nud_giocatori;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_conferma;
    }
}

