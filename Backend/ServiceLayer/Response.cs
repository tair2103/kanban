using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Runtime.CompilerServices;
using System.Data.SQLite;
[assembly: InternalsVisibleTo("BackendTests")]

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class Response
    {
        public string? ErrorMessage { get; set; }

        public object? ReturnValue { get; set; }

        public Response(string errorMsg)
        {
            this.ErrorMessage = errorMsg;
        }

        public Response(object retVal) 
        {
            this.ReturnValue = retVal;
            
        }

        public Response(){}

        public string ToJson()
        {
            return JsonSerializer.Serialize(this);
        }

        public static Response FromJson(string json)
        {

            return JsonSerializer.Deserialize<Response>(json);
        }
    }
}

