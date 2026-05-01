-- =============================================================================
-- 2026-05-01: Gestione Cauzione su vendita (registrazione + reso)
-- Aggiunge 5 colonne nullable a Occupazione.Vendite per tracciare:
--   - importo cauzione + data/ora registrazione + operatore
--   - data/ora reso + operatore reso
-- Una sola cauzione per vendita (sovrascritta in caso di nuova registrazione
-- dopo un reso). Lo storico del reso viene mantenuto sui campi RESO*.
-- =============================================================================

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'Occupazione.Vendite')
      AND name = N'IMPORTOCAUZIONE'
)
BEGIN
    ALTER TABLE Occupazione.Vendite ADD
        IMPORTOCAUZIONE         DECIMAL(18,2) NULL,
        DATAORACAUZIONE         DATETIME      NULL,
        IDOPERATORECAUZIONE     INT           NULL,
        DATAORARESOCAUZIONE     DATETIME      NULL,
        IDOPERATORERESOCAUZIONE INT           NULL;
END
GO

-- =============================================================================
-- IMPORTANTE: aggiornare le STORED PROCEDURE che restituiscono le vendite
-- in modo che includano le 5 nuove colonne nella SELECT che alimenta la
-- tabella "Vendite" del DataSet (vedi Cassa\Repository\ManagerArchivi\
-- ClasseOccupazione.cs -> RimappaturaDsSingolaVendita, ds.Tables[1]):
--
--   - Occupazione.GetInfoVendita
--   - Occupazione.GetVenditePerNomeCliente
--   - (eventuali altre SP usate da GetVenditePerControlloContabile, ecc.)
--
-- Esempio di patch nella SELECT delle vendite (allineare ai nomi reali):
--
--   SELECT v.*,
--          v.IMPORTOCAUZIONE,
--          v.DATAORACAUZIONE,
--          v.IDOPERATORECAUZIONE,
--          v.DATAORARESOCAUZIONE,
--          v.IDOPERATORERESOCAUZIONE
--     FROM Occupazione.Vendite v
--    WHERE ...
--
-- Se la SP usa SELECT *, basta ricompilare la SP (sp_refreshsqlmodule) per
-- riallineare la metadata e i nuovi campi saranno restituiti automaticamente.
-- =============================================================================
