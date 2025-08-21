using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.ViewModel
{
    public class ViewDetailPost
    {
        public int PostId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public string Price { get; set; }
        public float Area { get; set; }
        public int Rooms { get; set; }
        public int Toilets { get; set; }
        public int Floors { get; set; }

        public Category Category { get; set; }

        //Address
        public string ProvinceName { get; set; }
        public int ProvinceId { get; set; }
        public string DistrictName { get; set; }
        public string DistrictId { get; set; }
        public string WardName { get; set; }
        public string WardId { get; set; }
        public string AddressDetail { get; set; }
        
        public User User { get; set; }
        public List<PostProperty> Properties { get; set; }
        public List<HashtagPost> HashtagPost { get; set; }
        public List<Image> Images { get; set; }

        public DateTime ExpireTime { get; set; }
        public DateTime UploadTime { get; set; }
    }
}
