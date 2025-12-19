using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyExpenses.Application.Comon.GenericResponses
{
    public abstract class ResponseListBase
    {
        public int HttpStatusCode { get; set; }
        public List<DtoBase?> Data { get; set; }
        public string Message { get; set; }

        protected ResponseListBase(List<DtoBase> data)
        {

        }
    }
}
