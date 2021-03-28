using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Statistiche
{
    public static class EstensioneOggetto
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
    }
}
