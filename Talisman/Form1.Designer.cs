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
            ((System.ComponentModel.ISupportInitialize)(this.nud_giocatori)).BeginInit();
            this.SuspendLayout();
            // 
            // nud_giocatori
            // 
            this.nud_giocatori.Location = new System.Drawing.Point(331, 185);
            this.nud_giocatori.Maximum = new decimal(new int[] {
            4,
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
            // 
            // scelta_giocatori
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.nud_giocatori);
            this.Name = "scelta_giocatori";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.nud_giocatori)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nud_giocatori;
    }
}

