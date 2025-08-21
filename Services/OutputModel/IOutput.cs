using System;
using System.Collections.Generic;
using System.Text;

namespace Services.OutputModel
{
    public interface IOutput
    {
        public bool IsReload { get; set;}
        public int TotalRows { get; set;}
    }
}
