using System;

namespace Repository.Anagrafiche
{
    /// <summary>
    /// Sollevata quando si tenta di inserire un Nominativo con EMAIL1 già presente in archivio.
    /// </summary>
    [Serializable]
    public class NominativoDuplicatoException : Exception
    {
        public int IdEsistente { get; }
        public string CognomeEsistente { get; }
        public string NomeEsistente { get; }
        public string EmailDuplicata { get; }

        public NominativoDuplicatoException(int idEsistente, string cognome, string nome, string email)
            : base(string.Format("L'email '{0}' è già utilizzata da {1} {2} (id={3}).",
                                 email, cognome, nome, idEsistente))
        {
            IdEsistente = idEsistente;
            CognomeEsistente = cognome ?? "";
            NomeEsistente = nome ?? "";
            EmailDuplicata = email ?? "";
        }
    }
}
