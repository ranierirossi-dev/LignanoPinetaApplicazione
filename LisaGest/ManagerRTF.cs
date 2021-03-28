using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.ManagerArchivi;
using System.Windows.Forms;

namespace DrBeachAdmin
{
    public static class ManagerRtf
    {
        public static void StampaChiusura(string nomefile, string puntovendita, DateTime data, List<VoceChiusura> lista)
        {
            string testo = System.IO.File.ReadAllText(nomefile);
            string rigaElenco = GetRigaRtfFromCodice(testo, "[rv]");
            foreach (VoceChiusura p in lista)
            {
                string riga = SostituzioneCodiciRigaChiusura(rigaElenco, p);
                testo = InsertRigaRtf(testo, riga, "[+01rv]");
            }
            testo = testo.Replace("[+01rv]", "");
            
            testo = SostituzioneCodiciDocumentoChiusura(testo, puntovendita, data, lista);
            // cancella la riga modello della tabella
            testo = CancellaTesto(testo, rigaElenco);

            string tempFile = Path.GetTempFileName();
            FileInfo f = new FileInfo(tempFile);
            string pathTemp = f.DirectoryName;
            string nome = f.Name;
            string estensione = f.Extension;
            string onlyname = nome.Substring(0, nome.Length - estensione.Length);
            nome = onlyname+".rtf";
            tempFile = Path.Combine(pathTemp, nome);

            string newfilename = Path.Combine(Application.StartupPath, tempFile);
            System.IO.File.WriteAllBytes(newfilename, Encoding.UTF8.GetBytes(testo));
            System.Diagnostics.Process.Start(newfilename);
        }
        
        public static void StampaChiusuraUffici(string nomefile, DateTime data, List<VoceChiusuraUfficio> lista)
        {
            string testo = System.IO.File.ReadAllText(nomefile);
            string rigaElenco = GetRigaRtfFromCodice(testo, "[rv]");
            foreach (VoceChiusuraUfficio p in lista)
            {
                string riga = SostituzioneCodiciRigaChiusuraUffici(rigaElenco, p);
                testo = InsertRigaRtf(testo, riga, "[+01rv]");
            }
            testo = testo.Replace("[+01rv]", "");

            testo = SostituzioneCodiciDocumentoChiusuraUffici(testo, data, lista);
            // cancella la riga modello della tabella
            testo = CancellaTesto(testo, rigaElenco);

            string tempFile = Path.GetTempFileName();
            FileInfo f = new FileInfo(tempFile);
            string pathTemp = f.DirectoryName;
            string nome = f.Name;
            string estensione = f.Extension;
            string onlyname = nome.Substring(0, nome.Length - estensione.Length);
            nome = onlyname + ".rtf";
            tempFile = Path.Combine(pathTemp, nome);

            string newfilename = Path.Combine(Application.StartupPath, tempFile);
            System.IO.File.WriteAllBytes(newfilename, Encoding.UTF8.GetBytes(testo));
            System.Diagnostics.Process.Start(newfilename);
        }

        //private static string InserisciTesto(string testoiniziale, string campodasostituire, string sostituiscicon)
        //{
        //    string parte1 = "";
        //    string parte2 = "";
        //    //string parte3 = "";
        //    int pos1Parte = 0;
        //    //int pos2parte = 0;
        //    //int pos3parte = 0;

        //    if (testoiniziale.Contains(campodasostituire))
        //    {
        //        pos1Parte = testoiniziale.IndexOf(campodasostituire, 0, StringComparison.InvariantCultureIgnoreCase);
        //        parte1 = testoiniziale.Substring(0, pos1Parte);
        //        parte2 = testoiniziale.Substring(pos1Parte + campodasostituire.Length);
        //    }
        //    return parte1 + sostituiscicon + parte2;
        //}

        private static string GetRigaRtfFromCodice(string testoRtf, string codice)
        {
            string parte1 = "";
            string parte2 = "";
            string parte3 = "";
            string parte4 = "";
            int pos1Parte = 0;

            if (testoRtf.Contains(codice))
            {
                pos1Parte = testoRtf.IndexOf(codice, 0, StringComparison.InvariantCultureIgnoreCase);
                parte1 = testoRtf.Substring(0, pos1Parte);
                parte2 = testoRtf.Substring(pos1Parte);
                //cerco la prima  occorrenza del termine riga /row sulla parte2 ed isolo la prima parte
                string fineriga = @"\row";
                string inizioriga = @"\trowd";
                if (parte2.Contains(fineriga))
                {
                    parte3 = parte2.Substring(0, fineriga.Length + parte2.IndexOf(fineriga, 0, StringComparison.InvariantCultureIgnoreCase));
                    if (parte1.LastIndexOf(inizioriga, StringComparison.InvariantCultureIgnoreCase) == -1)
                    { parte4 = parte1.Substring(parte1.IndexOf(inizioriga, 0, StringComparison.InvariantCultureIgnoreCase)); }
                    else
                    { parte4 = parte1.Substring(parte1.LastIndexOf(inizioriga, StringComparison.InvariantCultureIgnoreCase)); }
                }
            }
            return parte4 + parte3;
        }

        private static string SostituzioneCodiciRigaChiusura(string testo, VoceChiusura riga)
        {
            testo = testo.Replace("[rv]", "");
            testo = testo.Replace("[id]", riga.IDVendita.ToString());
            testo = testo.Replace("[ti]", riga.TipoOperazione);

            if (riga.Colonna == 0)
            {
                testo = testo.Replace("[im]", riga.Importo.ToString("n2"));
                testo = testo.Replace("[im+1]", "");
            }
            else
            {
                testo = testo.Replace("[im]", "");
                testo = testo.Replace("[im+1]", riga.Importo.ToString("n2"));
            }

            testo = testo.Replace("[re]", riga.Data.ToString());
            testo = testo.Replace("[op]", riga.Operatore);
            testo = testo.Replace("[zo]", riga.Zona);
            return testo;
            //testo = testo.Replace("[im]", riga.Importo.ToString("n2"));
            //testo = testo.Replace("[re]", riga.Data.ToString());
            //testo = testo.Replace("[op]", riga.Operatore);
            //return testo;
        }

        private static string SostituzioneCodiciRigaChiusuraUffici(string testo, VoceChiusuraUfficio riga)
        {
            testo = testo.Replace("[rv]", "");
            testo = testo.Replace("[ufficio]", riga.Ufficio);

            if (riga.Colonna == 0)
            {
                testo = testo.Replace("[incasso]", riga.Incasso.ToString("n2"));
                testo = testo.Replace("[incasso+1]", "");
                testo = testo.Replace("[internet]", riga.Internet.ToString("n2"));
                testo = testo.Replace("[internet+1]", "");
            }
            else
            {
                testo = testo.Replace("[incasso]", "");
                testo = testo.Replace("[incasso+1]", riga.Incasso.ToString("n2"));
                testo = testo.Replace("[internet]", "");
                testo = testo.Replace("[internet+1]", riga.Internet.ToString("n2"));
            }
            return testo;
        }

        private static string SostituzioneCodiciDocumentoChiusura(string testo, string pv, DateTime data, List<VoceChiusura> lista)
        {
            testo = testo.Replace("[pv]", pv);
            testo = testo.Replace("[datachiusura]", data.ToShortDateString());

            testo = testo.Replace("[totacc]", lista.Where(x => x.Colonna == 0 && x.TipoVoceIncasso.ToLower() == "acconto" && x.TipoOperazione.ToLower() != "internet").ToList().Sum(y => y.Importo).ToString("n2"));
            testo = testo.Replace("[totsal]", lista.Where(x => x.Colonna == 0 && x.TipoVoceIncasso.ToLower() == "saldo" && x.TipoOperazione.ToLower() != "internet").ToList().Sum(y => y.Importo).ToString("n2"));
            testo = testo.Replace("[totint]", lista.Where(x => x.Colonna == 0 && x.TipoOperazione.ToLower() == "internet").ToList().Sum(y => y.Importo).ToString("n2"));

            testo = testo.Replace("[totacc+1]", lista.Where(x => x.Colonna == 1 && x.TipoVoceIncasso.ToLower() == "acconto" && x.TipoOperazione.ToLower() != "internet").ToList().Sum(y => y.Importo).ToString("n2"));
            testo = testo.Replace("[totsal+1]", lista.Where(x => x.Colonna == 1 && x.TipoVoceIncasso.ToLower() == "saldo" && x.TipoOperazione.ToLower() != "internet").ToList().Sum(y => y.Importo).ToString("n2"));
            testo = testo.Replace("[totint+1]", lista.Where(x => x.Colonna == 1 && x.TipoOperazione.ToLower() == "internet").ToList().Sum(y => y.Importo).ToString("n2"));


            testo = testo.Replace("[totgen]", (lista.Sum(x => x.Importo) - lista.Where(x => x.TipoOperazione.ToLower() == "internet").ToList().Sum(y => y.Importo)).ToString("n2"));
            testo = testo.Replace("[dataora]", DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToShortTimeString());

            return testo;
        }

        private static string SostituzioneCodiciDocumentoChiusuraUffici(string testo, DateTime data, List<VoceChiusuraUfficio> lista)
        {
            testo = testo.Replace("[datachiusura]", data.ToShortDateString());

            testo = testo.Replace("[totinternet]", lista.Where(x=> x.Colonna==0).Sum(y => y.Internet).ToString("n2"));
            testo = testo.Replace("[totincassi]", lista.Where(x => x.Colonna == 0).Sum(y => y.Incasso).ToString("n2"));

            testo = testo.Replace("[totinternet+1]", lista.Where(x => x.Colonna == 1).Sum(y => y.Internet).ToString("n2"));
            testo = testo.Replace("[totincassi+1]", lista.Where(x => x.Colonna == 1).Sum(y => y.Incasso).ToString("n2"));



            testo = testo.Replace("[totgen]", lista.Sum(x => x.Internet + x.Incasso).ToString("n2"));
            testo = testo.Replace("[dataora]", DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToShortTimeString());

            return testo;
        }

        private static string CancellaTesto(string testo, string testodacancellare)
        {
            if (testo.Contains(testodacancellare))
                testo = testo.Replace(testodacancellare, "");

            return testo;
        }

        private static string InsertRigaRtf(string testoRtf, string rigaDaInserire, string codiceSegnalatoreInserimento)
        {
            string parte1 = "";
            int posizione = 0;

            if (testoRtf.Contains(codiceSegnalatoreInserimento))
            {
                parte1 = testoRtf.Substring(0, testoRtf.IndexOf(codiceSegnalatoreInserimento, 0, StringComparison.InvariantCultureIgnoreCase));
                //cerco la prima  occorrenza del termine riga /row sulla parte2 ed isolo la prima parte
                string fineriga = @"\row";
                posizione = fineriga.Length + parte1.LastIndexOf(fineriga, StringComparison.InvariantCultureIgnoreCase);
                if (posizione == -1)
                    posizione = parte1.Length;

                testoRtf = testoRtf.Insert(posizione, rigaDaInserire);
            }
            return testoRtf;


        }

    }
}
