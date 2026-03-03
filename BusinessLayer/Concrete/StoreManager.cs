using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class StoreManager : IGenericService<Store>,IStoreService
    {
        private IStoreDal _storeDal;

        public StoreManager(IStoreDal storeDal)
        {
            _storeDal = storeDal;
        }

        private ICommentDal _commentDal;

        public StoreManager(ICommentDal commentDal)
        {
            _commentDal = commentDal;
        }

        private IProductDal _productDal;

        public StoreManager(IProductDal productDal)
        {
            _productDal = productDal;
        }

        public List<Store> TGetAll()
        {
            return _storeDal.GetAll();
        }

        public Store TGetById(int id)
        {
            return _storeDal.GetById(id);
        }

        public void TUpdate(Store entity)
        {
            throw new NotImplementedException();
        }

        public void TDelete(Store entity)
        {
            throw new NotImplementedException();
        }

        public void TInsert(Store entity)
        {
            throw new NotImplementedException();
        }

        public int TGetStoreCommentCount(int storeId)
        {
            return _storeDal.GetStoreCommentCount(storeId);
        }

        public int TGetTotalRating(int storeId)
        {
            return _storeDal.GetTotalRating(storeId);
        }

        public double GetStoreRating(int storeId)
        {
            double storeRating=(double)TGetTotalRating(storeId)/TGetStoreCommentCount(storeId);
            return storeRating;
        }
    }
}
