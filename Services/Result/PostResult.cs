using Core.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Result
{
    public class PostResult
    {
        public PostResult()
        {
            MessageError = new List<string>();
            Code= "success";
        }

        public List<string> MessageError { get; set; }
        public string Code { get; set; }
        public Core.Models.Post Posts { get; set; }
    }
}
