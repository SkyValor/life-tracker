namespace LifeTracker.Models
{
    using System.ComponentModel.DataAnnotations;

    public class Category
    {
        public int ID { get; set; }
        [MaxLength(36)] public string Name { get; set; } = string.Empty;
        [MaxLength(11)] public string Color { get; set; } = string.Empty;
    }
}
