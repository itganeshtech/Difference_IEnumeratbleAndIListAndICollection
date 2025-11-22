using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace TestwebDel.Models
{
    public class ToDo
    {
        [Key]
        public int Id { get; set; }
        public string? Item { get; set; }
    }
}
