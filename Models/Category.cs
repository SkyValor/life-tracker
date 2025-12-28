namespace LifeTracker.Models
{
    using System;

    public class Category
    {
        public Guid ID { get; set; } = Guid.Empty;
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
    }
}
