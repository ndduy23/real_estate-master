using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Services.Enum
{
    public enum LocationAdsType
    {
        [Description("Trang chủ")]
        HOMEPAGE = 1,
        
        [Description("Trang tin tức")]
        NEWPAGE = 2,
        [Description("Trang danh mục")]
        CATEGORYPAGE = 3,
        [Description("Trang tin tức chi tiết")]
        AllNEWPAGE = 4,
        [Description("Trang bài viết chi tiết")]
        AllPOSTPAGE = 5,
    }
}
