using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Talisman
{
    public partial class scelta_giocatori : Form
    {
        public scelta_giocatori()
        {
            InitializeComponent();
        }

        private void btn_conferma_Click(object sender, EventArgs e)
        {

            nomi_classi f2 = new nomi_classi();
            this.Hide();
            f2.ShowDialog();

        }

        private void nud_giocatori_ValueChanged(object sender, EventArgs e)
        {
            dati_condivisi.n_giocatori = Convert.ToInt16(nud_giocatori.Value);
        }
    }
}
