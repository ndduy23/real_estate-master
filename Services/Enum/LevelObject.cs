using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Services.Enum
{
    public enum LevelObject
    {
        [Description("Tỉnh / Thành phố")]
        Province = 1,
        [Description("Quận / Huyện")]
        District = 2,
        [Description("Phường / Xã")]
        Town = 3
    }
}
