using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Application.Comon;
using MyExpenses.Application.Comon.GenericResponses;

namespace MyExpenses.Application.CQRS.Responses
{
    public class ResponseList : ResponseListBase
    {
        public ResponseList(List<DtoBase> data) : base(data)
        {
            if (data.Count() != 0)
            {
                HttpStatusCode = 200;
                Data = data;
                Debug.WriteLine(data);
            }
            else
            {
                HttpStatusCode = 404;
            }
        }
    }
}
