using System;
using System.Collections.Generic;
using System.Text;

namespace Services.FilterModel
{
    public interface IFilter
    {
        public int PageIndex { get; set;}
        public int PageSize { get; set;}

    }
}
