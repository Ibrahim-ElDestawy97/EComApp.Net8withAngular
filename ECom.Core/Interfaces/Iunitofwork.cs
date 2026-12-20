using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECom.Core.Interfaces
{
    public interface IunitOfWork
    {
        public ICategoryRepository CategoryRepository { get;}
        public IProductRepository ProductRepository { get;}
        public IPhotoRepository PhotoRepository { get;}
    }
}
