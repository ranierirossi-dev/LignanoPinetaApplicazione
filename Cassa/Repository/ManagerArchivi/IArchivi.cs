using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repository.ManagerArchivi
{
    interface IArchivi
    {
        void CreateTable<T>();
        void Save<T>(T record);
        void Save<T>(List<T> lista);
        bool Delete<T>(T record);
        void Delete<T>(List<T> deleteList);
        bool Exists<T>(T record);
        bool Insert<T>(T record);
        bool Update<T>(T record);
    }
}
