using DataAccessLayer.Abstract;
using DataAccessLayer.Context;
using DataAccessLayer.Repositories;
using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.EntityFramework
{
    public class EfStoreDal : GenericRepository<Store>, IStoreDal
    {
        //GenericRepositorydeki Crud işlemleri miras aldı yapabiliyoruz direkt.
        //Ancak Store için özel isteklerimiz varsa onları burada yazabiliriz.

        //Store için GenericRepositorydeki methodlar kullanılabilir 
        //ve aynı zamanda Store'a özel methodlar IStoreDal da oluşturuldu,
        //oradan implement edip içeriği burada doldurulur.

        // GenericRepository'deki CRUD işlemlerini miras aldık ve direkt kullanabiliriz.

        // Store için özel işlemler gerekiyorsa burada yazabiliriz.

        // Store için GenericRepository'deki metotlar kullanılabilir
        // ve Store'a özel metotlar IStoreDal'da tanımlanır,
        // burada implement edilerek içeriği doldurulur.

        StoreContext context = new StoreContext();

        public int GetStoreCommentCount(int storeId)
        {
             
            
            int count=context.Comments.Count(c=>c.Product.StoreId== storeId);
            // c.Product.StoreId == storeId  -> yorumun bağlı olduğu ürünün mağazası bu mağaza mı diye kontrol eder.
            // Count(...) -> şartı sağlayan kaç yorum varsa hepsini sayar ve toplam yorum adedini döndürür.

            /*int count= context.Products.Where(x=>x.StoreId == storeId)
                .SelectMany(p=>p.Comments).Count();*/ //Burasıda farklı bir yol.
            return count;
        }

        public int GetTotalRating(int storeId)
        {
            int total = context.Comments.Where(x => x.Product.StoreId == storeId).Sum(y => y.CommentRating);
            return total;
        }
    }
}
