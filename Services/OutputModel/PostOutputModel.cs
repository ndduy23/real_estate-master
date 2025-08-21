using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.OutputModel
{
    public class PostOutputModel : IOutput
    {
        public IEnumerable<Post> lstData { get; set; }
        public bool IsReload {get; set;}
        public int TotalRows {get; set;}
    }
}
