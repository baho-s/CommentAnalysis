using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public interface IProductService:IGenericService<Product>
    {
        //Burada UI katmanından hangi methodları çağırıcaz neleri istiyoruz.
        //O methodların imzalarını yazıcaz.
        //Bizim projemizde Product'ların hepsini alıcaz 
        //Ve o ürünlerin id sinden ney olduğunu bulup yorumlarına ulaşıcaz.
        //Oyüzden method imzaları şu şekilde.

        //ŞİMDİ BURADAKİ KODLARI IGenericService de yazıp diğer interfacelere oradan çektik daha kolay oldu.
    }
}
