using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.OutputModel
{
    public class NewsOutputModel : IOutput
    {
        public IEnumerable<News> lstData { get; set; }
        public bool IsReload { get; set; }
        public int TotalRows { get; set; }
    }
}
