using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Cassa;
using Repository.Anagrafiche;
using Repository.Listini;
using Repository.Pacchetti;

namespace Cassa.Proxy
{
    public class ProxyArchivi
    {
        static public bool Refresh;

        private static List<Stagionalita> stagionalita;
        private static List<Periodi> periodi;
        private static List<Tariffa> tariffe;
        private static List<Listino> listini;
        private static List<Posizione> posizioni;
        private static List<IntervalloGiorni> intervalli;
        private static List<Operatore> operatori;
        private static List<PuntoVendita> puntivendita;
        private static List<Pacchetto> pacchetti;

        static private ProxyArchivi mInstance;
        static public ProxyArchivi Instance
        {
            get 
            {
                if (mInstance == null)
                {
                    mInstance = new ProxyArchivi();
                }
                return mInstance;
            }
        }
        
        private ProxyArchivi()
        { 
         
        }
        static public List<Stagionalita> Stagionalita
        {
            get 
            {
                if (stagionalita == null || Refresh)
                {
                    stagionalita = RepositoryCreator.repoTariffe.GetStagionalita();
                }
                return stagionalita;
            }
        }
        static public List<Periodi> Periodi
        {
            get
            {
                if (periodi == null || Refresh)
                {
                    stagionalita.ForEach(x=> periodi.AddRange( x.Periodi));
                }
                return periodi;
            }
        }
        static public List<Tariffa> Tariffe
        {
            get
            {
                if (tariffe == null || Refresh)
                {
                    tariffe = RepositoryCreator.repoTariffe.GetTariffe();
                }
                return tariffe;
            }
        }
        static public List<Listino> Listini
        {
            get
            {
                if (listini == null || Refresh)
                {
                    listini = RepositoryCreator.repoTariffe.GetListini();
                }
                return listini;
            }
        }
        static public List<Posizione> Posizioni
        {
            get
            {
                if (posizioni == null || Refresh)
                {
                    posizioni = RepositoryCreator.repoTariffe.GetPosizioni();
                }
                return posizioni;
            }
        }
        static public List<IntervalloGiorni> Intervalli
        {
            get
            {
                if (intervalli == null || Refresh)
                {
                    intervalli = RepositoryCreator.repoTariffe.GetIntervalloGiorni();
                }
                return intervalli;
            }
        }
        static public List<Operatore> Operatori
        {
            get
            {
                if (operatori == null || Refresh)
                {
                    operatori = RepositoryCreator.repoAna.GetOperatori();
                }
                return operatori;
            }
        }
        static public List<PuntoVendita> PuntiVendita
        {
            get
            {
                if (puntivendita == null || Refresh)
                {
                    puntivendita = RepositoryCreator.repoAna.GetPuntivendita();
                }
                return puntivendita;
            }
        }
        static public List<Pacchetto> Pacchetti
        {
            get
            {
                if (pacchetti == null || Refresh)
                {
                    pacchetti = RepositoryCreator.repoPacchetti.GetPacchetti();
                }
                return pacchetti;
            }
        }
        static public IntervalloGiorni IntervalloFromDate(DateTime dal, DateTime al)
        {
            int giorni = al.Subtract(dal).Days + 1;
            IntervalloGiorni intervallo = Intervalli.Where(i => i.Da <= giorni && i.A >= giorni).FirstOrDefault();
            return intervallo; 
        }
        public static decimal GetTariffa(Listino listino, Pacchetto pacchetto, Posizione posizione, DateTime dal, DateTime al, IntervalloGiorni intervallo)
        {
            // ricerca sulle tariffe del listino al cambiamento del listino stesso
            Stagionalita stagionalita = new Stagionalita();
            decimal totale = 0;

            if (intervallo==null || intervallo.ID == 0)
                intervallo = Proxy.ProxyArchivi.IntervalloFromDate(dal, al);

            if (dal <= al)
            {
                for (DateTime d = dal; d <= al; d = d.AddDays(1))
                {

                    stagionalita = ProxyArchivi.Stagionalita.DefaultIfEmpty(new Stagionalita() { ID=0 }).FirstOrDefault(x => x.ContainsDate(d));
                    
                    if (Proxy.ProxyArchivi.Tariffe.Exists(t => t.Listino.Equals(listino) && t.Pacchetto.Equals(pacchetto) && t.Posizione.Equals(posizione) && t.IntervalloGiorni.Equals(intervallo) && t.Stagionalita.Equals(stagionalita)))
                    {
                        totale += Proxy.ProxyArchivi.Tariffe.First(t => t.Listino.Equals(listino) && t.Pacchetto.Equals(pacchetto) && t.Posizione.Equals(posizione) && t.IntervalloGiorni.Equals(intervallo) && t.Stagionalita.Equals(stagionalita)).Importo;
                    }
                }
                // inserire qui la mezza tariffa
            }
            return totale;
        }
    }
}
