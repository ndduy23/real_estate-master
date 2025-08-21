using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.ViewModel
{
    public class ViewDetailNews
    {
        public int NewsId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Metadata { get; set; }
        public string Body { get; set; }
        public DateTime UploadTime { get; set; }
        public string Status { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public List<string> Hashtag { get; set; }
    }
}
