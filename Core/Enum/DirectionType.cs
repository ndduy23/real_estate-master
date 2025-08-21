using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Core.Enum
{
    public enum DirectionType
    {
        [Description("Hướng Bắc")]
        North = 1,
        [Description("Hướng Nam")]
        South = 2,
        [Description("Hướng Tây")]
        West = 3,
        [Description("Hướng Đông")]
        East = 4,
        [Description("Hướng Đông Bắc")]
        EastNorth = 5,
        [Description("Hướng Đông Nam")]
        EastSouth = 6,
        [Description("Hướng Tây Bắc")]
        WestNorth = 7,
        [Description("Hướng Tây Nam")]
        WestSout = 8
    }
}
