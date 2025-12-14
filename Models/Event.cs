using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Redox_Code_Test.Models
{
    [Index(nameof(DateTimeUtc), IsUnique = true)]
    [Index(nameof(Name))]
    public class Event
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public DateTime DateTimeUtc { get; set; }
    }
}