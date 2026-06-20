/* ============================================================================
   Estensione dbo.CALENDARIO fino al 31/12/2026
   ----------------------------------------------------------------------------
   Database target : SUNRIVER
   Tabella         : dbo.CALENDARIO (PK clustered su DATA datetime2)
   Motivo          : le stored dbo.SetImportiVenditaDaListino e
                     dbo.GetImportiSingolo fanno
                       JOIN dbo.CALENDARIO C ON C.DATA BETWEEN DV.DAL AND DV.AL
                     Se CALENDARIO non copre la data della vendita,
                     IMPORTODALISTINO resta NULL e l'IMPORTO finale viene a 0.
                     A maggio 2026 il calendario era fermo al 30/12/2025.
   Idempotente     : si. Inserisce solo le date mancanti tra MAX(DATA)+1 e
                     @DataFine. Rilanciabile senza errori.
   ========================================================================== */

SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @DataFine   DATE = '2026-12-31';
DECLARE @DataInizio DATE;

SELECT @DataInizio = DATEADD(DAY, 1, CONVERT(date, MAX(DATA)))
FROM dbo.CALENDARIO;

IF @DataInizio IS NULL SET @DataInizio = '2015-01-01';

PRINT 'Range richiesto: ' + CONVERT(varchar(10), @DataInizio, 23)
      + ' -> ' + CONVERT(varchar(10), @DataFine, 23);

IF @DataInizio > @DataFine
BEGIN
    PRINT 'Calendario gia coperto fino al ' + CONVERT(varchar(10), @DataFine, 23) + '. Niente da fare.';
    RETURN;
END

DECLARE @PrimaMax date = (SELECT CONVERT(date, MAX(DATA)) FROM dbo.CALENDARIO);

BEGIN TRAN;

;WITH giorni AS
(
    SELECT CONVERT(datetime2, @DataInizio) AS d
    UNION ALL
    SELECT DATEADD(DAY, 1, d) FROM giorni WHERE d < CONVERT(datetime2, @DataFine)
)
INSERT INTO dbo.CALENDARIO (DATA)
SELECT g.d
FROM giorni g
WHERE NOT EXISTS (SELECT 1 FROM dbo.CALENDARIO c WHERE c.DATA = g.d)
OPTION (MAXRECURSION 0);

DECLARE @Inserite int = @@ROWCOUNT;

COMMIT TRAN;

DECLARE @DopoMax date = (SELECT CONVERT(date, MAX(DATA)) FROM dbo.CALENDARIO);

PRINT 'Righe inserite       : ' + CAST(@Inserite AS varchar(10));
PRINT 'MAX(DATA) prima      : ' + ISNULL(CONVERT(varchar(10), @PrimaMax, 23), '(vuoto)');
PRINT 'MAX(DATA) dopo       : ' + CONVERT(varchar(10), @DopoMax, 23);
