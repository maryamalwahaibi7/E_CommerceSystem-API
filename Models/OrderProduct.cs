using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace E_CommerceSystem_API.Models
{
    [PrimaryKey(nameof(O_Id), nameof(P_Id))]
    public class OrderProduct
    {
        [Required]
        [Range(1, int.MaxValue)] 
        public int Quantity { get; set; }

        [ForeignKey("Order")]
        public int O_Id { get; set; }
        [JsonIgnore]
        public virtual Order? Order { get; set; }

        [ForeignKey("Product")]
        public int P_Id { get; set; }
        [JsonIgnore]
        public virtual Product? Product { get; set; }
    }
}
