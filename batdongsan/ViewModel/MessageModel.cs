using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.ViewModel
{
    public static class CodeMessage
    {
        public const string Error = "error";
        public const string Success = "success";
        public const string Warn = "warn";
    }
    public class MessageModel
    {
        public string Code { get; set; }
        public string Message { get; set; }
    }
}
