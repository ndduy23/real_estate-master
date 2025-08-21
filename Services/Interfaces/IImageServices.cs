using System;
using System.Collections.Generic;
using Core.Models;

namespace Services.Interfaces
{
    public interface IImageServices
    {
        IEnumerable<Image> Create(List<Image> models);
        Image Create(Image model);
        bool Delete(Image model);
    }
}
