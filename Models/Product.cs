using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace E_CommerceSystem_API.Models
{
    public class Product
    {
        [Key]
        [JsonIgnore] 
        public int P_Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Stock { get; set; } 

        public decimal? OverallRating { get; set; }

        [JsonIgnore] 
        public virtual ICollection<Review>? Reviews { get; set; }

        [JsonIgnore]
        public virtual ICollection<OrderProduct>? OrderProducts { get; set; }
    }
}
