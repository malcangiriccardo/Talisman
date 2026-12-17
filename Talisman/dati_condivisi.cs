using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talisman
{

    public struct stat_player
    {
        public int x, y, vita, astuzia, forza, fato, soldi;
        public string compagni, stati_speciali, classe, equip, nome;
    }

    public struct casella
    {
        public int x, y;
        public string stati_speciali, mostri;
    }

    internal static class dati_condivisi
    {

        public static int n_giocatori = 2;

        public static stat_player[] giocatori = new stat_player[6];
    
    }
}
