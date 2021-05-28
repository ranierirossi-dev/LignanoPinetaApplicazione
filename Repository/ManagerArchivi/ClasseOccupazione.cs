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
using Repository.Fatture;
using Crud;

namespace Repository.ManagerArchivi
{
    public class ClasseOccupazione
    {
        private readonly Crud.ConnessioneSql conn;

        private readonly Proxy.ProxyArchivi proxyLocale;

        public ClasseOccupazione(string server, string database, string username, string password)
        {
            SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder
            {
                DataSource = server,
                InitialCatalog = database,
                UserID = username,
                Password = password
            };
            conn = new Crud.ConnessioneSql(sb.ConnectionString);
            proxyLocale = new Proxy.ProxyArchivi(server, database, username, password);
        }


        public List<VenditeInternetDaStampare> GetVenditeInternetDaStampare()
        {
            return conn.GetDatasetFromStored("GetVenditeInternetNonStampate").Tables[0].DataTableToList<VenditeInternetDaStampare>();
        }

        public void ImpostaVenditaInternetStampata(int idvendita)
        {
            conn.ExecuteSql($"UPDATE OCCUPAZIONE.VENDITE SET STAMPATA_INTERNET=1 WHERE ID = {idvendita}");
        }


        #region Ospiti
        public List<Ospite> GetOspitiPosto(DateTime data, int idsettore, int riga, int colonna)
        {
            string str = "SELECT * FROM OCCUPAZIONE.OSPITI WHERE ISNULL(ANNULLATO,0)=0 AND (@DATA BETWEEN DAL AND AL) AND IDSETTORE = @IDSETTORE AND RIGA = @RIGA AND COLONNA = @COLONNA ";
            return conn.GetDataTable(str, new List<SqlParameter>()
                { 
                    new SqlParameter("data", data),
                    new SqlParameter("idsettore", idsettore),
                    new SqlParameter("riga", riga),
                    new SqlParameter("colonna", colonna)
                }
            ).DataTableToList<Ospite>();
        }

        public List<Ospite> GetListaOspitiSettore(DateTime data, int idsettore)
        {
            string str = "SELECT * FROM OCCUPAZIONE.OSPITI WHERE ISNULL(ANNULLATO,0)=0 AND (@DATA BETWEEN DAL AND AL) AND IDSETTORE = @IDSETTORE";
            return conn.GetDataTable(str, new List<SqlParameter>()
                {
                    new SqlParameter("data", data),
                    new SqlParameter("idsettore", idsettore)
                }
            ).DataTableToList<Ospite>();
        }

        #endregion


        #region Ordini di Servizio

        public List<SettoriBagnini> GetListaSettoriBagnini()
        {
            return conn.GetDataTable("select * from vwSettoriBagnini").DataTableToList<SettoriBagnini>();
        }
        public List<OdsRecord> OdsArrivi(DateTime data)
        {
            try
            {
                return conn.GetDatasetFromStored("OdsArrivi", new List<SqlParameter>() { new SqlParameter("DATA", data) }).Tables[0].DataTableToList<OdsRecord>();
            }
            catch (Exception)
            {
                return null;
            }
        }
        public List<OdsRecord> OdsPresenti(DateTime data)
        {
            try
            {
                return conn.GetDatasetFromStored("OdsPresenti", new List<SqlParameter>() { new SqlParameter("DATA", data) }).Tables[0].DataTableToList<OdsRecord>();
            }
            catch (Exception)
            {
                return null;
            }
        }
        public List<OdsRecord> OdsPartiteIeri(DateTime data)
        {
            try
            {
                return conn.GetDatasetFromStored("OdsPartenze", new List<SqlParameter>() { new SqlParameter("DATA", data) }).Tables[0].DataTableToList<OdsRecord>(); 
            }
            catch (Exception)
            {
                return null;
            }
        }

        #endregion

        #region DensitaOccupazione
        public List<OdsRecord> GetDensita(DateTime data)
        {
            try
            {
                return conn.GetDatasetFromStored("OdsArrivi", new List<SqlParameter>() { new SqlParameter("DATA", data) }).Tables[0].DataTableToList<OdsRecord>();
            }
            catch (Exception)
            {
                return null;
            }
        }

        #endregion

        #region Controllo Prenotazioni
        public List<VenditaControlloContabile> GetVenditePerControlloContabile(DateTime dal, DateTime al, int idsettore)
        {
            try
            {
                List<VenditaControlloContabile> ods = conn.GetDataTable("SELECT * FROM vwControlloIncassiVendite WHERE DAL BETWEEN @DAL AND @AL AND IDSETTORE = @IDSETTORE",
                    new List<SqlParameter>() { new SqlParameter("DAL", dal), new SqlParameter("AL", al), new SqlParameter("idsettore",idsettore) }).DataTableToList<VenditaControlloContabile>();


                ods.ForEach(x => {

                    double quotaGiornaliera = Convert.ToDouble(x.Netto) / (x.Al.Subtract(x.Dal).TotalDays + 1);
                    if (quotaGiornaliera != 0)
                    {
                        double giorniCoperti = Convert.ToDouble(x.Incassato) / quotaGiornaliera;
                        x.DataScadenzaCopertura = x.Dal.AddDays(giorniCoperti).Date;
                    }
                    else
                    {
                        x.DataScadenzaCopertura = x.Dal;
                    }
                });

                return ods;
            }
            catch (Exception)
            {
                return null;
            }
        }
        
        #endregion

        public int FromUfficioLpToIdSettore(int ufficio)
        {
            switch (ufficio)
            {
                case 1:
                    return 79;
                case 2:
                    return 78;
                case 3:
                    return 80;
                case 4:
                    return 81;
                case 5:
                    return 82;
                case 6:
                    return 83;
                case 7:
                    return 84;
                default:
                    return 0;
            }
        }
        public int FromIdSettoreToUfficioLp(int idsettore)
        {
            switch (idsettore)
            {
                case 79:
                    return 1;
                case 78:
                    return 2;
                case 80:
                    return 3;
                case 81:
                    return 4;
                case 82:
                    return 5;
                case 83:
                    return 6;
                case 84:
                    return 7;
                default:
                    return 0;
            }
        }
        public bool EliminaDettagliDaVendita(Vendita v)
        {
            try
            {
                v = GetSingolaVendita(v.ID);
                if (v.Dettagli != null)
                { 
                    proxyLocale.RepositoryAttivo.RepoOccupazione.Delete(v.Dettagli); 
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public List<Posto> GetPostiOccupati(DateTime dal, DateTime al, Settore settore)
        {
            List<SqlParameter> listaparametri = new List<SqlParameter>
            {
                new SqlParameter("DAL", dal),
                new SqlParameter("AL", al),
                new SqlParameter("IDSETTORE", settore.ID)
            };

            DataSet ds = conn.GetDatasetFromStored("GetSituazioneDalAl", listaparametri);

            return RimappaturaDsSuClasseOccupazione(ds, dal, al);
        }
        public List<Vendita> GetOccupazione(DateTime dal, DateTime al, Settore settore)
        {
            List<SqlParameter> listaparametri = new List<SqlParameter>
            {
                new SqlParameter("DAL", dal),
                new SqlParameter("AL", al),
                new SqlParameter("IDSETTORE", settore.ID)
            };

            DataSet ds = conn.GetDatasetFromStored("GetSituazioneDalAl", listaparametri);

            return RimappaturaDsSolaOccupazione(ds);
        }
        public Vendita GetSingolaVendita(int idvendita)
        {
            List<SqlParameter> listaparametri = new List<SqlParameter>
            {
                new SqlParameter("IDVENDITA", idvendita)
            };
            DataSet ds = conn.GetDatasetFromStored("GetInfoVendita", listaparametri);

            var ret = RimappaturaDsSingolaVendita(ds);

            if (ret == null) return null;
            if (ret.Count == 0) return null;
            return ret[0];
        }
        public Vendita GetSingolaVenditaDaDettaglio(int iddettaglio)
        {
            string sql = "SELECT IDVENDITA FROM OCCUPAZIONE.DETTAGLIVENDITA WHERE ID = @ID;";
            try
            {
                int idvendita = conn.GetDataTable(sql, new List<SqlParameter>() { new SqlParameter("id", iddettaglio) }).Rows[0][0].ValoreCampo<int>();
                Vendita v = GetSingolaVendita(idvendita);
                return v;
            }
            catch
            {
                return null;
            }
        }
        public DettaglioVendita GetSingoloDettaglio(int iddettaglio)
        {
            string sql = "SELECT IDVENDITA FROM OCCUPAZIONE.DETTAGLIVENDITA WHERE ID = @ID;";
            try
            {
                int idvendita = conn.GetDataTable(sql, new List<SqlParameter>() { new SqlParameter("id", iddettaglio) }).Rows[0][0].ValoreCampo<int>();
                Vendita v = GetSingolaVendita(idvendita);
                return v.Dettagli.Find(x => x.ID == iddettaglio);
            }
            catch 
            {
                return null;
            }
        }
        public List<Vendita> GetVenditePerNomeCliente(int idpuntovendita, string nominativo)
        {
            List<SqlParameter> listaparametri = new List<SqlParameter>
            {
                new SqlParameter("IDPUNTOVENDITA", idpuntovendita),
                new SqlParameter("NOMINATIVO", nominativo)
            };

            DataSet ds = conn.GetDatasetFromStored("GetVenditePerNomeCliente", listaparametri);
            return RimappaturaDsSingolaVendita(ds);
        }
        public List<Posto> GetPostiLiberi(DateTime dal, DateTime al, Settore settore)
        {
            List<SqlParameter> listaparametri = new List<SqlParameter>
            {
                new SqlParameter("DAL", dal),
                new SqlParameter("AL", al),
                new SqlParameter("IDSETTORE", settore.ID)
            };

            DataSet ds = conn.GetDatasetFromStored("GetPostiLiberi", listaparametri);

            return RimappaturaDsSuClassePostiLiberi(ds);
        }

        public List<Posto> GetPostiLiberi(DateTime dal, DateTime al, Settore settore, Vendita venditadaincludere)
        {
            List<SqlParameter> listaparametri = new List<SqlParameter>
            {
                new SqlParameter("DAL", dal),
                new SqlParameter("AL", al),
                new SqlParameter("IDSETTORE", settore.ID),
                new SqlParameter("IDVENDITA", venditadaincludere.ID)
            };

            DataSet ds = conn.GetDatasetFromStored("GetPostiLiberiInclusaVendita", listaparametri);

            return RimappaturaDsSuClassePostiLiberi(ds);
        }

        public List<DettaglioVenditaRecord> GetDettagliPerSincronizzazione(int idsettore, DateTime dataultimasincronizzazione)
        {
            List<SqlParameter> listaparametri = new List<SqlParameter>
            {
                new SqlParameter("IDSETTORE", idsettore),
                new SqlParameter("DATAULTIMASINCRONIZZAZIONE", dataultimasincronizzazione)
            };

            DataTable dt = conn.GetDatasetFromStored("GetDettagliPerSincrinizzazione", listaparametri).Tables[0];

            return dt.TransformToList<DettaglioVenditaRecord>();
        }
        public int DuplicaVenditaSuAnnoSuccessivo(int idvendita)
        {
            return conn.GetReturnValueFromStoredInt("DuplicaVenditaSuAnnoSuccessivo", new List<SqlParameter>() { new SqlParameter("idvendita", idvendita) });
        }

        public int UnioneVendite(int idvenditaFrom, int idvenditaTo, int idoperatore)
        {
            return conn.GetReturnValueFromStoredInt("UnioneVendite", new List<SqlParameter>() { new SqlParameter("idvendita_from", idvenditaFrom), new SqlParameter("idvendita_to", idvenditaTo), new SqlParameter("idoperatore", idoperatore) });
        }

        //public List<Posto> GetPostiLiberi(DateTime dal, DateTime al, bool bibione, bool granchio, bool delfino, bool tartaruga)
        //{
        //    List<SqlParameter> listaparametri = new List<SqlParameter>();
        //    listaparametri.Add(new SqlParameter("DAL", dal));
        //    listaparametri.Add(new SqlParameter("AL", al));
        //    listaparametri.Add(new SqlParameter("BIBIONE", bibione));
        //    listaparametri.Add(new SqlParameter("GRANCHIO", granchio));
        //    listaparametri.Add(new SqlParameter("DELFINO", delfino));
        //    listaparametri.Add(new SqlParameter("TARTARUGA", tartaruga));

        //    DataSet ds = conn.GetDatasetFromStored("GetPostiLiberiEstensioneGat", listaparametri);

        //    return RimappaturaDsSuClassePostiLiberi(ds);
            
        //}

        private List<Posto> RimappaturaDsSuClassePostiLiberi(DataSet ds)
        {
            List<Posto> lp = ds.Tables[0].TransformToList<Posto>();
            List<Settore> ls = ds.Tables[1].TransformToList<Settore>();
            List<Posizione> lpos = ds.Tables[2].TransformToList<Posizione>();
            List<Pacchetto> lpac = ds.Tables[3].TransformToList<Pacchetto>();
            List<Zona> lzon = ds.Tables[4].TransformToList<Zona>();



            ls.ForEach(
                s =>
                {
                    Zona mzona = lzon.Find(z => z.ID == s.Zona.ID);
                    if (mzona != null)
                    {
                        s.Zona = mzona;
                    }
                }
                );


            lp.ForEach(p =>
            {
                Settore s = ls.Find(x => x.ID == p.Settore.ID);
                if (s != null)
                    p.Settore = s;
                else
                    p.Settore = new Settore();


                Posizione mpos = lpos.Find(pos => pos.ID == p.Posizione.ID);
                if (mpos != null)
                    p.Posizione = mpos;
                else
                    p.Posizione = new Posizione();

                Pacchetto mpac = lpac.Find(pac => pac.ID == p.PacchettoPredefinito.ID);
                if (mpac != null)
                    p.PacchettoPredefinito = mpac;
                else
                    p.PacchettoPredefinito = new Pacchetto();

            });
            return lp;
        }


        private List<Vendita> RimappaturaDsSingolaVendita(DataSet ds)
        {
            List<Posto> listaOccupati = ds.Tables[0].TransformToList<Posto>();
            List<Vendita> listaVendite = ds.Tables[1].TransformToList<Vendita>();
            
            List<DettaglioVendita> listaDettagli = ds.Tables[2].TransformToList<DettaglioVendita>();

            List<Incasso> listaIncassi = ds.Tables[3].TransformToList<Incasso>();

            List<Buono> listaBuoni = ds.Tables[4].TransformToList<Buono>();
            List<Nominativo> listaNomi = ds.Tables[5].TransformToList<Nominativo>();
            List<Settore> listaSettori = ds.Tables[6].TransformToList<Settore>();
            List<Zona> listaZone = ds.Tables[7].TransformToList<Zona>();
            List<Convenzione> listaConvenzioni = ds.Tables[8].TransformToList<Convenzione>();

            List<Pack> listaPack = ds.Tables[9].TransformToList<Pack>();
            List<Voucher> listaVoucher = ds.Tables[10].TransformToList<Voucher>();



            listaZone.ForEach(zona =>
            {
                zona.Settori = listaSettori.Where(isettore => isettore.Zona.ID == zona.ID).ToList();
            });

            listaOccupati.ForEach(ioccupato =>
            {
                ioccupato.Settore = listaSettori.First(settore => settore.ID == ioccupato.Settore.ID);
            }
            );


            foreach (Vendita vendita in listaVendite)
            {
                vendita.PuntoVendita = proxyLocale.PuntiVendita.Find(x => x.ID == vendita.PuntoVendita.ID);
                

                var nominativo = listaNomi.Find(x => x.Equals(vendita.NominativoCliente));
                if (nominativo!=null)
                    vendita.NominativoCliente = nominativo;

                var dettagliVendita = listaDettagli.Where(x => x.Vendita.ID == vendita.ID);
                if (dettagliVendita.ToList().Count > 0)
                    vendita.Dettagli = dettagliVendita.ToList();

                var incassiVendita = listaIncassi.Where(x => x.Vendita.ID == vendita.ID);
                if (incassiVendita.ToList().Count > 0)
                    vendita.Incassi = incassiVendita.ToList();


                var operatoreV = proxyLocale.Operatori.Find(x => x.ID == vendita.OperatoreCassa.ID);
                if (operatoreV!=null)
                    vendita.OperatoreCassa = operatoreV;

                var convenzioneV = proxyLocale.Convenzioni.Find(x => x.ID == vendita.ConvenzioneOperatoreTuristico.ID);
                if (convenzioneV != null)
                    vendita.ConvenzioneOperatoreTuristico = convenzioneV;


                foreach (DettaglioVendita dettaglio in vendita.Dettagli)
                {
                    Operatore operatoreDettagio = proxyLocale.Operatori.Find(x => x.Equals(dettaglio.Operatore));
                    if (operatoreDettagio != null)
                        dettaglio.Operatore = operatoreDettagio;


                    Pacchetto pacchettoDettaglio = proxyLocale.Pacchetti.Find(x => x.Equals(dettaglio.Pacchetto));
                    if (pacchettoDettaglio!=null)
                        dettaglio.Pacchetto = pacchettoDettaglio;

                    Settore settoreDettaglio = proxyLocale.Settori.Find(x => x.Equals(dettaglio.Settore));
                    if (settoreDettaglio!=null)
                        dettaglio.Settore = settoreDettaglio;

                    Posizione posizioneDettaglio = proxyLocale.Posizioni.Find(x => x.Equals(dettaglio.Posizione));
                    if (posizioneDettaglio != null)
                        dettaglio.Posizione = posizioneDettaglio;

                    dettaglio.Vendita = vendita;
                }

                // SISTEMAZIONE DEL INSEGNA2 DELL'ACCESSORIO
                foreach (DettaglioVendita item in vendita.DettagliIsAccessorio)
                {
                    // ora trovo il dettaglio prodotto, ne prendo il insegna2 e lo copio
                    DettaglioVendita d = vendita.DettagliIsProdotto.Find(x => x.ID == item.IDPadre);
                    if (d != null)
                    { 
                        item.InsegnaPosto = d.InsegnaPosto;
                        item.InsegnaPosto2 = d.InsegnaPosto2;
                    }
                }


                foreach (Incasso incassoDettaglio in vendita.Incassi)
                {
                    Operatore  operatore = proxyLocale.Operatori.Find(x => x.Equals(incassoDettaglio.Operatore));
                    if (operatore!=null)
                        incassoDettaglio.Operatore = operatore;

                    Buono buono = listaBuoni.Find(x => x.Equals(incassoDettaglio.Buono));
                    if (buono!=null)
                        incassoDettaglio.Buono = buono;

                    Pack pack = listaPack.Find(x => x.ID == incassoDettaglio.Pack.ID);
                    if (pack != null)
                        incassoDettaglio.Pack = pack;


                    Voucher voucher = listaVoucher.Find(x => x.ID==incassoDettaglio.Voucher.ID);
                    if (voucher != null)
                        incassoDettaglio.Voucher = voucher;

                    TipoIncasso tipoincassoDettaglio = proxyLocale.TipoIncasso.Find(x => x.Equals(incassoDettaglio.TipoIncasso));
                    if (tipoincassoDettaglio!=null)
                        incassoDettaglio.TipoIncasso = tipoincassoDettaglio;

                    ModalitaIncasso modalitaincassoDettaglio = proxyLocale.ModalitaIncasso.Find(x => x.Equals(incassoDettaglio.ModalitaIncasso));
                    if (modalitaincassoDettaglio!=null)
                        incassoDettaglio.ModalitaIncasso = modalitaincassoDettaglio;
                }
            }

                return listaVendite;


        }

        private List<Vendita> RimappaturaDsSolaOccupazione(DataSet ds)
        {

            List<Posto> listaOccupati = ds.Tables[0].TransformToList<Posto>();
            List<Vendita> listaVendite = ds.Tables[1].TransformToList<Vendita>();
            List<DettaglioVendita> listaDettagli = ds.Tables[2].TransformToList<DettaglioVendita>();
            List<Incasso> listaIncassi = ds.Tables[3].TransformToList<Incasso>();
            List<Buono> listaBuoni = ds.Tables[4].TransformToList<Buono>();
            List<Nominativo> listaNomi = ds.Tables[5].TransformToList<Nominativo>();
            List<Settore> listaSettori = ds.Tables[6].TransformToList<Settore>();
            List<Zona> listaZone = ds.Tables[7].TransformToList<Zona>();

            listaZone.ForEach(zona =>
            {
                zona.Settori = listaSettori.Where(isettore => isettore.Zona.ID == zona.ID).ToList();
            });

            listaOccupati.ForEach(ioccupato =>
            {
                ioccupato.Settore = listaSettori.First(settore => settore.ID == ioccupato.Settore.ID);
            }
            );

            foreach (Vendita vendita in listaVendite)
            {
                vendita.PuntoVendita = proxyLocale.PuntiVendita.Find(x => x.ID == vendita.PuntoVendita.ID);

                var nominativo = listaNomi.Find(x => x.Equals(vendita.NominativoCliente));
                if (nominativo != null)
                    vendita.NominativoCliente = nominativo;

                vendita.Dettagli = listaDettagli.Where(x => x.Vendita.ID == vendita.ID).ToList();
                listaDettagli.RemoveAll(x => x.Vendita.ID == vendita.ID);

                vendita.Incassi = listaIncassi.Where(x => x.Vendita.ID == vendita.ID).ToList();
                listaIncassi.RemoveAll(x => x.Vendita.ID == vendita.ID);

                foreach (DettaglioVendita dettaglio in vendita.Dettagli)
                {
                    var pacchettoDettaglio = proxyLocale.Pacchetti.Where(x => x.Equals(dettaglio.Pacchetto));
                    if (pacchettoDettaglio.ToList().Count > 0)
                        dettaglio.Pacchetto = pacchettoDettaglio.First();

                    var settoreDettaglio = proxyLocale.Settori.Find(x => x.Equals(dettaglio.Settore));
                    if (settoreDettaglio != null)
                        dettaglio.Settore = settoreDettaglio;

                    var posizioneDettaglio = proxyLocale.Posizioni.Find(x => x.Equals(dettaglio.Posizione));
                    if (posizioneDettaglio != null)
                        dettaglio.Posizione = posizioneDettaglio;


                    dettaglio.Vendita = vendita;
                }
            }
            return listaVendite;
        }
        
        private List<Posto> RimappaturaDsSuClasseOccupazione(DataSet ds, DateTime dal, DateTime al)
        {
            List<Posto> listaOccupati = ds.Tables[0].TransformToList<Posto>();
            List<Vendita> listaVendite = ds.Tables[1].TransformToList<Vendita>();
            //List<Vendita> listaVenditeMaregolf = listaVendite.Where(x => x.ID > 1000000000).ToList();
            List<DettaglioVendita> listaDettagli = ds.Tables[2].TransformToList<DettaglioVendita>();
            //List<DettaglioVendita> listaDettagliMaregolf = listaDettagli.Where(x => x.Vendita.ID > 1000000000).ToList();
            List <Incasso> listaIncassi = ds.Tables[3].TransformToList<Incasso>();
            List<Buono> listaBuoni = ds.Tables[4].TransformToList<Buono>();
            List<Nominativo> listaNomi = ds.Tables[5].TransformToList<Nominativo>();
            List<Settore> listaSettori = ds.Tables[6].TransformToList<Settore>();
            List<Zona> listaZone = ds.Tables[7].TransformToList<Zona>();

            listaZone.ForEach(zona => 
            {
                zona.Settori = listaSettori.Where(isettore => isettore.Zona.ID == zona.ID).ToList();
            });

            listaOccupati.ForEach(ioccupato => 
            {
                ioccupato.Settore = listaSettori.First(settore => settore.ID == ioccupato.Settore.ID);
            }
            );

            foreach (Vendita vendita in listaVendite)
            {
                vendita.PuntoVendita = proxyLocale.PuntiVendita.Find(x => x.ID == vendita.PuntoVendita.ID);
                vendita.OperatoreCassa = proxyLocale.Operatori.Find(x => x.ID == vendita.OperatoreCassa.ID);

                var nominativo = listaNomi.Where(x => x.Equals(vendita.NominativoCliente));
                if (nominativo.ToList().Count > 0)
                    vendita.NominativoCliente = nominativo.First();

                var dettagliVendita = listaDettagli.Where(x => x.Vendita.ID == vendita.ID).OrderBy(o=> o.IsProdotto);
                if (dettagliVendita.ToList().Count > 0)
                    vendita.Dettagli = dettagliVendita.ToList();

                var incassiVendita = listaIncassi.Where(x => x.Vendita.ID == vendita.ID);
                if (incassiVendita.ToList().Count > 0)
                    vendita.Incassi = incassiVendita.ToList();

                foreach (DettaglioVendita dettaglio in vendita.Dettagli)
                {
                    var pacchettoDettaglio = proxyLocale.Pacchetti.Where(x => x.Equals(dettaglio.Pacchetto));
                    if (pacchettoDettaglio.ToList().Count > 0)
                        dettaglio.Pacchetto = pacchettoDettaglio.First();

                    var settoreDettaglio = proxyLocale.Settori.Where(x => x.Equals(dettaglio.Settore));
                    if (settoreDettaglio.ToList().Count > 0)
                        dettaglio.Settore = settoreDettaglio.First();

                    dettaglio.Vendita = vendita;
                }

                foreach (Incasso incassoDettaglio in vendita.Incassi)
                {
                    var operatore = proxyLocale.Operatori.Where(x => x.Equals(incassoDettaglio.Operatore));
                    if (operatore.ToList().Count > 0)
                        incassoDettaglio.Operatore = operatore.First();

                    var buono = listaBuoni.Where(x => x.Equals(incassoDettaglio.Buono)).ToList();
                    if (buono.ToList().Count > 0)
                        incassoDettaglio.Buono = buono.First();

                    var tipoincassoDettaglio = proxyLocale.TipoIncasso.Where(x => x.Equals(incassoDettaglio.TipoIncasso));
                    if (tipoincassoDettaglio.ToList().Count > 0)
                        incassoDettaglio.TipoIncasso = tipoincassoDettaglio.First();

                    var modalitaincassoDettaglio = proxyLocale.ModalitaIncasso.Where(x => x.Equals(incassoDettaglio.ModalitaIncasso));
                    if (modalitaincassoDettaglio.ToList().Count > 0)
                        incassoDettaglio.ModalitaIncasso = modalitaincassoDettaglio.First();
                }
            }

            foreach (Posto item in listaOccupati)
            {
                var dettaglioposto = listaDettagli.Where(x =>  x.Dal <= al.Add(new TimeSpan(23, 59, 59)) && x.Al >= dal && x.Settore.Equals(item.Settore) && x.Riga == item.Riga && x.Colonna == item.Colonna).ToList();
                if (dettaglioposto.Count ==1)
                {
                    item.VenditaAssegnata = dettaglioposto[0].Vendita;
                }
                if (dettaglioposto.Count > 1)
                {
                    string note = "";
                    
                    foreach (DettaglioVendita dpiu in dettaglioposto)
                    {
                        dettaglioposto[0].Vendita.Al = dpiu.Vendita.Al;
                        if (note.Length > 350) break;
                        note += dpiu.Vendita.Annotazioni + " / ";
                    }
                    dettaglioposto[0].Vendita.Annotazioni = note;
                    item.VenditaAssegnata = dettaglioposto[0].Vendita;
                }
            }
            return listaOccupati;
        }
        public List<Posto> GetDisponibilita(DateTime dal, DateTime al, Settore settore)
        {
            string zona = settore.Zona.Descrizione;

            List<Posto> listaPosti = proxyLocale.RepositoryAttivo.RepoMappa.GetPosti(settore);
            List<Posto> listaOccupati = GetPostiOccupati(dal, al, settore);
            // mix dei posti
            foreach (Posto posto in listaPosti)
            {
                if (listaOccupati.Contains(posto))
                {
                    posto.Occupato = true;
                    posto.VenditaAssegnata = listaOccupati.First(x => x.Equals(posto)).VenditaAssegnata;
                }
            }


            return listaPosti;
        }

        public List<Posto> GetDisponibilitaChiamataDaInternet(DateTime dal, DateTime al, Settore settore)
        {
            string zona = settore.Zona.Descrizione;

            List<Posto> listaPosti = proxyLocale.RepositoryAttivo.RepoMappa.GetPosti(settore);
            List<Posto> listaOccupati = GetPostiOccupati(dal, al, settore);
            // mix dei posti
            foreach (Posto posto in listaPosti)
            {
                if (listaOccupati.Contains(posto))
                {
                    posto.Occupato = true;
                    posto.VenditaAssegnata = listaOccupati.First(x => x.Equals(posto)).VenditaAssegnata;
                }
            }

            return listaPosti;
        }
       
        public DateTime GetDataFineDisponibilita(DateTime fromDate, Posto posto)
        {
            List<SqlParameter> lp = new List<SqlParameter>
            {
                new SqlParameter("FROMDATE", fromDate),
                new SqlParameter("IDSETTORE", posto.Settore.ID),
                new SqlParameter("RIGA", posto.Riga),
                new SqlParameter("COLONNA", posto.Colonna)
            };
            var a = conn.GetReturnValueFromStoredDate("GetDataFineDisponibilita", lp);
            return a;
        }

        public bool FixOpzione(int idvendita, string riferimento)
        {
            try
            {
                string s = "UPDATE OCCUPAZIONE.VENDITE SET PROVVISORIA=0, ANNOTAZIONI=@RIFERIMENTO WHERE ID=@ID";
                List<SqlParameter> listaparametri = new List<SqlParameter>
                {
                    new SqlParameter("ID", idvendita),
                    new SqlParameter("RIFERIMENTO", riferimento)
                };
                conn.ExecuteSql(s, listaparametri);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DelOpzione(int idvendita)
        {
            try
            {
                string s = "UPDATE OCCUPAZIONE.VENDITE SET ANNULLATO=1, DATAORAOPERAZIONEANNULLO=@DATA  WHERE ID=@ID; UPDATE OCCUPAZIONE.DETTAGLIVENDITA SET ANNULLATO=1, [DATAANNULLAMENTO]=@DATA WHERE IDVENDITA=@ID; UPDATE INCASSI.VOCIINCASSO SET ANNULLATO=1 WHERE IDVENDITA=@ID";
                List<SqlParameter> listaparametri = new List<SqlParameter>
                {
                    new SqlParameter("ID", idvendita),
                    new SqlParameter("DATA", DateTime.Now)
                };
                conn.ExecuteSql(s, listaparametri);



                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }

        public bool ChiudiVendita(Vendita v, Operatore o, DateTime datachiusura)
        {
            try
            {
                // rintraccio i dettagli da cancellare
                var daCancellare = v.Dettagli.Where(x => x.Dal >= datachiusura).ToList();
                proxyLocale.RepositoryAttivo.RepoOccupazione.Delete(daCancellare);
                v.Dettagli.RemoveAll(x => x.Dal >= datachiusura);

                // dovrebbe sempre essercene al massimo 1 !!!
                var daModificare = v.Dettagli.Where(x => x.Dal <= datachiusura && x.Al >= datachiusura).ToList();
                daModificare.ForEach(x =>
                {
                    x.Al = datachiusura.AddDays(-1);
                    proxyLocale.RepositoryAttivo.RepoOccupazione.Save(x);
                });

                v.OperatoreChiusura = o;
                v.Chiusa = true;
                v.DataChiusura = datachiusura;
                v.DataOraOperazioneChiusura = DateTime.Now;
                proxyLocale.RepositoryAttivo.RepoOccupazione.Save(v);
                return true;
            }
            catch (Exception)
            {
                return false;

            }
        }

        public bool StornaVendita(Vendita v, Operatore o)
        {
            try
            {
                v.DataOraOperazioneStorno = DateTime.Now;
                v.OperatoreStorno = o;
                v.Stornata = true;
                proxyLocale.RepositoryAttivo.RepoOccupazione.Save(v);
                proxyLocale.RepositoryAttivo.RepoOccupazione.Delete(v);
                return true;
            }
            catch (Exception)
            {
                return false;

            }
        }

        public DataSet GetDatiStatisticiSettore(Settore s, DateTime dal, DateTime al)
        {
            try
            {
                List<SqlParameter> lp = new List<SqlParameter>
                {
                    new SqlParameter("DAL", dal.Date),
                    new SqlParameter("AL", al.Date),
                    new SqlParameter("IDSETTORE", s.ID)
                };
                return conn.GetDatasetFromStored("GetDatiOccupazioneSettore",lp);
            }
            catch (Exception )
            {
                return new DataSet();
                
            }
        }
    }
}
