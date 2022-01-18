using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using FastMember;

namespace Crud
{
    public class PropertyField
    {
        public string PropertyName { get; set; }
        public Type PropertyType { get; set; }
    }


    public static class Estensioni
    {

        static Dictionary<Type, List<PropertyField>> proxyClassi = new Dictionary<Type, List<PropertyField>>();

        private static List<PropertyField> DataRowToClassDefinitions<T>(this DataRow r) where T : class, new()
        {
            if (proxyClassi.ContainsKey(typeof(T)))
            {
                return proxyClassi[typeof(T)];
            }
            else
            {
                List<string> campi = new List<string>();
                foreach (DataColumn item in r.Table.Columns)
                {
                    campi.Add(item.ColumnName.ToLower());
                }
                List<PropertyField> proprieta = new List<PropertyField>();
                T obj = new T();

                foreach (var prop in obj.GetType().GetProperties())
                {
                    proprieta.Add(new PropertyField() { PropertyName = prop.Name, PropertyType = prop.PropertyType });
                }
                // ora crea una voce dell'array proxy er contenere i nomi delle proprieta che sono contenuti nella tabella
                proprieta.RemoveAll(x => !campi.Contains(x.PropertyName.ToLower()));
                proxyClassi.Add(typeof(T), proprieta);

                return proprieta;

            }
        }

        public static DataTable ListToDataTable<T>(this IList<T> data)
        {

            DataTable table = new DataTable();
            using (var reader = ObjectReader.Create(data))
            {
                table.Load(reader);
            }

            return table;



            //PropertyDescriptorCollection props =
            //    TypeDescriptor.GetProperties(typeof(T));
            //DataTable table = new DataTable();
            //for (int i = 0; i < props.Count; i++)
            //{
            //    PropertyDescriptor prop = props[i];
            //    table.Columns.Add(prop.Name, prop.PropertyType);
            //}
            //object[] values = new object[props.Count];
            //foreach (T item in data)
            //{
            //    for (int i = 0; i < values.Length; i++)
            //    {
            //        values[i] = props[i].GetValue(item);
            //    }
            //    table.Rows.Add(values);
            //}
            //return table;
        }
        public static List<T> DataTableToList<T>(this DataTable table) where T : class, new()
        {
            try
            {
                List<T> list = new List<T>();
                foreach (var row in table.AsEnumerable())
                {
                    list.Add(row.TransformToClass<T>());
                }
                return list;
            }
            catch
            {
                return null;
            }
        }
        public static T TransformToClass<T>(this DataRow row) where T : class, new()
        {
            try
            {
                T obj = new T();
                var wrapped = ObjectAccessor.Create(obj);
                foreach (var p in row.DataRowToClassDefinitions<T>())
                {
                    try
                    {
                        if (row[p.PropertyName] != DBNull.Value)
                        {
                            if (p.PropertyType.Name == "Nullable`1")
                                wrapped[p.PropertyName] = row[p.PropertyName];
                            else
                            {
                                if (p.PropertyType.Name == "Color")
                                    wrapped[p.PropertyName] = Color.FromArgb((int)Convert.ChangeType(row[p.PropertyName], typeof(Int32)));
                                else
                                    wrapped[p.PropertyName] = Convert.ChangeType(row[p.PropertyName], p.PropertyType); 
                            }
                        }
                    }
                    catch (Exception exc)
                    {
                        System.Windows.Forms.MessageBox.Show(exc.Message);
                        continue;
                    }
                }
                return obj;
            }
            catch
            {
                return null;
            }
        }
        public static T CloneToClass<T>(this object row) where T : class, new()
        {
            try
            {
                T obj = new T();
                var wrappedDest = ObjectAccessor.Create(obj);
                var wrappedOrg = ObjectAccessor.Create(row);
                foreach (var p in row.GetType().GetProperties())
                {
                    try
                    {
                        if (row.GetType().GetProperty(p.Name).CanWrite)
                            wrappedDest[p.Name] = wrappedOrg[p.Name];// row.GetType().GetProperty(p.Name).GetValue(row);
                    }
                    catch (Exception exc)
                    {
                        System.Windows.Forms.MessageBox.Show(exc.Message);
                        continue;
                    }
                }
                return obj;
            }
            catch
            {
                return null;
            }
        }
        public static decimal ToDecimal(this string o)
        {
            string tmp = "";
            tmp = o.Replace('.', '§');
            tmp = tmp.Replace(',', '§');

            tmp = tmp.TrimEnd('§');
            tmp = tmp.TrimStart('§');


            var parti = tmp.Split('§');





            int decimali = 0;

            string composto = "";

            if (parti.Length == 1)
            {
                composto = parti[0];
                decimali = 0;
            }
            if (parti.Length == 2)
            {
                composto = parti[0] + parti[1];
                decimali = parti[1].Length;
            }
            if (parti.Length > 2)
            {
                for (int i = 0; i < parti.Length - 1; i++)
                {
                    composto += parti[i];
                }
                composto += parti[parti.Length - 1];
                decimali = parti[parti.Length - 1].Length;
            }
            try
            {
                decimal result = 0;
                int parteIntera = int.Parse(composto);
                double potenza = Math.Pow(10, decimali);
                result = (decimal)parteIntera / (decimal)potenza;
                return result;
            }
            catch (Exception)
            {
                return 0;
            }

        }

        public static bool IsNumeric(this Type dataType)
        {
            if (dataType == null)
                throw new ArgumentNullException("dataType");

            return (dataType == typeof(int)
                    || dataType == typeof(double)
                    || dataType == typeof(long)
                    || dataType == typeof(short)
                    || dataType == typeof(float)
                    || dataType == typeof(Int16)
                    || dataType == typeof(Int32)
                    || dataType == typeof(Int64)
                    || dataType == typeof(uint)
                    || dataType == typeof(UInt16)
                    || dataType == typeof(UInt32)
                    || dataType == typeof(UInt64)
                    || dataType == typeof(sbyte)
                    || dataType == typeof(Single)
                   );
        }

        public static T ValoreCampo<T>(this object o)
        {
            if (o == null || o == System.DBNull.Value)
            {
                if (typeof(T) == typeof(DateTime))
                {
                    o = DateTime.MinValue;
                    return (T)o;
                }

                if (typeof(T) == typeof(string))
                {
                    o = "";
                    return (T)o;
                }

                if (typeof(T).IsNumeric())
                {
                    o = 0;
                    return (T)o;
                }
                return (T)o;
            }
            else
            {
                return (T)Convert.ChangeType(o, typeof(T));
            }
        }

    }
}
