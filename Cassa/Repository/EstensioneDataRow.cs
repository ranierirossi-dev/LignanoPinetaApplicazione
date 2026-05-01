using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Repository.Anagrafiche;
using System.Drawing;
using Repository.Incassi;
using Repository.Mappa;
using Repository.Listini;
using Repository.Occupazione;
using Repository.Pacchetti;

namespace Repository
{
    public static class EstensioneDataRow
    {
        public static T ValoreCampo<T>(this object o)
        {
            if (typeof(T) == typeof(bool))
            {
                if (o == DBNull.Value) o = false;
                return (T)o;
            }

            if (typeof(T) == typeof(string))
            {
                if (o == DBNull.Value) o = "";
                return (T)o;
            }

            if (typeof(T) == typeof(int))
            {
                if (o == DBNull.Value) o = (int)0;
                return (T)o;
            }

            if (typeof(T) == typeof(float))
            {
                if (o == DBNull.Value) o = (float)0;
                return (T)o;
            }

            if (typeof(T) == typeof(double))
            {
                if (o == DBNull.Value) o = (double)0;
                return (T)o;
            }
            //if (typeof(T) == typeof(Int64))
            //{ return (T)(Int64)o; }

            if (typeof(T) == typeof(decimal))
            {
                if (o == DBNull.Value) o = (decimal)0;
                return (T)o;
            }

            if (typeof(T) == typeof(DateTime))
            {
                if (o.Equals(DBNull.Value))
                {
                    o = new DateTime(1899, 12, 31);
                    return (T)o;
                }
                else
                    return (T)o;
            }

            if (typeof(T) == typeof(Nullable<DateTime>))
            {
                if (o.Equals(DBNull.Value))
                {
                    o = new DateTime(1899, 12, 31);
                    return (T)o;
                }
                else
                    return (T)o;
            }

            return (T)o;
        }
        public static T TransformToClass_V1<T>(this DataRow valore)
        {
            if (typeof(T) == typeof(Convenzione))
            {
                return (T)(object)TransformToConvenzione(valore);
            }
            if (typeof(T) == typeof(Nominativo))
            {
                return (T)(object)TransformToNominativo(valore);
            }
            if (typeof(T) == typeof(Operatore))
            {
                return (T)(object)TransformToOperatore(valore);
            }
            if (typeof(T) == typeof(Bagnino))
            {
                return (T)(object)TransformToBagnino(valore);
            }
            if (typeof(T) == typeof(PuntoVendita))
            {
                return (T)(object)TransformToPuntoVendita(valore);
            }
            if (typeof(T) == typeof(Zona))
            {
                return (T)(object)TransformToZona(valore);
            }
            if (typeof(T) == typeof(Settore))
            {
                return (T)(object)TransformToSettore(valore);
            }
            if (typeof(T) == typeof(Posto))
            {
                return (T)(object)TransformToPosto(valore);
            }
            if (typeof(T) == typeof(Posizione))
            {
                return (T)(object)TransformToPosizione(valore);
            }
            if (typeof(T) == typeof(IntervalloGiorni))
            {
                return (T)(object)TransformToLunghPer(valore);
            }
            if (typeof(T) == typeof(Stagionalita))
            {
                return (T)(object)TransformToStagionalita(valore);
            }
            if (typeof(T) == typeof(Periodi))
            {
                return (T)(object)TransformToPeriodi(valore);
            }
            if (typeof(T) == typeof(Materiale))
            {
                return (T)(object)TransformToMateriale(valore);
            }
            if (typeof(T) == typeof(Pacchetto))
            {
                return (T)(object)TransformToPacchetto(valore);
            }
            if (typeof(T) == typeof(ComposizionePacchetto))
            {
                return (T)(object)TransformToComposizionePacchetto(valore);
            }
            if (typeof(T) == typeof(Listino))
            {
                return (T)(object)TransformToListino(valore);
            }
            if (typeof(T) == typeof(Tariffa))
            {
                return (T)(object)TransformToTariffa(valore);
            }
            if (typeof(T) == typeof(Iva))
            {
                return (T)(object)TransformToIva(valore);
            }
            if (typeof(T) == typeof(PuntoVenditaSettore))
            {
                return (T)(object)TransformToPvS(valore);
            }
            if (typeof(T) == typeof(OperatorePuntoVendita))
            {
                return (T)(object)TransformToOpv(valore);
            }
            if (typeof(T) == typeof(Vendita))
            {
                return (T)(object)TransformToVendita(valore);
            }
            if (typeof(T) == typeof(DettaglioVendita))
            {
                return (T)(object)TransformToDettaglioVendita(valore);
            }
            if (typeof(T) == typeof(DettaglioVenditaRecord))
            {
                return (T)(object)TransformToDettaglioVenditaRecord(valore);
            }
            if (typeof(T) == typeof(TipoVoceDettaglioContratto))
            {
                return (T)(object)TransformToTipoVoceVendita(valore);
            }
            if (typeof(T) == typeof(CanaleDiVendita))
            {
                return (T)(object)TransformToCanaleVendita(valore);
            }
            if (typeof(T) == typeof(Incasso))
            {
                return (T)(object)TransformToIncasso(valore);
            }
            if (typeof(T) == typeof(Buono))
            {
                return (T)(object)TransformToBuono(valore);
            }
            if (typeof(T) == typeof(Pack))
            {
                return (T)(object)TransformToPack(valore);
            }
            if (typeof(T) == typeof(Voucher))
            {
                return (T)(object)TransformToVoucher(valore);
            }
            if (typeof(T) == typeof(TipoIncasso))
            {
                return (T)(object)TransformToTipoIncasso(valore);
            }
            if (typeof(T) == typeof(ModalitaIncasso))
            {
                return (T)(object)TransformToModalitaIncasso(valore);
            }
            if (typeof(T) == typeof(ElementoGrafico))
            {
                return (T)(object)TransformToElementoGrafico(valore);
            }
            if (typeof(T) == typeof(AbbinamentoPostoConvenzione))
            {
                return (T)(object)TransformToAbbinamentoPostoConvenzione(valore);
            }

            
            return (T)(object)null;
        }

        private static AbbinamentoPostoConvenzione TransformToAbbinamentoPostoConvenzione(DataRow r)
        {
            AbbinamentoPostoConvenzione p = new AbbinamentoPostoConvenzione();
            try
            {
                p.ID = r["ID"].ValoreCampo<int>();
                p.Convenzione.ID = r["idconvenzione"].ValoreCampo<int>();
                p.Posto.Settore.ID = r["idsettore"].ValoreCampo<int>();
                p.Posto.Riga = r["riga"].ValoreCampo<int>();
                p.Posto.Colonna = r["colonna"].ValoreCampo<int>();
                p.Posto.Insegna = r["INSEGNA"].ValoreCampo<string>();
                p.Posto.Insegna2 = r["INSEGNA2"].ValoreCampo<string>();
                p.Dal = r["dal"].ValoreCampo<DateTime>();
                p.Al = r["al"].ValoreCampo<DateTime>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private static Convenzione TransformToConvenzione(DataRow r)
        {
            Convenzione p = new Convenzione();
            try
            {
                p.ID = r["ID"].ValoreCampo<int>();
                p.Insegna = r["insegna"].ValoreCampo<string>();
                p.Colore = Color.FromArgb(r["colore"].ValoreCampo<int>());
                p.UserName = r["username"].ValoreCampo<string>();
                p.Password = r["password"].ValoreCampo<string>();
                p.RagSoc1 = r["ragsoc1"].ValoreCampo<string>();
                p.RagSoc2 = r["ragsoc2"].ValoreCampo<string>();
                p.Indirizzo = r["indirizzo"].ValoreCampo<string>();
                p.Cap = r["cap"].ValoreCampo<string>();
                p.Localita = r["localita"].ValoreCampo<string>();
                p.Provincia = r["provincia"].ValoreCampo<string>();
                p.Stato = r["stato"].ValoreCampo<string>();
                p.CodiceFiscale = r["codicefiscale"].ValoreCampo<string>();
                p.PartitaIva = r["partitaiva"].ValoreCampo<string>();
                p.Cellulare = r["cellulare"].ValoreCampo<string>();
                p.Telefono = r["telefono"].ValoreCampo<string>();
                p.Fax = r["fax"].ValoreCampo<string>();
                p.Email1 = r["email1"].ValoreCampo<string>();
                p.Email2 = r["email2"].ValoreCampo<string>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Nominativo TransformToNominativo(this DataRow r)
        {
            Nominativo p = new Nominativo();
            try
            {
                
                p.ID = r["id"].ValoreCampo<int>();
                p.Titolo = r["titolo"].ValoreCampo<string>();
                p.Cognome = r["cognome"].ValoreCampo<string>();
                p.Nome = r["nome"].ValoreCampo<string>();
                p.Indirizzo = r["indirizzo"].ValoreCampo<string>();
                p.Cap = r["cap"].ValoreCampo<string>();
                p.Localita = r["localita"].ValoreCampo<string>();
                p.Provincia = r["provincia"].ValoreCampo<string>();
                p.Stato = r["stato"].ValoreCampo<string>();
                p.CodiceFiscale = r["codicefiscale"].ValoreCampo<string>();
                p.PartitaIva = r["partitaiva"].ValoreCampo<string>();
                p.Email1 = r["email1"].ValoreCampo<string>();
                p.Email2 = r["email2"].ValoreCampo<string>();
                p.Telefono = r["telefono"].ValoreCampo<string>();
                p.Cellulare= r["cellulare"].ValoreCampo<string>();
                p.Fax= r["fax"].ValoreCampo<string>();
                p.DataNascita = r["datanascita"].ValoreCampo<DateTime>();
                p.LocalitaNascita = r["localitanascita"].ValoreCampo<string>();
                p.DataRegistrazione = r["dataregistrazione"].ValoreCampo<DateTime>();
                p.Privacy = r["privacy"].ValoreCampo<bool>();
                p.DataAccettazione = r["dataaccettazione"].ValoreCampo<DateTime>();

                p.Disabile = r["disabile"].ValoreCampo<bool>();
                p.ForzeOrdine= r["forzeordine"].ValoreCampo<bool>();
                p.Dipendente= r["dipendente"].ValoreCampo<bool>();
                p.RiferimentoDisabilita= r["rifdisabile"].ValoreCampo<string>();
                p.RiferimentoForzeOrdine= r["rifforzeordine"].ValoreCampo<string>();


                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Operatore TransformToOperatore(this DataRow r)
        {
            Operatore p = new Operatore();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Nominativo = r["nominativo"].ValoreCampo<string>();
                p.Password = r["password"].ValoreCampo<string>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Bagnino TransformToBagnino(this DataRow r)
        {
            Bagnino p = new Bagnino();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Nominativo = r["nominativo"].ValoreCampo<string>();
                p.Password = r["password"].ValoreCampo<string>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static PuntoVendita TransformToPuntoVendita(this DataRow r)
        {
            PuntoVendita p = new PuntoVendita();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Insegna = r["insegna"].ValoreCampo<string>();
                p.IpKube = r["ipkube"].ValoreCampo<string>();
                try
                {
                    p.PortaKube = r["PortaKube"].ValoreCampo<int>();
                }
                catch (Exception)
                {
                    p.PortaKube = 9100;
                }
                p.OrarioMezzaGiornata = r["OrarioMezzaGiornata"].ValoreCampo<DateTime>();
                p.Indirizzo = r["indirizzo"].ValoreCampo<string>();
                p.Cap = r["cap"].ValoreCampo<string>();
                p.Localita = r["localita"].ValoreCampo<string>();
                p.Provincia = r["provincia"].ValoreCampo<string>();
                p.Stato = r["stato"].ValoreCampo<string>();
                p.Telefono = r["telefono"].ValoreCampo<string>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static OperatorePuntoVendita TransformToOpv(this DataRow r)
        {
            OperatorePuntoVendita p = new OperatorePuntoVendita();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Operatore.ID = r["idoperatore"].ValoreCampo<int>();
                p.PuntoVendita.ID = r["idpuntovendita"].ValoreCampo<int>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Vendita TransformToVendita(this DataRow r)
        {
            Vendita p = new Vendita();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Anno = r["anno"].ValoreCampo<int>();
                p.ProgressivoAnno= r["progressivo"].ValoreCampo<int>();
                p.TipoVoce.ID = r["idtipovoce"].ValoreCampo<int>();
                p.DataCreazione = r["dataregistrazione"].ValoreCampo<DateTime>();
                p.Dal = r["dal"].ValoreCampo<DateTime>();
                p.Al = r["al"].ValoreCampo<DateTime>();
                p.DataScadenzaPreventivo = r["DataScadenzaPreventivo"].ValoreCampo<DateTime>();
                p.PuntoVendita.ID = r["idpuntovendita"].ValoreCampo<int>();
                p.OperatoreCassa.ID = r["idoperatore"].ValoreCampo<int>();
                p.NominativoCliente.ID = r["idnominativo"].ValoreCampo<int>();
                p.ConvenzioneOperatoreTuristico.ID = r["idconvenzione"].ValoreCampo<int>();
                p.CanalediVendita.ID = r["idcanaledivendita"].ValoreCampo<int>();
                p.MezzaGiornata = r["mezzagiornata"].ValoreCampo<bool>();
                p.Stagionale = r["stagionale"].ValoreCampo<bool>();
                p.TariffaRilevata = r["tariffarilevata"].ValoreCampo<decimal>();
                p.PercSconto = r["percsconto"].ValoreCampo<int>();
                p.Sconto = r["sconto"].ValoreCampo<decimal>();
                p.AliquotaIva.ID = r["idiva"].ValoreCampo<int>();
                p.Annotazioni = r["annotazioni"].ValoreCampo<string>();
                p.DataOraOperazioneAnnullo = r["DATAORAOPERAZIONEANNULLO"].ValoreCampo<DateTime>();
                p.GGTotaliProdotto = r["GGTotaliProdotto"].ValoreCampo<int>();
                p.Provvisoria= r["provvisoria"].ValoreCampo<bool>();

                p.Chiusa = r["chiusa"].ValoreCampo<bool>();
                p.DataChiusura = r["DATACHIUSURA"].ValoreCampo<DateTime>();
                p.OperatoreChiusura.ID = r["idoperatorechiusura"].ValoreCampo<int>();
                p.DataOraOperazioneChiusura = r["DATAORAOPERAZIONECHIUSURA"].ValoreCampo<DateTime>();

                p.Stornata = r["stornata"].ValoreCampo<bool>();
                p.OperatoreStorno.ID = r["idoperatorestorno"].ValoreCampo<int>();
                p.DataOraOperazioneStorno = r["DATAORAOPERAZIONESTORNO"].ValoreCampo<DateTime>();

                p.IDListino = r["idlistino"].ValoreCampo<int>();

                p.TemporaneaInternet = r["temporanea_internet"].ValoreCampo<bool>();
                p.Da_Fatturare= r["da_fatturare"].ValoreCampo<bool>();

                if (r.Table.Columns.Contains("ImportoCauzione"))
                {
                    p.ImportoCauzione = r["ImportoCauzione"].ValoreCampo<decimal>();
                    p.DataOraCauzione = r["DataOraCauzione"].ValoreCampo<DateTime>();
                    p.OperatoreCauzione.ID = r["IdOperatoreCauzione"].ValoreCampo<int>();
                    p.DataOraResoCauzione = r["DataOraResoCauzione"].ValoreCampo<DateTime>();
                    p.OperatoreResoCauzione.ID = r["IdOperatoreResoCauzione"].ValoreCampo<int>();
                }

                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static DettaglioVendita TransformToDettaglioVendita(this DataRow r)
        {
            DettaglioVendita p = new DettaglioVendita();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Vendita.ID = r["idvendita"].ValoreCampo<int>();
                p.Dal = r["dal"].ValoreCampo<DateTime>();
                p.Al = r["al"].ValoreCampo<DateTime>();
                p.Pacchetto.ID = r["idpacchetto"].ValoreCampo<int>();
                p.Settore.ID = r["idsettore"].ValoreCampo<int>();
                p.Posizione.ID = r["idposizione"].ValoreCampo<int>();
                p.Operatore.ID = r["idoperatore"].ValoreCampo<int>();
                p.IDPadre = r["idpadre"].ValoreCampo<int>();
                p.InsegnaPosto = r["posto"].ValoreCampo<string>();
                p.InsegnaPosto2 = r["posto2"].ValoreCampo<string>();
                p.ImportoLordo = r["importo"].ValoreCampo<decimal>();
                p.ImportoLocked = r["LOCK_IMPORTO"].ValoreCampo<bool>();

                p.ImportoSconto = r["IMPORTOSCONTO"].ValoreCampo<decimal>();
                p.PercSconto = r["PERCSCONTO"].ValoreCampo<int>();
                p.ImportoScontoLocked = r["LOCK_SCONTO"].ValoreCampo<bool>();


                p.Riga = r["riga"].ValoreCampo<int>();
                p.Colonna = r["colonna"].ValoreCampo<int>();
                p.DataCreazione = r["dataregistrazione"].ValoreCampo<DateTime>();

                p.RifInternet = r["rifinternet"].ValoreCampo<int>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static DettaglioVenditaRecord TransformToDettaglioVenditaRecord(this DataRow r)
        {
            DettaglioVenditaRecord p = new DettaglioVenditaRecord();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Dal = r["dal"].ValoreCampo<DateTime>();
                p.Al = r["al"].ValoreCampo<DateTime>();
                p.IDSettore= r["idsettore"].ValoreCampo<int>();
                p.InsegnaPosto = r["posto"].ValoreCampo<string>();
                p.InsegnaPosto2 = r["posto2"].ValoreCampo<string>();
                p.Annullato = r["annullato"].ValoreCampo<bool>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static TipoVoceDettaglioContratto TransformToTipoVoceVendita(DataRow r)
        {
            TipoVoceDettaglioContratto p = new TipoVoceDettaglioContratto();
            try
            {
                p.ID = r["ID"].ValoreCampo<int>();
                p.Descrizione = r["descrizione"].ValoreCampo<string>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static CanaleDiVendita TransformToCanaleVendita(DataRow r)
        {
            CanaleDiVendita p = new CanaleDiVendita();
            try
            {
                p.ID = r["ID"].ValoreCampo<int>();
                p.Descrizione = r["descrizione"].ValoreCampo<string>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Incasso TransformToIncasso(DataRow r)
        {
            Incasso p = new Incasso();
            try
            {
                p.ID = r["ID"].ValoreCampo<int>();
                p.Data = r["data"].ValoreCampo<DateTime>();
                p.Vendita.ID = r["idvendita"].ValoreCampo<int>();
                p.CodiceLotteria = r["codicelotteria"].ValoreCampo<string>();
                p.TipoOperazione = r["tipooperazione"].ValoreCampo<string>();
                p.TipoIncasso.ID = r["idtipovoce"].ValoreCampo<int>();
                p.ModalitaIncasso.ID = r["idmodalitaincasso"].ValoreCampo<int>();
                p.Buono.ID = r["idbuono"].ValoreCampo<int>();
                p.Voucher.ID = r["idvoucher"].ValoreCampo<int>();
                p.Pack.ID = r["idpack"].ValoreCampo<int>();
                p.PuntoVendita.ID = r["idpuntovendita"].ValoreCampo<int>();
                p.Settore.ID = r["idsettore"].ValoreCampo<int>();
                p.Importo = r["importo"].ValoreCampo<decimal>();
                p.DataRegistrazione = r["dataregistrazione"].ValoreCampo<DateTime>();
                p.Operatore.ID = r["idoperatore"].ValoreCampo<int>();
                p.PrgAnno= r["prg_anno"].ValoreCampo<int>();
                p.PrgGiornata = r["prg_giornata"].ValoreCampo<int>();

                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Buono TransformToBuono(DataRow r)
        {
            Buono p = new Buono();
            try
            {
                p.ID = r["ID"].ValoreCampo<int>();
                p.Codice = r["codice"].ValoreCampo<string>();
                p.Importo = r["importo"].ValoreCampo<decimal>();
                p.DataRegistrazione = r["dataregistrazione"].ValoreCampo<DateTime>();
                p.Utilizzato = r["utilizzato"].ValoreCampo<bool>();
                p.DataUtilizzo = r["datautilizzo"].ValoreCampo<DateTime>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Pack TransformToPack(DataRow r)
        {
            Pack p = new Pack();
            try
            {
                p.ID = r["ID"].ValoreCampo<int>();
                p.Codice = r["codice"].ValoreCampo<string>();
                p.Costo = r["costo"].ValoreCampo<decimal>();
                p.Ingressi = r["ingressi"].ValoreCampo<int>();
                p.Venduto = r["venduto"].ValoreCampo<bool>();
                p.DataVendita = r["DataVendita"].ValoreCampo<DateTime>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Voucher TransformToVoucher(DataRow r)
        {
            Voucher p = new Voucher();
            try
            {
                p.ID = r["ID"].ValoreCampo<int>();
                p.Codice = r["codice"].ValoreCampo<string>();
                p.Dal = r["Dal"].ValoreCampo<DateTime>();
                p.Al = r["Al"].ValoreCampo<DateTime>();
                p.Valido = r["valido"].ValoreCampo<bool>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }



        private static TipoIncasso TransformToTipoIncasso(DataRow r)
        {
            TipoIncasso p = new TipoIncasso();
            try
            {
                p.ID = r["ID"].ValoreCampo<int>();
                p.Descrizione = r["descrizione"].ValoreCampo<string>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static ModalitaIncasso TransformToModalitaIncasso(DataRow r)
        {
            ModalitaIncasso p = new ModalitaIncasso();
            try
            {
                p.ID = r["ID"].ValoreCampo<int>();
                p.Descrizione = r["descrizione"].ValoreCampo<string>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Zona TransformToZona(this DataRow r)
        {
            Zona p = new Zona();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Descrizione = r["descrizione"].ValoreCampo<string>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Settore TransformToSettore(this DataRow r)
        {
            Settore p = new Settore();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Zona.ID = r["idzona"].ValoreCampo<int>();
                p.Descrizione = r["descrizione"].ValoreCampo<string>();
                p.Righe = r["righe"].ValoreCampo<int>();
                p.Colonne= r["colonne"].ValoreCampo<int>();
                p.RigheInternet = r["righeinternet"].ValoreCampo<int>();
                p.ColonneInternet = r["colonneinternet"].ValoreCampo<int>();

                p.P1 = new PointD(r["P1X"].ValoreCampo<decimal>(),r["P1Y"].ValoreCampo<decimal>());
                p.P2 = new PointD(r["P2X"].ValoreCampo<decimal>(),r["P2Y"].ValoreCampo<decimal>());
                p.P3 = new PointD(r["P3X"].ValoreCampo<decimal>(),r["P3Y"].ValoreCampo<decimal>());
                p.P4 = new PointD(r["P4X"].ValoreCampo<decimal>(),r["P4Y"].ValoreCampo<decimal>());

                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Posto TransformToPosto(this DataRow r)
        {
            Posto p = new Posto();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Posizione.ID = r["idposizione"].ValoreCampo<int>();
                p.Settore.ID = r["idsettore"].ValoreCampo<int>();
                p.PacchettoPredefinito.ID = r["idpacchettopredefinito"].ValoreCampo<int>();
                p.BagninoPredefinito.ID = r["idbagnino"].ValoreCampo<int>();
                p.Riga = r["riga"].ValoreCampo<int>();
                p.Colonna = r["colonna"].ValoreCampo<int>();
                p.RigaInternet = r["rigainternet"].ValoreCampo<int>();
                p.ColonnaInternet = r["colonnainternet"].ValoreCampo<int>();
                p.Insegna= r["insegna"].ValoreCampo<string>();
                p.Insegna2 = r["insegna2"].ValoreCampo<string>();
                p.Visibile = r["visibile"].ValoreCampo<bool>();
                p.Origine = new PointF((float)r["cx"].ValoreCampo<double>(),(float)r["cy"].ValoreCampo<double>());
                p.Dimensioni = new SizeF((float)r["dw"].ValoreCampo<double>(), (float)r["dh"].ValoreCampo<double>());
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static ElementoGrafico TransformToElementoGrafico(this DataRow r)
        {
            ElementoGrafico p = new ElementoGrafico();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.TipoElemento = r["tipo"].ValoreCampo<string>();
                p.Settore.ID = r["idsettore"].ValoreCampo<int>();
                p.Insegna = r["insegna"].ValoreCampo<string>();
                p.Origine = new PointF((float)r["cx"].ValoreCampo<double>(), (float)r["cy"].ValoreCampo<double>());
                p.Dimensioni = new SizeF((float)r["dw"].ValoreCampo<double>(), (float)r["dh"].ValoreCampo<double>());
                p.BackGroundColor = Color.FromArgb(r["colorebg"].ValoreCampo<int>());
                p.BorderColor = Color.FromArgb(r["coloreborder"].ValoreCampo<int>());
                p.ImageFile = r["imagefile"].ValoreCampo<string>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private static PuntoVenditaSettore TransformToPvS(this DataRow r)
        {
            PuntoVenditaSettore p = new PuntoVenditaSettore();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Settore.ID = r["idsettore"].ValoreCampo<int>();
                p.PuntoVendita.ID = r["idpuntovendita"].ValoreCampo<int>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static IntervalloGiorni TransformToLunghPer(this DataRow r)
        {
            IntervalloGiorni p = new IntervalloGiorni();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Descrizione = r["descrizione"].ValoreCampo<string>();
                p.Da = r["da"].ValoreCampo<int>();
                p.A = r["a"].ValoreCampo<int>();
                p.Stagionale = r["stagionale"].ValoreCampo<bool>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Posizione TransformToPosizione(this DataRow r)
        {
            Posizione p = new Posizione();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Sigla = r["sigla"].ValoreCampo<string>();
                p.Descrizione = r["descrizione"].ValoreCampo<string>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Stagionalita TransformToStagionalita(this DataRow r)
        {
            Stagionalita p = new Stagionalita();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Descrizione = r["descrizione"].ValoreCampo<string>();
                p.Priorita = r["priorita"].ValoreCampo<int>();
                p.Stagionale = r["stagionale"].ValoreCampo<bool>();
                p.Anno = r["anno"].ValoreCampo<int>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Periodi TransformToPeriodi(this DataRow r)
        {
            Periodi p = new Periodi();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Dal = r["dal"].ValoreCampo<DateTime>();
                p.Al = r["al"].ValoreCampo<DateTime>();
                p.Stagionalita.ID = r["idstagionalita"].ValoreCampo<int>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Listino TransformToListino(this DataRow r)
        {
            Listino p = new Listino();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Descrizione = r["descrizione"].ValoreCampo<string>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Tariffa TransformToTariffa(this DataRow r)
        {
            Tariffa p = new Tariffa();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Listino.ID = r["idlistino"].ValoreCampo<int>();
                p.Pacchetto.ID = r["idpacchetto"].ValoreCampo<int>();
                p.Stagionalita.ID = r["idstagionalita"].ValoreCampo<int>();
                p.IntervalloGiorni.ID = r["idlunghezzaperiodo"].ValoreCampo<int>();
                p.Posizione.ID= r["idposizione"].ValoreCampo<int>();
                p.Importo = r["importo"].ValoreCampo<decimal>();
                p.ImportoMezza = r["importomezza"].ValoreCampo<decimal>();
                p.Divisore = r["divisore"].ValoreCampo<int>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Iva TransformToIva(this DataRow r)
        {
            Iva p = new Iva();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Sigla = r["sigla"].ValoreCampo<string>();
                p.Descrizione = r["descrizione"].ValoreCampo<string>();
                p.Aliquota = r["aliquota"].ValoreCampo<int>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Materiale TransformToMateriale(this DataRow r)
        {
            Materiale p = new Materiale();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Descrizione = r["descrizione"].ValoreCampo<string>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Pacchetto TransformToPacchetto(this DataRow r)
        {
            Pacchetto p = new Pacchetto();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Sigla = r["sigla"].ValoreCampo<string>();
                p.Descrizione = r["descrizione"].ValoreCampo<string>();
                p.DescrizioneEstesa = r["descrizioneestesa"].ValoreCampo<string>();

                p.IsProdotto = r["prodotto"].ValoreCampo<bool>();
                p.IsAccessorio = r["accessorio"].ValoreCampo<bool>();

                p.VisualizzaSuPianta = r["VisualizzaSuPianta"].ValoreCampo<bool>();


                p.IsExtra = r["extra"].ValoreCampo<bool>();
                p.IsPack = r["pack"].ValoreCampo<bool>();

                p.RichiediPeriodo = r["Richiedi_Periodo"].ValoreCampo<bool>();

                p.RepartoFiscale = r["repartofiscale"].ValoreCampo<int>();
                p.Colore = Color.FromArgb(r["colore"].ValoreCampo<int>());
                p.Iva.ID = r["idiva"].ValoreCampo<int>();

                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static ComposizionePacchetto TransformToComposizionePacchetto(this DataRow r)
        {
            ComposizionePacchetto p = new ComposizionePacchetto();
            try
            {
                p.ID = r["id"].ValoreCampo<int>();
                p.Pacchetto.ID = r["idpacchetto"].ValoreCampo<int>();
                p.Materiale.ID = r["idmateriale"].ValoreCampo<int>();
                p.Qta = r["qta"].ValoreCampo<int>();
                return p;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
