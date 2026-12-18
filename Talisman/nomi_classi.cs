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

        private void cmb_classe_SelectedIndexChanged(object sender, EventArgs e)
        {
            int[] scelte = new int[dati_condivisi.n_giocatori];
            switch (cmb_classe.SelectedIndex)
            {
                case 0:
                    for (int=j; i <= dati_condivisi.n_giocatori; i++)
                    {

                    }
                    scelte[i] = cmb_classe.SelectedIndex;
                    dati_condivisi.giocatori[i].classe = cmb_classe.Text;
                    break;

                case 1:
                    scelte[i] = cmb_classe.SelectedIndex;
                    dati_condivisi.giocatori[i].classe = cmb_classe.Text;
                    break;

                case 2:
                    scelte[i] = cmb_classe.SelectedIndex;
                    dati_condivisi.giocatori[i].classe = cmb_classe.Text;
                    break;

                case 3:
                    scelte[i] = cmb_classe.SelectedIndex;
                    dati_condivisi.giocatori[i].classe = cmb_classe.Text;
                    break;

                case 4:
                    scelte[i] = cmb_classe.SelectedIndex;
                    dati_condivisi.giocatori[i].classe = cmb_classe.Text;
                    break;

                case 5:
                    scelte[i] = cmb_classe.SelectedIndex;
                    dati_condivisi.giocatori[i].classe = cmb_classe.Text;
                    break;

                case 6:
                    scelte[i] = cmb_classe.SelectedIndex;
                    dati_condivisi.giocatori[i].classe = cmb_classe.Text;
                    break;

                case 7:
                    scelte[i] = cmb_classe.SelectedIndex;
                    dati_condivisi.giocatori[i].classe = cmb_classe.Text;
                    break;

                case 8:
                    scelte[i] = cmb_classe.SelectedIndex;
                    dati_condivisi.giocatori[i].classe = cmb_classe.Text;
                    break;

                case 9:
                    scelte[i] = cmb_classe.SelectedIndex;
                    dati_condivisi.giocatori[i].classe = cmb_classe.Text;
                    break;

                case 10:
                    scelte[i] = cmb_classe.SelectedIndex;
                    dati_condivisi.giocatori[i].classe = cmb_classe.Text;
                    break;

                case 11:
                    scelte[i] = cmb_classe.SelectedIndex;
                    dati_condivisi.giocatori[i].classe = cmb_classe.Text;
                    break;
            }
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
