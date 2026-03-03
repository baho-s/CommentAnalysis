using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IGenericDal<T> where T : class
    {
        //IGenericDal<T> bütün sınıfların ortak işlemleri CRUD methodları.
        //Burada Method isimleri yazılır işlemler GenericRepository'de yapılır.
        void Update(T entity);
        void Delete(T entity);
        void Insert(T entity);
        List<T> GetAll();
        T GetById(int id);
    }
}
