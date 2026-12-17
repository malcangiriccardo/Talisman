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
    public partial class nomi_classi : Form
    {
        bool nome = false, classe = false;
        int i = 0;
        
        public nomi_classi()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void btn_prossimo_Click(object sender, EventArgs e)
        {
            if (i < dati_condivisi.n_giocatori)
            {
                if (nome && classe)
                {
                    i++;
                    lbl_giocatore.Text = "Giocatore " + (i + 1);
                }
                else
                {
                    MessageBox.Show("Non sono state inserite tutte le informazioni", "Errore", MessageBoxButtons.OK);
                }
            }
            
        }

        private void txt_nome_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_nome.Text))
            {
                nome = false;
            }
            else
            {
                nome =true;
                dati_condivisi.giocatori[i].nome = txt_nome.Text;
            }
        }
    }
}
