using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using Repository.Anagrafiche;
using Repository.Incassi;
using Repository.Listini;
using Repository.Mappa;
using Repository.Occupazione;
using Repository.Pacchetti;

namespace Repository.Proxy
{
    public class ProxyArchivi
    {
        public RepositoryCreator RepositoryAttivo;

        public bool Refresh;

        private List<Stagionalita> stagionalita;
        
        private List<Periodi> periodi=new List<Periodi>();

        private List<Tariffa> tariffe;
        private List<Listino> listini;
        private List<Posizione> posizioni;
        private List<IntervalloGiorni> intervalli;
        private List<Operatore> operatori;
        private List<PuntoVendita> puntivendita;
        private List<Pacchetto> pacchetti;
        private List<Bagnino> bagnini;

        private List<TipoVoceDettaglioContratto> tipovocevendita;
        private List<Convenzione> convenzioni;
        private List<CanaleDiVendita> canaledivendita;

        private List<Settore> settori;
        private List<Zona> zone;

        private List<ModalitaIncasso> modalitaincasso;
        private List<TipoIncasso> tipoincasso;
        

        public ProxyArchivi(string serverSql, string databaseSql, string usernameSql, string passwordSql)
        {
            RepositoryAttivo = new RepositoryCreator(serverSql, databaseSql, usernameSql, passwordSql);
        }

        public List<Stagionalita> Stagionalita
        {
            get
            {
                if (stagionalita == null || Refresh)
                {
                    stagionalita = RepositoryAttivo.RepoTariffe.GetStagionalita();
                }
                return stagionalita;
            }
        }
        public List<Periodi> Periodi
        {
            get
            {
                if (periodi == null || Refresh)
                {
                    stagionalita.ForEach(x => periodi.AddRange(x.Periodi));
                }
                return periodi;
            }
        }
        public List<Tariffa> Tariffe
        {
            get
            {
                if (tariffe == null || Refresh)
                {
                    tariffe = RepositoryAttivo.RepoTariffe.GetTariffe();
                }
                return tariffe;
            }
        }
        public List<Listino> Listini
        {
            get
            {
                if (listini == null || Refresh)
                {
                    listini = RepositoryAttivo.RepoTariffe.GetListini();
                }
                return listini;
            }
        }
        public List<Posizione> Posizioni
        {
            get
            {
                if (posizioni == null || Refresh)
                {
                    posizioni = RepositoryAttivo.RepoTariffe.GetPosizioni();
                }
                return posizioni;
            }
        }
        public List<IntervalloGiorni> Intervalli
        {
            get
            {
                if (intervalli == null || Refresh)
                {
                    intervalli = RepositoryAttivo.RepoTariffe.GetIntervalloGiorni();
                }
                return intervalli;
            }
        }

        public List<Bagnino> Bagnini
        {
            get
            {
                if (bagnini == null || Refresh)
                {
                    bagnini = RepositoryAttivo.RepoAna.GetBagnini();
                }
                return bagnini;
            }
        }

        public List<Operatore> Operatori
        {
            get
            {
                if (operatori == null || Refresh)
                {
                    operatori = RepositoryAttivo.RepoAna.GetOperatori();
                }
                return operatori;
            }
        }
        public List<PuntoVendita> PuntiVendita
        {
            get
            {
                if (puntivendita == null || Refresh)
                {
                    puntivendita = RepositoryAttivo.RepoAna.GetPuntivendita();
                }
                return puntivendita;
            }
        }
        public List<Pacchetto> Pacchetti
        {
            get
            {
                if (pacchetti == null || Refresh)
                {
                    pacchetti = RepositoryAttivo.RepoPacchetti.GetPacchetti();
                }
                return pacchetti;
            }
        }
        public IntervalloGiorni IntervalloFromDate(DateTime dal, DateTime al, bool stagionale)
        {
            int giorni = al.Subtract(dal).Days + 1;
            IntervalloGiorni intervallo = Intervalli.Where(i => (i.Da <= giorni && i.A >= giorni) && i.Stagionale==stagionale).FirstOrDefault();
            return intervallo;
        }
        public List<TipoVoceDettaglioContratto> TipoVoceVendita
        {
            get
            {
                if (tipovocevendita == null || Refresh)
                {
                    tipovocevendita = RepositoryAttivo.RepoOccupazione.GetTipoVoceVendita();
                }
                return tipovocevendita;
            }
        }
        public List<Convenzione> Convenzioni
        {
            get
            {
                if (convenzioni == null || Refresh)
                {
                    convenzioni = RepositoryAttivo.RepoAna.GetConvenzioni();
                }
                return convenzioni;
            }
        }
        public List<CanaleDiVendita> CanaliDiVendita
        {
            get
            {
                if (canaledivendita == null || Refresh)
                {
                    canaledivendita = RepositoryAttivo.RepoOccupazione.GetCanaliVendita();
                }
                return canaledivendita;
            }
        }
        public List<Zona> Zone
        {
            get
            {
                if (zone == null || Refresh)
                {
                    zone = RepositoryAttivo.RepoMappa.GetZone();
                }
                return zone;
            }
        }

        public List<Settore> Settori
        {
            get
            {
                if (settori == null || Refresh)
                {
                    settori = RepositoryAttivo.RepoMappa.GetSettori();
                }
                return settori;
            }
        }
        public List<Buono> Buoni
        {
            get
            {
                return RepositoryAttivo.RepoIncassi.GetBuoni();
            }
        }
        public List<ModalitaIncasso> ModalitaIncasso
        {
            get
            {
                if (modalitaincasso == null || Refresh)
                {
                    modalitaincasso = RepositoryAttivo.RepoIncassi.GetModalitaIncasso();
                }
                return modalitaincasso;
            }
        }
        public List<TipoIncasso> TipoIncasso
        {
            get
            {
                if (tipoincasso == null || Refresh)
                {
                    tipoincasso = RepositoryAttivo.RepoIncassi.GetTipoIncasso();
                }
                return tipoincasso;
            }
        }
        
        public decimal GetTariffa(Listino listino, Pacchetto pacchetto, Posizione posizione, DateTime dal, DateTime al)
        {
            return RepositoryAttivo.RepoTariffe.GetTariffaPacchetto(listino, pacchetto, posizione, dal, al);
        }
        
        public decimal GetTariffa(Listino listino, Vendita v)
        {
            // ricerca sulle tariffe del listino al cambiamento del listino stesso
            decimal totale = 0;

            if (v == null) return 0;
            if (v.Dettagli == null) return 0;

            IntervalloGiorni intervallo = IntervalloFromDate(v.Dal, v.Al, v.Stagionale); 

            Pacchetto pacchetto;
            Posizione posizione;

            if (v.Dal <= v.Al)
            {
                if (v.Stagionale)
                {
                    List<DettaglioVendita> lista = v.Dettagli.Where(x => x.IsProdotto).ToList();
                    foreach (DettaglioVendita itemO in lista)
                    {
                        Tariffa tariffaTrovata = Tariffe.Find(x => x.Stagionalita.Stagionale && x.Pacchetto.Equals(itemO.Pacchetto) && x.Posizione.Equals(itemO.Posizione) && x.Listino.Equals(listino) && x.IntervalloGiorni.Equals(intervallo));
                        if (tariffaTrovata != null)
                        {
                            // calcolo la tariffa in relazione ai giorni del periodo
                            totale += tariffaTrovata.Importo * (itemO.Al.Subtract(itemO.Dal).Days + 1) / (v.Al.Subtract(v.Dal).Days + 1);
                        }
                    }
                    List<DettaglioVendita> listaSupplementi = v.Dettagli.Where(x => x.IsAccesorio).ToList();
                    foreach (DettaglioVendita itemS in listaSupplementi)
                    {
                        Tariffa tariffaTrovata = Tariffe.Find(x => x.Stagionalita.Stagionale && x.Pacchetto.Equals(itemS.Pacchetto) && x.Posizione.Equals(itemS.Posizione) && x.Listino.Equals(listino));
                        if (tariffaTrovata != null)
                        {
                            totale += tariffaTrovata.Importo * (itemS.Al.Subtract(itemS.Dal).Days + 1) / (v.Al.Subtract(v.Dal).Days + 1);
                        }
                    }
                }
                else
                {
                    foreach (DettaglioVendita item in v.Dettagli)
                    {
                        decimal importoDettaglio = 0;
                        for (DateTime d = item.Dal; d <= item.Al; d = d.AddDays(1))
                        {
                            DettaglioVendita dettaglio = item;
                            pacchetto = dettaglio.Pacchetto;
                            posizione = dettaglio.Posizione;

                            Stagionalita stagionalita = Stagionalita.Find(x => x.ContainsDate(d));
                            if (stagionalita != null)
                            {
                                Tariffa ta = Tariffe.Find(t => t.Listino.Equals(listino) && t.Pacchetto.Equals(pacchetto) && t.Posizione.Equals(posizione) && t.IntervalloGiorni.Equals(intervallo) && t.Stagionalita.Equals(stagionalita));
                                if (ta != null)
                                {
                                    if (d == v.Dal && v.MezzaGiornata)
                                    { totale += ta.ImportoMezza; importoDettaglio += ta.ImportoMezza; }
                                    else
                                    { totale += ta.Importo / ta.Divisore; importoDettaglio += ta.Importo / ta.Divisore; }
                                }
                            }
                        }
                        item.ImportoLordo = importoDettaglio;
                    }
                }
            }
            return totale;
        }

    }
}
