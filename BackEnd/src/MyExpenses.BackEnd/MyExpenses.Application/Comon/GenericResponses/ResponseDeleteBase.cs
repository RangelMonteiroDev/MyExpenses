using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyExpenses.Application.Comon.GenericResponses
{
    public abstract class ResponseDeleteBase
    {
        public int HttpStatusCode { get; set; }
        public string Message { get; set; }

        protected ResponseDeleteBase(bool deletes)
        {

        }
    }
}
