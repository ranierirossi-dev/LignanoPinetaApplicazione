using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Fatture
{
    public class FatturaTesta
    {

        public string CCR { get; set; }
        public string ESOLVER_TIPODOCUMENTO = "724";
        public string ESOLVER_TIPOREGISTROIVA = "V";
        public string ESOLVER_CODICECONDIZIONEPAGAMENTO = "ONL001";
        
        public string ESOLVER_CODICECENTROIMPUTAZIONE { get; set; }
        public int Id { get; set; }
        public int IDTipoDocumento { get; set; }
        public DateTime Data { get; set; }
        public string Numero { get; set; }
        public int IDAnagrafica { get; set; }
        public string CODICE_ESOLVER { get; set; }
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string RagioneSociale { get; set; }

        public List<FatturaRiga> Righe { get; set; }

        public string EsolverTES
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("TES;");//TIPO RECORD
                sb.Append(Numero + ";");//NUMERO REGISTRAZIONE
                sb.Append(Data.ToString("dd/MM/yyyy") + ";");//DATA REGISTRAZIONE
                sb.Append(ESOLVER_TIPODOCUMENTO + ";");//TIPO DOCUMENTO
                sb.Append(ESOLVER_TIPOREGISTROIVA + ";");//TIPO REGISTRO IVA
                sb.Append("0;");//FILLER
                sb.Append("DR" + IDAnagrafica.ToString() + ";");//CLI FOR ESTERNO
                sb.Append(ESOLVER_CODICECONDIZIONEPAGAMENTO + ";");//CODICE CONDIZIONE PAGAMENTO
                sb.Append(ESOLVER_CODICECENTROIMPUTAZIONE + ";");//CODICE CENTRO IMPUTAZIONE
                sb.Append(";");//CENTRO IMPUTAZIONE
                sb.Append(";");//TIPO RIGA
                sb.Append(";");// CODICE ARTICOLO
                sb.Append(";");//QTA
                sb.Append(";");//PREZZO
                sb.Append(";");//SCONTO 1
                sb.Append(";");// CODICE CLIENTE / FORNITORE ESTERNO
                sb.Append(";");//CODICE IVA
                sb.Append(";");//IMPORTO IN VALUTA


                sb.Append(";");//IMPONIBILE IN VALUTA
                sb.Append(";");//CODICE IVA
                sb.Append(";");//IMPORTO IVA IN VALUTA DELLA RIGA
                sb.Append(";");//CAUSALE CONTABILE
                sb.Append("");//DESCRIZIONE ESTESA


                return sb.ToString();
            }
        }
        public string EsolverIVA
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("IVA;");//TIPO RECORD
                sb.Append(Numero + ";");//NUMERO REGISTRAZIONE
                sb.Append(Data.ToString("dd/MM/yyyy") + ";");//DATA REGISTRAZIONE
                sb.Append(ESOLVER_TIPODOCUMENTO + ";");//TIPO DOCUMENTO
                sb.Append(ESOLVER_TIPOREGISTROIVA + ";");//TIPO REGISTRO IVA
                sb.Append("0;");//FILLER
                sb.Append("DR" + IDAnagrafica.ToString() + ";");//CLI FOR ESTERNO
                sb.Append(ESOLVER_CODICECONDIZIONEPAGAMENTO + ";");//CODICE CONDIZIONE PAGAMENTO
                sb.Append(ESOLVER_CODICECENTROIMPUTAZIONE + ";");//CODICE CENTRO IMPUTAZIONE
                sb.Append(";");//CENTRO IMPUTAZIONE
                sb.Append(";");//TIPO RIGA
                sb.Append(";");// CODICE ARTICOLO
                sb.Append(";");//QTA
                sb.Append(";");//PREZZO
                sb.Append(";");//SCONTO 1
                sb.Append(";");// CODICE CLIENTE / FORNITORE ESTERNO
                sb.Append(";");//CODICE IVA
                sb.Append(";");//IMPORTO IN VALUTA
                sb.Append("[IMPONI];");//IMPONIBILE IN VALUTA
                sb.Append("[CODIVA];");//CODICE IVA
                sb.Append("[IMPIVA];");//IMPORTO IVA IN VALUTA DELLA RIGA
                sb.Append(";");//CAUSALE CONTABILE
                sb.Append("");//DESCRIZIONE ESTESA


                return sb.ToString();
            }
        }


    }

    public class FatturaRiga
    {
        public int Id { get; set; }
        public int IDTestata { get; set; }
        public int NRiga { get; set; }
        public string Descrizione { get; set; }
        public decimal Qta { get; set; }
        public decimal Importo { get; set; }
        public decimal Totale { get; set; }
        public decimal PercIva { get; set; }
        public decimal Imponibile { get { return Math.Round(Importo / 1.22m, 2); } }
        public decimal Iva { get; set; }

        public string EsolverRIG30
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("RIG;");//TIPO RECORD
                                  //sb.Append("[NR];");//NUMERO REGISTRAZIONE
                                  //sb.Append("[DR];");//DATA REGISTRAZIONE
                                  //sb.Append("[TD];");//TIPO DOCUMENTO
                                  //sb.Append("[TRI];");//TIPO REGISTRO IVA
                                  //sb.Append("0;");//FILLER
                                  //sb.Append("[CFE];");//CLI FOR ESTERNO
                                  //sb.Append("[CCP];");//CODICE CONDIZIONE PAGAMENTO
                                  //sb.Append("[CCI];");//CODICE CENTRO IMPUTAZIONE
                sb.Append("[NR];");//NUMERO REGISTRAZIONE
                sb.Append("[DR];");//DATA REGISTRAZIONE
                sb.Append("[TD];");//TIPO DOCUMENTO
                sb.Append("[TRI];");//TIPO REGISTRO IVA
                sb.Append("0;");//FILLER
                sb.Append("[CFE];");//CLI FOR ESTERNO
                sb.Append("[CCP];");//CODICE CONDIZIONE PAGAMENTO
                sb.Append("[CCI];");//CODICE CENTRO IMPUTAZIONE

                sb.Append(";");//CENTRO IMPUTAZIONE
                sb.Append("40;");//TIPO RIGA - CON VALORIZZAZIONE
                sb.Append("[CCR];");// CODICE ARTICOLO
                sb.Append(Qta.ToString() + ";");//QTA

                sb.Append(Imponibile.ToString() + ";");//PREZZO
                sb.Append("0;");//SCONTO 1
                sb.Append(";");// CODICE CLIENTE / FORNITORE ESTERNO
                sb.Append(PercIva.ToString() + ";");//CODICE IVA
                
                sb.Append((Qta * Imponibile).ToString() + ";");//IMPORTO IN VALUTA

                sb.Append(";");//IMPONIBILE IN VALUTA
                sb.Append(";");//CODICE IVA
                sb.Append(";");//IMPORTO IVA IN VALUTA DELLA RIGA
                sb.Append(";");//CAUSALE CONTABILE
                sb.Append(Descrizione);//DESCRIZIONE ESTESA


                return sb.ToString();
            }
        }
    }
}
