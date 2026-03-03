using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IStoreDal:IGenericDal<Store>
    {
        //Store özel metodlar burada yazılır
        //IGenericDal diğer sınıflarında ortak CRUD işlemidir, burada Store özel işlemler uygulanabilir.
        //Etkileşimde olanlara implement edilir.
        int GetStoreCommentCount(int storeId);
        int GetTotalRating(int storeId);
    }
}
