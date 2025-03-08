using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestServer_Form.Entities
{
    public class MessageResEntity
    {
        [JsonProperty("Code")]
        public int Code { get; set; }
    }
}
