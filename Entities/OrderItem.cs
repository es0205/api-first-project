using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Entities
{

    public partial class OrderItem
    {
        public int Id { get; set; }

        public int? OrderId { get; set; }

        public int? Quentity { get; set; }

        public int? ProductId { get; set; }
        [JsonIgnore]
        public virtual Order? Order { get; set; }
        [JsonIgnore]
        public virtual Product? Product { get; set; }
    }
}
