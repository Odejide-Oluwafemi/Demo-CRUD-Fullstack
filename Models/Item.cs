using System.ComponentModel.DataAnnotations;

namespace CodeAFuture.Models
{
    public class Item
    {
        [Key]
        public int ID { get; set; }
        public required String Name { get; set; }
        public double Price {  get; set; }
    public int? SerialNumberId { get; set; }
    public SerialNumber? SerialNumber { get; set; }
    }
}
