using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface IStoreService:IGenericService<Store>
    {
        

        //Bizim projemizde mağazanın bütün yorumlarına bakılıp
        //Genel bir mağaza puanı ortaya çıkaracağız.
        int TGetStoreCommentCount(int storeId);
        int TGetTotalRating(int storeId);

        //Yalnızca store için genel puanı hesaplayacak.
        double GetStoreRating(int storeId);

    }
}
