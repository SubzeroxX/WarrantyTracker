using System;
using System.Collections.Generic;
using System.Text;

namespace WarrantyTracker.Services
{
    public class ImageService : BaseService<Models.Image>
    {
        public ImageService(IDatabaseExecutor databaseExecutor) : base(databaseExecutor)
        {
        }
    }
}
