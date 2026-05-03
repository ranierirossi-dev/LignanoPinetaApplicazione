using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Repository.Occupazione;
using GemBox.Document;
using System.IO;
using System.Windows.Forms;
using GemBox.Document.Tables;
using System.Data;
using Crud;
using Repository.Incassi;
using System.Threading;

namespace Cassa.Stampa
{

    [StructLayout(LayoutKind.Sequential)]
    public struct DOCINFO
    {
        [MarshalAs(UnmanagedType.LPWStr)]
        public string pDocName;
        [MarshalAs(UnmanagedType.LPWStr)]
        public string pOutputFile;
        [MarshalAs(UnmanagedType.LPWStr)]
        public string pDataType;
    }


    public class PrintDirect
    {
        [DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = false,
       CallingConvention = CallingConvention.StdCall)]
        public static extern long OpenPrinter(string pPrinterName, ref IntPtr phPrinter, int pDefault);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = false,
       CallingConvention = CallingConvention.StdCall)]
        public static extern long StartDocPrinter(IntPtr hPrinter, int Level, ref DOCINFO pDocInfo);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = true,
       CallingConvention = CallingConvention.StdCall)]
        public static extern long StartPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", CharSet = CharSet.Ansi, ExactSpelling = true,
       CallingConvention = CallingConvention.StdCall)]
        public static extern long WritePrinter(IntPtr hPrinter, string data, int buf, ref int pcWritten);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = true,
       CallingConvention = CallingConvention.StdCall)]
        public static extern long EndPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = true,
       CallingConvention = CallingConvention.StdCall)]
        public static extern long EndDocPrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = true,
       CallingConvention = CallingConvention.StdCall)]
        public static extern long ClosePrinter(IntPtr hPrinter);
    }

    public static class StampaBolletta
    {
        public static string TraduciUfficio(string originale)
        {
            return originale;
        }

        public static void Stampa(Vendita vendita, string TipoIncasso, decimal importoincassato, List<DettaglioVendita> dettaglidastampare)
        {
            if (TipoIncasso == "ristampa")
            {
                StampaRiepilogo(vendita);
                return;
            }
            Vendita tempV = new Vendita();
            tempV.Dettagli = dettaglidastampare;
            List<DettaglioVendita> listaOrdinata = new List<DettaglioVendita>();
            listaOrdinata.AddRange(tempV.DettagliIsProdotto);
            listaOrdinata.AddRange(tempV.DettagliIsAccessorio);
            listaOrdinata = listaOrdinata.OrderBy(x => x.InsegnaPosto2).OrderBy(y => y.Dal).ToList();
            listaOrdinata.AddRange(tempV.DettagliIsExtra);

            dettaglidastampare.Clear();
            dettaglidastampare.AddRange(listaOrdinata);


            ComponentInfo.SetLicense("DEFR-0NDE-HT7P-JZE5");

            decimal icaparra = 0;
            decimal iACorrispettivo = 0;
            decimal iImporto = 0;
            decimal iDaSaldare = 0;

            string modelName = "";
            string tipoDoc = "";

            switch (TipoIncasso.ToLower())
            {
                case "preventivo":
                    tipoDoc = "preventivo";
                    break;
                case "acconto":
                    icaparra = 0;
                    iImporto = importoincassato;
                    iACorrispettivo = importoincassato;
                    iDaSaldare = vendita.TotaleNetto - vendita.TotaleIncassi;
                    tipoDoc = "caparra";
                    break;
                case "caparra":
                    icaparra = importoincassato;
                    iImporto = 0;
                    iACorrispettivo = 0;
                    iDaSaldare = vendita.TotaleNetto - vendita.TotaleIncassi;
                    tipoDoc = "caparra";
                    break;
                case "saldo":
                    iImporto = importoincassato;
                    icaparra = 0;
                    iACorrispettivo = vendita.TotaleNetto - vendita.TotaleAcconti;
                    iDaSaldare = 0;
                    tipoDoc = "saldo";
                    break;
                case "annullamento":
                    iImporto = 0;
                    icaparra = 0;
                    tipoDoc = "annullato";
                    break;
                case "chiusura":
                    iImporto = 0;
                    icaparra = 0;
                    tipoDoc = "annullato";
                    break;
                default:
                    break;
            }

            switch (tipoDoc)
            {
                case "preventivo":
                    modelName = "preventivo.docx";
                    break;
                case "caparra":
                    modelName = "caparra.docx";
                    break;
                case "acconto":
                    modelName = "acconto.docx";
                    break;
                case "saldo":
                    modelName = "saldo.docx";
                    break;
                case "annullato":
                    modelName = "annullato.docx";
                    break;
                default:
                    modelName = "saldo.docx";
                    break;
            }


            Program.VerificaEsistenzaTemplate(Path.Combine(ParametriGlobali.PathTemplates, modelName));

            var document = DocumentModel.Load(Path.Combine(ParametriGlobali.PathTemplates, modelName));

            // tipo operazione
            // chiusura
            // acconto
            // saldo
            // supplemento

            // NOME E COGNOME

            List<Tuple<string, string>> elencoCampi = new List<Tuple<string, string>>();

            string oggi = DateTime.Today.ToShortDateString();

            string giorno3 = DateTime.Today.AddDays(3).ToShortDateString();
            string giorno4 = DateTime.Today.AddDays(4).ToShortDateString();
            string nominativo = vendita.NominativoCliente.NominativoCompleto;
            string indirizzo = vendita.NominativoCliente.Indirizzo;
            string email = vendita.NominativoCliente.Email1;
            string localitacompleta = vendita.NominativoCliente.LocalitaCompleta;
            string titoloUfficio = Program.SettoreAttivo.Zona.Descrizione;
            string settore = Program.SettoreAttivo.Descrizione;
            string progressivo = "001-20";
            string prgdoc = "";
            string anno = DateTime.Today.Year.ToString();
            string IdPrenotazione = "";
            double giorni = 0;
            DateTime dataObrellone = DateTime.Today.AddDays(3);

            if (vendita.Incassi.Count != 0)
            {
                progressivo = vendita.Incassi.Last().PrgAnno.ToString() + "-" + vendita.Incassi.Last().PrgGiornata.ToString();
                prgdoc = vendita.Incassi.Last().PrgGiornata.ToString();
            }
            else
            { progressivo = "?.?"; }


            if (tipoDoc == "storno") { progressivo += "/ STORNO"; };

            titoloUfficio = "BAGNO " + Program.SettoreAttivo.Descrizione.Substring(0, 1);
            settore = "BANDIERA " + Program.SettoreAttivo.Descrizione.Substring(2);

            IdPrenotazione = vendita.ID.ToString();

            elencoCampi.Add(new Tuple<string, string>("nominativo", nominativo));
            elencoCampi.Add(new Tuple<string, string>("ind", indirizzo));
            elencoCampi.Add(new Tuple<string, string>("email", email));
            elencoCampi.Add(new Tuple<string, string>("loc", localitacompleta));
            elencoCampi.Add(new Tuple<string, string>("ufficio", titoloUfficio));
            elencoCampi.Add(new Tuple<string, string>("oggi", oggi));
            elencoCampi.Add(new Tuple<string, string>("settore", settore));
            elencoCampi.Add(new Tuple<string, string>("prg", progressivo));
            elencoCampi.Add(new Tuple<string, string>("prgdoc", prgdoc));
            elencoCampi.Add(new Tuple<string, string>("anno", anno));
            elencoCampi.Add(new Tuple<string, string>("ID", IdPrenotazione));

            int riga = 0;


            try
            {
                Table[] tables = document.GetChildElements(true, ElementType.Table).Cast<Table>().ToArray();
                Table detailTable = tables[0];
                // INIZIO CODICE PER LA GENERAZIONE DELLA TABELLA DEI DETTAGLI

                /// creazione delle righe della tabella per la stampa degli articoli
                for (int i = 0; i < dettaglidastampare.Count - 1; i++)
                    detailTable.Rows.Insert(0, detailTable.Rows[0].Clone(true));

                foreach (DettaglioVendita dettaglio in dettaglidastampare)
                {
                    // Create a row and add it to table.
                    //var row = new TableRow(document);
                    //detailTable.Rows.Add(row);

                    string pacchetto = dettaglio.Pacchetto.Sigla.ToUpper();
                    string ombrellone = dettaglio.InsegnaPosto2.ToUpper();
                    string strDal = dettaglio.Dal.ToShortDateString();
                    string strAl = dettaglio.Al.ToShortDateString();
                    string strDal1 = dettaglio.Dal.AddDays(1).ToShortDateString();
                    string dscrPacchetto = dettaglio.Pacchetto.DescrizioneEstesa.ToUpper();
                    string prezzoDettaglio = String.Format("{0:n}", dettaglio.ImportoNetto);

                    if (ombrellone != "")
                    {
                        detailTable.Rows[riga].Cells[0].Blocks.Cast<Paragraph>(0).Content.LoadText(ombrellone);
                        detailTable.Rows[riga].Cells[1].Blocks.Cast<Paragraph>(0).Content.LoadText(string.Format("{4}\nDal {0} al {1} (n° gg {2})  € {3}", strDal, strAl, (dettaglio.Al.Subtract(dettaglio.Dal).TotalDays + 1).ToString(), prezzoDettaglio, dscrPacchetto));
                        try
                        {
                            detailTable.Rows[riga].Cells[3].Blocks.Cast<Paragraph>(0).Content.LoadText(ombrellone);
                            detailTable.Rows[riga].Cells[4].Blocks.Cast<Paragraph>(0).Content.LoadText(string.Format("{4}\nDal {0} al {1} (n° gg {2})  € {3}", strDal, strAl, (dettaglio.Al.Subtract(dettaglio.Dal).TotalDays + 1).ToString(), prezzoDettaglio, dscrPacchetto));
                        }
                        catch (Exception)
                        { }
                        giorni += (dettaglio.Al.Subtract(dettaglio.Dal).TotalDays + 1);
                        if (dettaglio.Dal >= dataObrellone) { dataObrellone = dettaglio.Dal; };
                    }
                    else
                    {
                        detailTable.Rows[riga].Cells[0].Blocks.Cast<Paragraph>(0).Content.LoadText(ombrellone);
                        //detailTable.Rows[riga].Cells[1].Blocks.Cast<Paragraph>(0).Content.LoadText(string.Format("{0} ", dscrPacchetto));
                        detailTable.Rows[riga].Cells[1].Blocks.Cast<Paragraph>(0).Content.LoadText(string.Format("{4}\nDal {0} al {1} (n° gg {2})  € {3}", strDal, strAl, (dettaglio.Al.Subtract(dettaglio.Dal).TotalDays + 1).ToString(), prezzoDettaglio, dscrPacchetto));
                        try
                        {
                            detailTable.Rows[riga].Cells[3].Blocks.Cast<Paragraph>(0).Content.LoadText(ombrellone);
                            //detailTable.Rows[riga].Cells[4].Blocks.Cast<Paragraph>(0).Content.LoadText(string.Format("{0} ", dscrPacchetto));
                            detailTable.Rows[riga].Cells[4].Blocks.Cast<Paragraph>(0).Content.LoadText(string.Format("{4}\nDal {0} al {1} (n° gg {2})  € {3}", strDal, strAl, (dettaglio.Al.Subtract(dettaglio.Dal).TotalDays + 1).ToString(), prezzoDettaglio, dscrPacchetto));
                        }
                        catch (Exception)
                        {

                        }
                    }
                    riga++;
                }
            }
            catch (Exception)
            {
                //return;
            }

            string DisclaimerCaparra = "Il [giorno4] la presente prenotazione si annullerà automaticamente. La caparra non viene rimborsata.";
            string ValiditaDocumento = "VALIDO FINO AL [giorno3]";

            if (tipoDoc == "caparra")
            {
                try
                {
                    decimal przGiorno = (vendita.TotaleNetto / Convert.ToDecimal(giorni));
                    decimal gioniValidi = vendita.TotaleCaparre / (przGiorno == 0 ? 1 : przGiorno);
                    giorno3 = dataObrellone.AddDays(Convert.ToDouble(gioniValidi)).ToShortDateString();
                    giorno4 = dataObrellone.AddDays(Convert.ToDouble(gioniValidi + 1)).ToShortDateString();

                    if (dataObrellone > DateTime.Today.AddDays(270))
                    {
                        document.Content.Replace("[ValiditaDocumento]", "");
                        document.Content.Replace("[DisclaimerCaparra]", "");
                    }
                    else
                    {
                        document.Content.Replace("[ValiditaDocumento]", ValiditaDocumento);
                        document.Content.Replace("[DisclaimerCaparra]", DisclaimerCaparra);
                    }
                }
                catch (Exception)
                {

                }

            }
            elencoCampi.Add(new Tuple<string, string>("giorno3", giorno3));
            elencoCampi.Add(new Tuple<string, string>("giorno4", giorno4));
            int progressivoNum = 0;
            progressivoNum = vendita.ProgressivoAnno;
            elencoCampi.Add(new Tuple<string, string>("importo", String.Format("{0:n}", iImporto)));
            elencoCampi.Add(new Tuple<string, string>("caparra", String.Format("{0:n}", icaparra)));
            elencoCampi.Add(new Tuple<string, string>("dasaldare", String.Format("{0:n}", vendita.TotaleDaPagare)));
            elencoCampi.Add(new Tuple<string, string>("saldo", String.Format("{0:n}", iImporto)));
            if (Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetNumeroSaldi(vendita.ID) > 1)
            {
                elencoCampi.Add(new Tuple<string, string>("corrispettivo", String.Format("{0:n}", iImporto)));
                elencoCampi.Add(new Tuple<string, string>("caparre", String.Format("{0:n}", 0)));
            }
            else
            {
                elencoCampi.Add(new Tuple<string, string>("corrispettivo", String.Format("{0:n}", iACorrispettivo)));
                elencoCampi.Add(new Tuple<string, string>("caparre", String.Format("{0:n}", vendita.TotaleCaparre)));
            }
            elencoCampi.Add(new Tuple<string, string>("prg", progressivoNum.ToString()));
            //---------------------------------------------------------------------------------------------------
            foreach (Tuple<string, string> tupla in elencoCampi)
            {
                document.Content.Replace("[" + tupla.Item1 + "]", tupla.Item2);
            }
            string nomefile = Program.PrefissoFilePdf() + "_" + vendita.ID.ToString() + "_" + tipoDoc + ".pdf";
            string pathPdfs = ParametriGlobali.PathPdfs;
            string pathFile = Path.Combine(pathPdfs, nomefile);
            // document.Save(pathFile, SaveOptions.PdfDefault);
            try
            {
                if (Program.configFile.StampaBolletta == 1)
                {
                    document.Print(Program.configFile.StampanteBolletta);
                }

            }
            catch (Exception)
            {
                try
                {
                    document.Print();
                }
                catch (Exception)
                {
                    MessageBox.Show("Non sono riuscito a stampare, verifica le stampanti !");
                }
            }


            #region scontrino

            //if (importoincassato > 0)
            //{
            bool ImportiRigaPerRiga = true;
            if (importoincassato == dettaglidastampare.Sum(x => x.ImportoNetto))
            { ImportiRigaPerRiga = true; }
            else
            { ImportiRigaPerRiga = false; }


            if (TipoIncasso == "saldo" || TipoIncasso == "acconto")
            {
                if (vendita.Incassi.Count != 0)
                {
                    /// QUA DETERMINO IL TIPO DI INCASSO
                    /// 
                    Incasso incasso = vendita.Incassi.OrderByDescending(x => x.ID).First();
                    Pack packUtilizzato = null;
                    ///////////////////////////////////////////////////////////////////////

                    XonXoffLibrary.XonXoff.IstesECR ecr = new XonXoffLibrary.XonXoff.IstesECR();
                    ecr.Server = Program.PuntoVenditaSelezionato.IpKube;
                    ecr.Port = Program.PuntoVenditaSelezionato.PortaKube;
                    StringBuilder sb = new StringBuilder();

                    titoloUfficio = Program.PuntoVenditaSelezionato.Insegna;

                    sb.Append(ecr.Messaggio(TipoIncasso.ToUpper()));
                    sb.Append(ecr.Messaggio("".PadLeft(32, '-')));
                    foreach (DettaglioVendita dettaglio in dettaglidastampare)
                    {
                        // aggiornamento del codice del pack venduto
                        if (dettaglio.Pacchetto.IsPack)
                        {
                            Pack pack = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetInfoPack(dettaglio.InsegnaPosto2);
                            if (pack != null)
                            {
                                Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.SetVenditaPack(pack);
                                Program.DescrizionePackInVendita = "";
                            }
                        }
                        // SE PAGO CON UN PACCHETTO INGRESSI, ALLORA AZZERO L'IMPORTO DEL PAGAMENTO 
                        if (incasso.ModalitaIncasso.Descrizione.ToLower() == "pack")
                        {
                            packUtilizzato = Program.ProxyProgramma.RepositoryAttivo.RepoIncassi.GetInfoPack(incasso.Pack.Codice);
                            dettaglio.ImportoLordo = 0;
                            importoincassato = 0;
                        }

                        if (ImportiRigaPerRiga)
                        {
                            sb.Append(ecr.Messaggio(dettaglio.Dal.ToString("dd/MM") + " -> " + dettaglio.Al.ToString("dd/MM") + " (" + "Giorni: " + (vendita.Al.Subtract(vendita.Dal).Days + 1).ToString() + ")"));
                            sb.Append(ecr.VenditaReparto(dettaglio.Pacchetto.RepartoFiscale, dettaglio.Pacchetto.Descrizione + " " + dettaglio.InsegnaPosto2, 1, (float)dettaglio.ImportoNetto));
                        }
                        else
                        {
                            sb.Append(ecr.Messaggio(dettaglio.Pacchetto.Descrizione + " " + dettaglio.InsegnaPosto2));
                            sb.Append(ecr.Messaggio(dettaglio.Dal.ToString("dd/MM") + " -> " + dettaglio.Al.ToString("dd/MM")));
                            sb.Append(ecr.Messaggio("Giorni: " + (vendita.Al.Subtract(vendita.Dal).Days + 1).ToString()));
                            sb.Append(ecr.Messaggio(""));
                        }
                    }

                    if (vendita.NominativoCliente.ID != 0)
                    {
                        sb.Append(ecr.Messaggio("".PadLeft(32, '-')));
                        sb.Append(ecr.Messaggio(vendita.NominativoCliente.NominativoCompleto));
                        sb.Append(ecr.Messaggio(vendita.NominativoCliente.Indirizzo));
                        sb.Append(ecr.Messaggio(vendita.NominativoCliente.LocalitaCompleta));
                        sb.Append(ecr.Messaggio("".PadLeft(32, '-')));
                    }

                    sb.Append(ecr.Messaggio(""));
                    sb.Append(ecr.Messaggio(string.Format("Pre. n. {0}", vendita.ID.ToString())));
                    sb.Append(ecr.Messaggio(""));

                    if (!ImportiRigaPerRiga)
                    {
                        switch (TipoIncasso.ToLower())
                        {
                            case "acconto":
                                sb.Append(ecr.VenditaReparto(1, "Acconto", 1, (float)importoincassato));
                                break;
                            default:
                                sb.Append(ecr.VenditaReparto(1, "Saldo", 1, (float)importoincassato));
                                break;
                        }
                    }



                    bool stampareScontrino = true;

                    if (incasso.ModalitaIncasso.Descrizione.ToLower() == "pack")
                    {
                        if (packUtilizzato != null)
                        {
                            sb.Append(ecr.Messaggio($"Pack {packUtilizzato.Codice}"));
                            sb.Append(ecr.Messaggio($"Ingresso {packUtilizzato.Usati} di {packUtilizzato.Ingressi}"));
                        }
                        sb.Append(ecr.PagamentoContanti());
                    }

                    if (incasso.ModalitaIncasso.Descrizione.ToLower() == "contanti")
                    {
                        sb.Append(ecr.PagamentoContanti());
                    }
                    if (incasso.ModalitaIncasso.Descrizione.ToLower() == "voucher")
                    {
                        sb.Append(ecr.Messaggio("Voucher:" + incasso.Voucher.Codice));
                        sb.Append(ecr.PagamentoContanti());
                    }


                    if (incasso.ModalitaIncasso.Descrizione.ToLower() == "pos")
                    {
                        if (incasso.CodiceLotteria != "")
                        {
                            sb.Append(@"""" + incasso.CodiceLotteria + @"""@37F");
                        }
                        sb.Append(ecr.PagamentoCartaElettronica());
                    }
                    if (incasso.ModalitaIncasso.Descrizione.ToLower() == "bonifico")
                    {
                        sb.Append(ecr.PagamentoCartaElettronica());
                    }



                    if (stampareScontrino)
                    {
                        if (ecr.Server != "1.1.1.1")
                        {
                            ecr.InviaAdECR(sb.ToString());
                            Thread.Sleep(2000);
                            sb.Clear();

                            sb.Append(ecr.PagamentoContanti());

                            ecr.InviaAdECR(sb.ToString());
                        }
                    }
                }
            }
            //}
            #endregion
        }

        public static void StampaCauzione(Vendita vendita, decimal importoCauzione)
        {
            ComponentInfo.SetLicense("DEFR-0NDE-HT7P-JZE5");

            string modelName = "saldo.docx";
            Program.VerificaEsistenzaTemplate(Path.Combine(ParametriGlobali.PathTemplates, modelName));
            var document = DocumentModel.Load(Path.Combine(ParametriGlobali.PathTemplates, modelName));

            string oggi = DateTime.Today.ToShortDateString();
            string nominativo = vendita.NominativoCliente.NominativoCompleto;
            string indirizzo = vendita.NominativoCliente.Indirizzo;
            string email = vendita.NominativoCliente.Email1;
            string localitacompleta = vendita.NominativoCliente.LocalitaCompleta;
            string titoloUfficio = "BAGNO " + Program.SettoreAttivo.Descrizione.Substring(0, 1);
            string settore = "BANDIERA " + Program.SettoreAttivo.Descrizione.Substring(2);
            string anno = DateTime.Today.Year.ToString();
            string IdPrenotazione = vendita.ID.ToString();
            string progressivo = "CAU-" + vendita.ID.ToString();

            string descrizioneCauzione = string.Format("CAUZIONE DI € {0:N2}", importoCauzione);

            try
            {
                Table[] tables = document.GetChildElements(true, ElementType.Table).Cast<Table>().ToArray();
                Table detailTable = tables[0];
                detailTable.Rows[0].Cells[0].Blocks.Cast<Paragraph>(0).Content.LoadText("");
                detailTable.Rows[0].Cells[1].Blocks.Cast<Paragraph>(0).Content.LoadText(descrizioneCauzione);
                try
                {
                    detailTable.Rows[0].Cells[3].Blocks.Cast<Paragraph>(0).Content.LoadText("");
                    detailTable.Rows[0].Cells[4].Blocks.Cast<Paragraph>(0).Content.LoadText(descrizioneCauzione);
                }
                catch (Exception) { }
            }
            catch (Exception) { }

            var elencoCampi = new List<Tuple<string, string>>
            {
                new Tuple<string, string>("nominativo", nominativo),
                new Tuple<string, string>("ind", indirizzo),
                new Tuple<string, string>("email", email),
                new Tuple<string, string>("loc", localitacompleta),
                new Tuple<string, string>("ufficio", titoloUfficio),
                new Tuple<string, string>("oggi", oggi),
                new Tuple<string, string>("settore", settore),
                new Tuple<string, string>("prg", progressivo),
                new Tuple<string, string>("prgdoc", IdPrenotazione),
                new Tuple<string, string>("anno", anno),
                new Tuple<string, string>("ID", IdPrenotazione),
                new Tuple<string, string>("giorno3", oggi),
                new Tuple<string, string>("giorno4", oggi),
                new Tuple<string, string>("importo", string.Format("{0:n}", importoCauzione)),
                new Tuple<string, string>("caparra", string.Format("{0:n}", 0)),
                new Tuple<string, string>("dasaldare", string.Format("{0:n}", 0)),
                new Tuple<string, string>("saldo", string.Format("{0:n}", importoCauzione)),
                new Tuple<string, string>("corrispettivo", string.Format("{0:n}", importoCauzione)),
                new Tuple<string, string>("caparre", string.Format("{0:n}", 0)),
            };

            foreach (Tuple<string, string> tupla in elencoCampi)
            {
                document.Content.Replace("[" + tupla.Item1 + "]", tupla.Item2);
            }

            try
            {
                if (Program.configFile.StampaBolletta == 1)
                {
                    document.Print(Program.configFile.StampanteBolletta);
                }
            }
            catch (Exception)
            {
                try
                {
                    document.Print();
                }
                catch (Exception)
                {
                    MessageBox.Show("Non sono riuscito a stampare, verifica le stampanti !");
                }
            }
        }

        public static void StampaScontrinoInternet(int idvendita)
        {
            #region scontrino

            Vendita vendita = Program.ClassePerOccupazione.GetSingolaVendita(idvendita);

            if (vendita.TotaleIncassi > 0)
            {
                XonXoffLibrary.XonXoff.IstesECR ecr = new XonXoffLibrary.XonXoff.IstesECR();
                ecr.Server = Program.PuntoVenditaSelezionato.IpKube;
                ecr.Port = Program.PuntoVenditaSelezionato.PortaKube;
                StringBuilder sb = new StringBuilder();
                string titoloUfficio = Program.PuntoVenditaSelezionato.Insegna;
                sb.Append(ecr.Messaggio("".PadLeft(32, '-')));
                foreach (DettaglioVendita dettaglio in vendita.Dettagli)
                {
                    sb.Append(ecr.Messaggio(dettaglio.Pacchetto.Descrizione + " " + dettaglio.InsegnaPosto2));
                    sb.Append(ecr.Messaggio(dettaglio.Dal.ToString("dd/MM") + " -> " + dettaglio.Al.ToString("dd/MM")));
                    sb.Append(ecr.Messaggio("Giorni: " + (vendita.Al.Subtract(vendita.Dal).Days + 1).ToString()));
                    sb.Append(ecr.Messaggio(""));
                }

                if (vendita.NominativoCliente.ID != 0)
                {
                    sb.Append(ecr.Messaggio("".PadLeft(32, '-')));
                    sb.Append(ecr.Messaggio(vendita.NominativoCliente.NominativoCompleto));
                    sb.Append(ecr.Messaggio(vendita.NominativoCliente.Indirizzo));
                    sb.Append(ecr.Messaggio(vendita.NominativoCliente.LocalitaCompleta));
                    sb.Append(ecr.Messaggio("".PadLeft(32, '-')));
                }

                sb.Append(ecr.Messaggio(""));
                sb.Append(ecr.Messaggio(string.Format("Pre. n. {0}", vendita.ID.ToString())));
                sb.Append(ecr.Messaggio(""));

                sb.Append(ecr.VenditaReparto(50, "Saldo", 1, (float)vendita.TotaleIncassi));

                sb.Append(ecr.PagamentoCartaElettronica());
                if (ecr.Server != "1.1.1.1")
                {
                    ecr.InviaAdECR(sb.ToString());
                    Thread.Sleep(2000);
                    sb.Clear();
                    sb.Append(ecr.PagamentoContanti());
                    ecr.InviaAdECR(sb.ToString());

                }
                #endregion
            }
        }

        private static void StampaRiepilogo(Vendita v)
        {
            ComponentInfo.SetLicense("DEFR-0NDE-HT7P-JZE5");

            string modelName = "Riepilogo.docx";

            Program.VerificaEsistenzaTemplate(Path.Combine(ParametriGlobali.PathTemplates, modelName));
            var document = DocumentModel.Load(Path.Combine(ParametriGlobali.PathTemplates, modelName));

            List<Tuple<string, string>> M = new List<Tuple<string, string>>();
            foreach (DettaglioVendita dettaglio in v.DataSourceDettagli)
            {
                string ombrellone = dettaglio.Pacchetto.Sigla + "\n" + dettaglio.InsegnaPosto2.ToUpper();
                string strDal = dettaglio.Dal.ToShortDateString();
                string strAl = dettaglio.Al.ToShortDateString();
                string strDal1 = dettaglio.Dal.AddDays(1).ToShortDateString();
                string dscrPacchetto = dettaglio.Pacchetto.DescrizioneEstesa.ToUpper();
                string prezzoDettaglio = dettaglio.ImportoNetto.ToString("N2");

                string i1 = ombrellone;
                string i2 = string.Format("{4}\nDal {0} al {1} (n° gg {2})  € {3}", strDal, strAl, (dettaglio.Al.Subtract(dettaglio.Dal).TotalDays + 1).ToString(), prezzoDettaglio, dscrPacchetto);
                M.Add(new Tuple<string, string>(i1, i2));
            }
            List<Tuple<string, string>> P = new List<Tuple<string, string>>();
            foreach (Incasso incasso in v.Incassi)
            {
                string i1 = incasso.Data.ToShortDateString();
                string i2 = incasso.Importo.ToString("N2") + " (" + incasso.ModalitaIncasso.Descrizione + ")";
                P.Add(new Tuple<string, string>(i1, i2));
            }
            if (P.Count == 0)
            {
                string i1 = "";
                string i2 = "";
                P.Add(new Tuple<string, string>(i1, i2));
            }


            DataTable dataTable1 = M.ListToDataTable();
            dataTable1.TableName = "M";
            DataTable dataTable2 = P.ListToDataTable();
            dataTable2.TableName = "P";
            // Execute mail merge process for "Items" merge range.
            try
            {
                document.MailMerge.Execute(dataTable1);
                document.MailMerge.Execute(dataTable2);
                document.MailMerge.Execute(
                new
                {
                    creazione = v.DettagliIsProdotto[0].DataCreazione.ToShortDateString(),
                    oggi = DateTime.Today.ToShortDateString(),
                    nominativo = v.NominativoCliente.NominativoCompleto,
                    ind = v.NominativoCliente.Indirizzo,
                    email = v.NominativoCliente.Email1,
                    loc = v.NominativoCliente.LocalitaCompleta,
                    ufficio = Program.SettoreAttivo.Zona.Descrizione,
                    settore = Program.SettoreAttivo.Descrizione,
                    anno = v.Dal.Year,
                    id = v.ID,
                    giorni = 0,
                    balance = v.TotaleDaPagare <= 0 ? "0.00" : v.TotaleDaPagare.ToString("N2")
                }); ;
            }
            catch (Exception)
            {

            }

            string nomefile = Program.PrefissoFilePdf() + "_" + v.ID.ToString() + "_riepilogo.pdf";
            string pathPdfs = ParametriGlobali.PathPdfs;
            string pathFile = Path.Combine(pathPdfs, nomefile);
            // document.Save(pathFile, SaveOptions.PdfDefault);

            try
            {
                document.Print(Program.configFile.StampanteBolletta);
            }
            catch (Exception)
            {
                try
                {
                    document.Print();
                }
                catch (Exception)
                {
                    MessageBox.Show("Non sono riuscito a stampare, verifica le stampanti !");
                }

            }

        }

        public static void StampaSuStampante(Bolletta b)
        {
            System.IntPtr lhPrinter = new System.IntPtr();

            DOCINFO di = new DOCINFO();
            int pcWritten = 0;
            //string st1;

            di.pDocName = "Bolletta";
            di.pDataType = "RAW";

            //lhPrinter contains the handle for the printer opened
            //If lhPrinter is 0 then an error has occured
            PrintDirect.OpenPrinter(b.Stampante, ref lhPrinter, 0);
            PrintDirect.StartDocPrinter(lhPrinter, 1, ref di);
            PrintDirect.StartPagePrinter(lhPrinter);


            string resetTipo = Char.ConvertFromUtf32(27) + Char.ConvertFromUtf32(64);
            PrintDirect.WritePrinter(lhPrinter, resetTipo, resetTipo.Length, ref pcWritten);

            RigaStampa.TipoRiga lastTipo = RigaStampa.TipoRiga.Corpo;

            try
            {
                foreach (var riga in b.Righe)
                {
                    string tipo = "";
                    switch (riga.Tipo)
                    {
                        case RigaStampa.TipoRiga.H1:
                            if (riga.Tipo != lastTipo)
                            {
                                tipo = Char.ConvertFromUtf32(27) + Char.ConvertFromUtf32(33) + Char.ConvertFromUtf32(48);
                                PrintDirect.WritePrinter(lhPrinter, tipo, tipo.Length, ref pcWritten);
                                lastTipo = riga.Tipo;
                            }
                            break;
                        case RigaStampa.TipoRiga.H2:
                            if (riga.Tipo != lastTipo)
                            {
                                tipo = Char.ConvertFromUtf32(29) + Char.ConvertFromUtf32(33) + Char.ConvertFromUtf32(16);
                                PrintDirect.WritePrinter(lhPrinter, tipo, tipo.Length, ref pcWritten);
                                lastTipo = riga.Tipo;
                            }
                            break;
                        case RigaStampa.TipoRiga.H3:

                            break;
                        case RigaStampa.TipoRiga.H4:

                            break;
                        case RigaStampa.TipoRiga.H5:

                            break;
                        case RigaStampa.TipoRiga.Corpo:
                            if (riga.Tipo != lastTipo)
                            {
                                tipo = resetTipo;
                                PrintDirect.WritePrinter(lhPrinter, tipo, tipo.Length, ref pcWritten);
                                lastTipo = riga.Tipo;
                            }
                            break;
                        default:

                            break;
                    }
                    PrintDirect.WritePrinter(lhPrinter, riga.Testo, riga.Testo.Length, ref pcWritten);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            PrintDirect.WritePrinter(lhPrinter, Char.ConvertFromUtf32(27) + "m", 2, ref pcWritten);

            PrintDirect.EndPagePrinter(lhPrinter);
            PrintDirect.EndDocPrinter(lhPrinter);
            PrintDirect.ClosePrinter(lhPrinter);

        }

        public static void StampaScontrinoLibero(string messaggio, int reparto, float importo, int tipoincasso)
        {
            // tipoincasso = 1 = contanti
            // tipoincasso = 2 = elettronico

            XonXoffLibrary.XonXoff.IstesECR ecr = new XonXoffLibrary.XonXoff.IstesECR();
            ecr.Server = Program.PuntoVenditaSelezionato.IpKube;
            ecr.Port = Program.PuntoVenditaSelezionato.PortaKube;
            StringBuilder sb = new StringBuilder();
            int lenmessaggio = messaggio.Length;
            while (messaggio != "")
            {
                if (messaggio.Length > 32)
                {
                    sb.Append(ecr.Messaggio(messaggio.Substring(0, 32)));
                    messaggio = messaggio.Substring(32);
                }
                else
                {
                    sb.Append(ecr.Messaggio(messaggio));
                    messaggio = "";
                }
            }
            sb.Append(ecr.VenditaReparto(reparto, "Sc.libero", 1, importo));

            if (tipoincasso==1) sb.Append(ecr.PagamentoContanti());
            if (tipoincasso == 2) sb.Append(ecr.PagamentoCartaElettronica());

            ecr.InviaAdECR(sb.ToString());
        }

        public static void ChiusuraX()
        {
            XonXoffLibrary.XonXoff.IstesECR ecr = new XonXoffLibrary.XonXoff.IstesECR();
            ecr.Server = Program.PuntoVenditaSelezionato.IpKube;
            ecr.Port = Program.PuntoVenditaSelezionato.PortaKube;
            StringBuilder sb = new StringBuilder();
            ecr.InviaAdECR("2f");

        }
        public static void ChiusuraZ()
        {
            XonXoffLibrary.XonXoff.IstesECR ecr = new XonXoffLibrary.XonXoff.IstesECR();
            ecr.Server = Program.PuntoVenditaSelezionato.IpKube;
            ecr.Port = Program.PuntoVenditaSelezionato.PortaKube;
            StringBuilder sb = new StringBuilder();
            ecr.InviaAdECR("1F");
        }

    }

}
