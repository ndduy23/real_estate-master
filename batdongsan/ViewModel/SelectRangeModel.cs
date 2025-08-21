using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.ViewModel
{
    public class SelectRangeModel
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public Dictionary<string, string> Option { get; set; }
        public int Max { get; set; } = 30000;
        public int Min { get; set; } = 0;
        public int From { get; set; } = 0;
        public int To { get; set; } = 0;
        public int Step { get; set; } = 100;
        public int Type { get; set; } = 0;
    }
}
