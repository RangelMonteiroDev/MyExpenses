using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyExpenses.Application.Comon.GenericResponses
{
    public abstract class ResponseCreateBase
    {
        public int HttpStatusCode { get; set; }
        public DtoBase Data { get; set; }
        public string Message { get; set; }

        protected ResponseCreateBase(DtoBase data)
        {
            
        }
    }
}
