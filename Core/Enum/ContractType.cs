using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Core.Enum
{
    public enum ContractType
    {
        [Description("Khác")]
        Other = 0,
        [Description("Sổ đỏ")]
        HouseOwnershipCertificateRed = 1,
        [Description("Sổ Hồng")]
        HouseOwnershipCertificatePink = 2,
        [Description("Hợp đồng")]
        Contract = 3,
        [Description("Giấy tờ hợp lệ")]
        HouseOwnershipCertificateInvalid = 4,
    }
}
