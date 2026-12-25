using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.Contracts
{

        public class ApiResult
        {
            public bool Success { get; set; }
            public string? Code { get; set; }
            public string? Message { get; set; }

        }

        public class ApiResults<T> : ApiResult
        {
            public T? Data { get; set; }

        }

        public class ApiResultList<T> : ApiResult
        {
            public List<T> Data { get; set;  }

        }
    
}
