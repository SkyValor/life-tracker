namespace LifeTracker.Models
{
    using System.ComponentModel.DataAnnotations;
    using Windows.UI;

    public class Tag
    {
        public int ID { get; set; }
        [MaxLength(36)] public string Name { get; set; } = string.Empty;
        [MaxLength(300)] public string Description { get; set; } = string.Empty;
        public int? CategoryID { get; set; }
        public Color CategoryColor { get; set; }
    }
    
}
