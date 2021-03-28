using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.Occupazione;
using Repository.Mappa;

namespace Cassa.FormsProgramma.Lsg
{
    public static class Funzioni
    {
        static public string GetPuntoVenditaPerRigaChiusura(Vendita v, Settore settoreAttivo)
        {
            if (v == null) return Program.PuntoVenditaSelezionato.Insegna;

            if (v.DettagliIsProdotto.Count == 0)
            {
                if (settoreAttivo == null) return "UFF?";
                return settoreAttivo.Zona.Descrizione;
            }

            return v.DettagliIsProdotto.First().Settore.Zona.Descrizione;

        }
    }
}
