using System;
using Repository.Anagrafiche;
using Repository.Occupazione;
using Repository.Proxy;

namespace Cassa.Servizi
{
    /// <summary>
    /// Facciata orientata ai casi d'uso sopra il DAL della vendita.
    /// Centralizza side-effect (save su DB), validazioni e logging in un punto solo,
    /// così che la UI (EditVendita ecc.) descriva l'intento e non l'implementazione.
    /// </summary>
    public class VenditaService
    {
        private readonly ProxyArchivi _proxy;

        public VenditaService(ProxyArchivi proxy)
        {
            if (proxy == null) throw new ArgumentNullException("proxy");
            _proxy = proxy;
        }

        // ---------------------------------------------------------------------
        // CAUZIONE
        // ---------------------------------------------------------------------

        /// <summary>
        /// Registra una nuova cauzione sulla vendita. Fallisce se ne esiste già una attiva.
        /// In caso di successo aggiorna i campi di v e fa Save su DB.
        /// </summary>
        public bool RegistraCauzione(Vendita v, decimal importo, Operatore operatore, out string errore)
        {
            errore = null;
            if (v == null) { errore = "Vendita nulla."; return false; }
            if (v.ID == 0) { errore = "Salvare la vendita prima di registrare una cauzione."; return false; }
            if (importo <= 0) { errore = "Importo cauzione non valido."; return false; }
            if (v.HaCauzioneAttiva) { errore = "Esiste già una cauzione attiva su questa vendita. Effettuare prima il reso."; return false; }

            try
            {
                v.ImportoCauzione = importo;
                v.DataOraCauzione = DateTime.Now;
                v.OperatoreCauzione = operatore ?? new Operatore { ID = 0 };
                v.DataOraResoCauzione = new DateTime(1899, 12, 31);
                v.OperatoreResoCauzione = new Operatore { ID = 0 };

                _proxy.RepositoryAttivo.RepoOccupazione.Save(v);
                return true;
            }
            catch (Exception ex)
            {
                LogErrore.Salva(ex, "VenditaService.RegistraCauzione idVendita=" + v.ID + " importo=" + importo);
                errore = "Errore salvataggio cauzione: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Marca la cauzione come resa (mantiene importo/operatore originali per audit).
        /// </summary>
        public bool ResoCauzione(Vendita v, Operatore operatore, out string errore)
        {
            errore = null;
            if (v == null) { errore = "Vendita nulla."; return false; }
            if (!v.HaCauzioneAttiva) { errore = "Nessuna cauzione attiva da rendere."; return false; }

            try
            {
                v.DataOraResoCauzione = DateTime.Now;
                v.OperatoreResoCauzione = operatore ?? new Operatore { ID = 0 };

                _proxy.RepositoryAttivo.RepoOccupazione.Save(v);
                return true;
            }
            catch (Exception ex)
            {
                LogErrore.Salva(ex, "VenditaService.ResoCauzione idVendita=" + v.ID);
                errore = "Errore salvataggio reso cauzione: " + ex.Message;
                return false;
            }
        }

        // ---------------------------------------------------------------------
        // CONVENZIONE
        // ---------------------------------------------------------------------

        /// <summary>
        /// Associa una convenzione alla vendita e salva.
        /// </summary>
        public bool AssociaConvenzione(Vendita v, Convenzione convenzione, out string errore)
        {
            errore = null;
            if (v == null) { errore = "Vendita nulla."; return false; }
            if (convenzione == null) { errore = "Convenzione nulla."; return false; }

            try
            {
                v.ConvenzioneOperatoreTuristico = convenzione;
                _proxy.RepositoryAttivo.RepoOccupazione.Save(v);
                return true;
            }
            catch (Exception ex)
            {
                LogErrore.Salva(ex, "VenditaService.AssociaConvenzione idVendita=" + v.ID + " idConvenzione=" + convenzione.ID);
                errore = "Errore salvataggio convenzione: " + ex.Message;
                return false;
            }
        }
    }
}
