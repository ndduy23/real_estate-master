using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.OutputModel
{
    public class UserOutputModel : IOutput
    {
        public IEnumerable<User> lstData { get; set; }
        public bool IsReload {get;set;}
        public int TotalRows {get;set;}

    }
}
