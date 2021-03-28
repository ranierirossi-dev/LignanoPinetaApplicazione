using System;
using System.Collections.Generic;
using System.Linq;
using Repository.Listini;
using Repository.ManagerArchivi;
using Repository.Mappa;
using System.Windows.Forms;
using Repository.Pacchetti;
using Repository.Anagrafiche;
using Repository.Occupazione;
using Repository.Incassi;
using System.Text;
using System.CodeDom.Compiler;

namespace Cassa
{
    public static class EstensioneListView
    {
        public static void CopyToClipboard(this ListView lv)
        {
            var builder = new StringBuilder();
            foreach (ListViewItem item in lv.Items)
            {
                for (int i = 0; i < item.SubItems.Count; i++)
                {
                    builder.Append(item.SubItems[i].Text + "\t"); 
                }
                builder.Append("\n");
            }
            Clipboard.SetText(builder.ToString());
        }


        public static void ListaNavigazione(this ListView lv, List<DettaglioVendita> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Pacchetto");
            lv.Columns.Add("Dal");
            lv.Columns.Add("Al");
            lv.Columns.Add("Settore");
            lv.Columns.Add("Posto");
            lv.Columns.Add("Fila");
            lv.Columns.Add("Impianto");

            foreach (DettaglioVendita dettaglio in lista)
            {
                AddNewItem(lv, dettaglio);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<Incasso> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Data");
            lv.Columns.Add("Tipo");
            lv.Columns.Add("Operazione");
            lv.Columns.Add("Modalità");
            lv.Columns.Add("Buono");
            lv.Columns.Add("Importo");
            lv.Columns.Add("Operatore");

            foreach (Incasso incasso in lista)
            {
                AddNewItem(lv, incasso);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<Zona> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Descrizione");

            foreach (Zona zona in lista)
            {
                AddNewItem(lv, zona);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<Settore> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Zona");
            lv.Columns.Add("Descrizione");
            lv.Columns.Add("Righe");
            lv.Columns.Add("Colonne");

            foreach (Settore settore in lista)
            {
                AddNewItem(lv, settore);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<Posizione> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Sigla");
            lv.Columns.Add("Descrizione");
            foreach (Posizione p in lista)
            {
                AddNewItem(lv, p);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<IntervalloGiorni> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Descrizione");
            lv.Columns.Add("Da");
            lv.Columns.Add("A");
            lv.Columns.Add("Stagionale");
            foreach (IntervalloGiorni p in lista)
            {
                AddNewItem(lv, p);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<Stagionalita> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Descrizione");
            lv.Columns.Add("Priorita");
            lv.Columns.Add("Stagionale");
            lv.Columns.Add("Anno");


            foreach (Stagionalita zona in lista)
            {
                AddNewItem(lv, zona);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<Periodi> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Dal");
            lv.Columns.Add("Al");

            foreach (Periodi p in lista)
            {
                AddNewItem(lv, p);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<Materiale> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Descrizione");
            foreach (Materiale p in lista)
            {
                AddNewItem(lv, p);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<Pacchetto> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Sigla");
            lv.Columns.Add("Descrizione");
            lv.Columns.Add("Descrizione estesa");
            lv.Columns.Add("Reparto");
            lv.Columns.Add("Iva");
            foreach (Pacchetto p in lista)
            {
                AddNewItem(lv, p);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<ComposizionePacchetto> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Pacchetto");
            lv.Columns.Add("Materiale");
            lv.Columns.Add("Qta");
            foreach (ComposizionePacchetto p in lista)
            {
                AddNewItem(lv, p);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<Listino> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Descrizione");
            foreach (Listino p in lista)
            {
                AddNewItem(lv, p);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<Tariffa> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Listino");
            lv.Columns.Add("Pacchetto");
            lv.Columns.Add("Posizione");
            lv.Columns.Add("Stagionalita");
            lv.Columns.Add("Intervallo");
            lv.Columns.Add("Importo");
            lv.Columns.Add("ImportoMezza");
            lv.Columns.Add("Divisore");
            foreach (Tariffa p in lista)
            {
                AddNewItem(lv, p);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<Operatore> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Nominativo");
            lv.Columns.Add("Password");
            foreach (Operatore p in lista)
            {
                AddNewItem(lv, p);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<PuntoVendita> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Insegna");
            lv.Columns.Add("IPKube");
            lv.Columns.Add("Orario Mezza");
            lv.Columns.Add("Indirizzo");
            lv.Columns.Add("Localita completa");
            lv.Columns.Add("Telefono");
            foreach (PuntoVendita p in lista)
            {
                AddNewItem(lv, p);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<Convenzione> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Insegna");
            lv.Columns.Add("Colore");
            lv.Columns.Add("UserName");
            lv.Columns.Add("Password");
            lv.Columns.Add("RagSoc1");
            lv.Columns.Add("RagSoc2");
            lv.Columns.Add("Indirizzo"); 
            lv.Columns.Add("Localita completa");
            lv.Columns.Add("Codice fiscale");
            lv.Columns.Add("Partita iva");
            lv.Columns.Add("Cellulare");
            lv.Columns.Add("Telefono");
            lv.Columns.Add("Fax");
            lv.Columns.Add("Email1");
            lv.Columns.Add("Email2");
            foreach (Convenzione p in lista)
            {
                AddNewItem(lv, p);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<Nominativo> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Titolo");
            lv.Columns.Add("Cognome");
            lv.Columns.Add("Nome");
            lv.Columns.Add("Indirizzo");
            lv.Columns.Add("Localita completa");
            lv.Columns.Add("Codice fiscale");
            lv.Columns.Add("Partita iva");
            lv.Columns.Add("Email1");
            lv.Columns.Add("Email2");
            lv.Columns.Add("Cellulare");
            lv.Columns.Add("Telefono");
            lv.Columns.Add("Fax");
            lv.Columns.Add("Data nascita");
            lv.Columns.Add("Privacy");
            lv.Columns.Add("Data accettazione");
            lv.Columns.Add("Data registrazione");
            foreach (Nominativo p in lista)
            {
                AddNewItem(lv, p);
            }
            WidthOptimized(lv);
        }
        
        public static void ListaNavigazione(this ListView lv, List<Iva> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Sigla");
            lv.Columns.Add("Descrizione");
            lv.Columns.Add("Aliquota");
            foreach (Iva p in lista)
            {
                AddNewItem(lv, p);
            }
            WidthOptimized(lv);
        }

        public static void ListaNavigazione(this ListView lv, List<Vendita> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Tipo");
            lv.Columns.Add("Dal");
            lv.Columns.Add("Al");
            lv.Columns.Add("Ufficio");
            lv.Columns.Add("Nominativo");
            lv.Columns.Add("Posto");
            lv.Columns.Add("Totale");
            lv.Columns.Add("Incassi");

            foreach (Vendita p in lista)
            {
                AddNewItem(lv, p);
            }
            WidthOptimized(lv);
        }

        public static void ListaNavigazione(this ListView lv, List<VoceChiusura> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("Vendita");
            lv.Columns.Add("Tipo Incasso");
            lv.Columns.Add("Importo");
            lv.Columns.Add("Registrazione");
            lv.Columns.Add("Operatore");

            lv.Columns[2].TextAlign = HorizontalAlignment.Right;

            foreach (VoceChiusura p in lista)
            {
                AddNewItem(lv, p);
            }

            foreach (ColumnHeader item in lv.Columns)
            {
                item.AutoResize(ColumnHeaderAutoResizeStyle.HeaderSize);
            }

        }
        public static void ListaNavigazione(this ListView lv, List<VenditeInternetDaStampare> lista)
        {
            lv.Columns.Clear();
            lv.Items.Clear();
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.Columns.Add("ID");
            lv.Columns.Add("Settore");
            lv.Columns.Add("Dal");
            lv.Columns.Add("Al");
            lv.Columns.Add("Posto");
            lv.Columns.Add("Incasso");
            lv.Columns.Add("Note");

            lv.Columns[5].TextAlign = HorizontalAlignment.Right;

            foreach (VenditeInternetDaStampare p in lista)
            {
                AddNewItem(lv, p);
            }

            foreach (ColumnHeader item in lv.Columns)
            {
                item.AutoResize(ColumnHeaderAutoResizeStyle.HeaderSize);
            }

        }



        public static void UpdateItem<T>(this ListView lv, T itemUpd)
        {
            for (int i = 0; i < lv.Items.Count; i++)
            {
                if (itemUpd.Equals(lv.Items[i].Tag))
                {
                    lv.Items[i] = GetItem<T>(itemUpd);
                    break;
                }
            }
            
        }
        
        public static void AddNewItem<T>(this ListView lv, T itemUpd)
        {
            lv.Items.Add(GetItem<T>(itemUpd));
        }
        
        private static ListViewItem GetItem<T>(T classe)
        {
            ListViewItem item = new ListViewItem();

            #region Vendita Internet da staqmpare
            if (typeof(T).Equals(typeof(VenditeInternetDaStampare)))
            {
                VenditeInternetDaStampare c = classe as VenditeInternetDaStampare;
                item.Text = c.IDVendita.ToString();
                item.SubItems.Add(c.Zona + " - " + c.Settore);
                item.SubItems.Add(c.Dal.ToString("dd/MM"));
                item.SubItems.Add(c.Al.ToString("dd/MM"));
                item.SubItems.Add(c.Posto + " - " + c.Posto2);
                item.SubItems.Add(c.Totale_incassato.ToString("n2"));
                item.SubItems.Add(c.Annotazioni);
                item.Tag = c;
            }
            #endregion


            #region dettaglio vendita
            if (typeof(T).Equals(typeof(DettaglioVendita)))
            {
                DettaglioVendita c = classe as DettaglioVendita;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Pacchetto.Sigla);
                item.SubItems.Add(c.Dal.ToString("dd/MM"));
                item.SubItems.Add(c.Al.ToString("dd/MM"));
                item.SubItems.Add(c.Settore.Zona.Descrizione + " - " + c.Settore.Descrizione);
                item.SubItems.Add(c.InsegnaPosto);
                item.SubItems.Add(c.Riga.ToString());
                item.SubItems.Add(c.Colonna.ToString());

                item.Tag = c;
            }
            #endregion
            #region Incasso
            if (typeof(T).Equals(typeof(Incasso)))
            {
                Incasso c = classe as Incasso;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.DataRegistrazione.ToShortDateString() + " " + c.DataRegistrazione.ToShortTimeString());
                item.SubItems.Add(c.TipoIncasso.Descrizione);
                item.SubItems.Add(c.TipoOperazione);
                item.SubItems.Add(c.ModalitaIncasso.Descrizione);
                item.SubItems.Add(c.Buono.Codice);
                item.SubItems.Add(c.Importo.ToString("n2"));
                item.SubItems.Add(c.Operatore.Nominativo);
                item.Tag = c;
            }
            #endregion
            #region nominativo
            if (typeof(T).Equals(typeof(Nominativo)))
            {
                Nominativo c = classe as Nominativo;
                item.Text=c.ID.ToString();
                item.SubItems.Add(c.Titolo);
                item.SubItems.Add(c.Cognome);
                item.SubItems.Add(c.Nome);
                item.SubItems.Add(c.Indirizzo);
                item.SubItems.Add(c.LocalitaCompleta);
                item.SubItems.Add(c.CodiceFiscale);
                item.SubItems.Add(c.PartitaIva);
                item.SubItems.Add(c.Email1);
                item.SubItems.Add(c.Email2);
                item.SubItems.Add(c.Cellulare);
                item.SubItems.Add(c.Telefono);
                item.SubItems.Add(c.Fax);
                item.SubItems.Add(c.DataNascita.ToShortDateString());
                item.SubItems.Add(c.Privacy ? "Si" : "");
                item.SubItems.Add(c.DataAccettazione.ToShortDateString());
                item.SubItems.Add(c.DataRegistrazione.ToShortDateString());
                item.Tag = classe;
            }
            #endregion
            #region convenzione
            if (typeof(T).Equals(typeof(Convenzione)))
            {
                Convenzione c = classe as Convenzione;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Insegna);
                item.SubItems.Add(c.Colore.ToString());
                item.SubItems.Add(c.UserName);
                item.SubItems.Add(c.Password);
                item.SubItems.Add(c.RagSoc1);
                item.SubItems.Add(c.RagSoc2);
                item.SubItems.Add(c.Indirizzo);
                item.SubItems.Add(c.LocalitaCompleta);
                item.SubItems.Add(c.CodiceFiscale);
                item.SubItems.Add(c.PartitaIva);
                item.SubItems.Add(c.Cellulare);
                item.SubItems.Add(c.Telefono);
                item.SubItems.Add(c.Fax);
                item.SubItems.Add(c.Email1);
                item.SubItems.Add(c.Email2);
                item.Tag = c;
            }
            #endregion
            #region operatore
            if (typeof(T).Equals(typeof(Operatore)))
            {
                Operatore c = classe as Operatore;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Nominativo);
                item.SubItems.Add(c.Password);
                item.Tag = c;
            }
            #endregion
            #region punto vendita
            if (typeof(T).Equals(typeof(PuntoVendita)))
            {
                PuntoVendita c = classe as PuntoVendita;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Insegna);
                item.SubItems.Add(c.IpKube);
                item.SubItems.Add(c.OrarioMezzaGiornata.ToShortTimeString());
                item.SubItems.Add(c.Indirizzo);
                item.SubItems.Add(c.LocalitaCompleta);
                item.SubItems.Add(c.Telefono);
                item.Tag = c;
            }
            #endregion
            #region periodi
            if (typeof(T).Equals(typeof(Periodi)))
            {
                Periodi c = classe as Periodi;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Dal.ToShortDateString());
                item.SubItems.Add(c.Al.ToShortDateString());
                item.Tag = c;
            }
            #endregion
            #region stagionalita
            if (typeof(T).Equals(typeof(Stagionalita)))
            {
                Stagionalita c = classe as Stagionalita;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Descrizione);
                item.SubItems.Add(c.Priorita.ToString());
                item.SubItems.Add(c.Stagionale ? "Si" : "");
                item.SubItems.Add(c.Anno.ToString());
                item.Tag = c;
            }
            #endregion
            #region intervallo giorni
            if (typeof(T).Equals(typeof(IntervalloGiorni)))
            {
                IntervalloGiorni c = classe as IntervalloGiorni;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Descrizione);
                item.SubItems.Add(c.Da.ToString());
                item.SubItems.Add(c.A.ToString());
                item.SubItems.Add(c.Stagionale ? "Si" : "");
                item.Tag = c;
            }
            #endregion
            #region posizione
            if (typeof(T).Equals(typeof(Posizione)))
            {
                Posizione c = classe as Posizione;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Sigla);
                item.SubItems.Add(c.Descrizione);
                item.Tag = c;
            }
            #endregion
            #region zona
            if (typeof(T).Equals(typeof(Zona)))
            {
                Zona c = classe as Zona;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Descrizione);
                item.Tag = c;
            }
            #endregion
            #region settore
            if (typeof(T).Equals(typeof(Settore)))
            {
                Settore c = classe as Settore;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Zona.Descrizione);
                item.SubItems.Add(c.Descrizione);
                item.SubItems.Add(c.Righe.ToString());
                item.SubItems.Add(c.Colonne.ToString());
                item.Tag = c;
            }
            #endregion
            #region materiale
            if (typeof(T).Equals(typeof(Materiale)))
            {
                Materiale c = classe as Materiale;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Descrizione);
                item.Tag = c;
            }
            #endregion
            #region pacchetto
            if (typeof(T).Equals(typeof(Pacchetto)))
            {
                Pacchetto c = classe as Pacchetto;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Sigla);
                item.SubItems.Add(c.Descrizione);
                item.SubItems.Add(c.DescrizioneEstesa);
                item.SubItems.Add(c.RepartoFiscale.ToString());
                item.SubItems.Add(c.Iva.ToString());
                item.Tag = c;
            }
            #endregion
            #region iva
            if (typeof(T).Equals(typeof(Iva)))
            {
                Iva c = classe as Iva;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Sigla);
                item.SubItems.Add(c.Descrizione);
                item.SubItems.Add(c.Aliquota.ToString());
                item.Tag = c;
            }
            #endregion
            #region listino
            if (typeof(T).Equals(typeof(Listino)))
            {
                Listino c = classe as Listino;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Descrizione);
                item.Tag = c;
            }
            #endregion
            #region composizione pacchetto
            if (typeof(T).Equals(typeof(ComposizionePacchetto)))
            {
                ComposizionePacchetto c = classe as ComposizionePacchetto;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Pacchetto.Descrizione);
                item.SubItems.Add(c.Materiale.Descrizione);
                item.SubItems.Add(c.Qta.ToString());
                item.Tag = c;
            }
            #endregion
            #region tariffa
            if (typeof(T).Equals(typeof(Tariffa)))
            {
                Tariffa c = classe as Tariffa;
                item.Text = c.ID.ToString();
                item.SubItems.Add(c.Listino.Descrizione);
                item.SubItems.Add(c.Pacchetto.Descrizione);
                item.SubItems.Add(c.Posizione.Descrizione);
                item.SubItems.Add(c.Stagionalita.Descrizione);
                item.SubItems.Add(c.IntervalloGiorni.Descrizione);
                item.SubItems.Add(c.Importo.ToString());
                item.SubItems.Add(c.ImportoMezza.ToString());
                item.SubItems.Add(c.Divisore.ToString());
                item.Tag = c;
            }
            #endregion

            #region VENDITA
            if (typeof(T).Equals(typeof(Vendita)))
            {
                Vendita c = classe as Vendita;
                string tipoPratica = "";

                switch (c.StatoVendita)
                {
                    case Vendita.EnumStatoVendita.PreventivoValido:
                    case Vendita.EnumStatoVendita.PreventivoInScadenzaOggi:
                    case Vendita.EnumStatoVendita.PreventivoScaduto:
                        tipoPratica = "PREVENTIVO";
                        break;
                    case Vendita.EnumStatoVendita.ParzialmentePagato:
                        tipoPratica = "CAPARRA";
                        break;
                    case Vendita.EnumStatoVendita.TotalmentePagato:
                        tipoPratica = "SALDO";
                        break;
                    case Vendita.EnumStatoVendita.NonDefinito:
                        tipoPratica = "";
                        break;
                    default:
                        tipoPratica = "";
                        break;
                }




                item.Text = c.ID.ToString();
                item.SubItems.Add(tipoPratica);
                item.SubItems.Add(c.Dal.ToShortDateString());
                item.SubItems.Add(c.Al.ToShortDateString());
                
                // POSTO
                string testo = "";
                string ufficio = "";
                foreach (DettaglioVendita itemDettaglio in c.DettagliIsProdotto)
                {
                    testo += itemDettaglio.InsegnaPosto2 + " ";
                    ufficio = itemDettaglio.Settore.DescrizioneCompleta;
                }
                item.SubItems.Add(ufficio);
                item.SubItems.Add(c.NominativoCliente.NominativoCompleto);
                item.SubItems.Add(testo);
                item.SubItems.Add(c.TotaleNetto.ToString("n2"));
                item.SubItems.Add(c.TotaleIncassi.ToString("n2"));
                
                item.Tag = c;
            }
            #endregion

            #region Voce Chiusura
            if (typeof(T).Equals(typeof(VoceChiusura)))
            {
                VoceChiusura c = classe as VoceChiusura;
                //item.Text = c.PuntoVendita;
                item.Text= c.IDVendita.ToString();
                //item.SubItems.Add(c.Data.ToShortDateString());
                item.SubItems.Add(c.TipoOperazione);
                item.SubItems.Add(c.Importo.ToString("n2"));
                item.SubItems.Add(c.Registrazione.ToString());
                item.SubItems.Add(c.Operatore);
                item.Tag = c;
            }
            #endregion

            return item;
        }
        
        public static void DeleteItem<T>(this ListView lv, T itemUpd)
        {
            foreach (ListViewItem item in lv.Items)
            {
                if (item.Tag.Equals(itemUpd)) lv.Items.Remove(item);
            }
        }
        
        public static void WidthOptimized(this ListView lv)
        {
            foreach (ColumnHeader item in lv.Columns)
            {
                item.Width = -1;
            }
        }
        public static void WidthIntestazioni(this ListView lv, int larghezza)
        {
            foreach (ColumnHeader item in lv.Columns)
            {
                item.Width = larghezza;
            }
        }
    }
}
