using Repository.Anagrafiche;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Repository.Incassi;
using Repository.Mappa;
using Repository.Listini;
using Repository.Occupazione;
using Repository.Pacchetti;

namespace Repository
{
    public static class EstensioniDataTable
    {
        public static List<T> TransformToList<T>(this DataTable valore)
        {
            try
            {
                List<T> lista = new List<T>();
                foreach (DataRow item in valore.Rows)
                {
                    lista.Add(item.TransformToClass_V1<T>());
                }
                return lista;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
