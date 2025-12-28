using System;

namespace LifeTracker.Models
{
    public class Tag
    {
        public Guid ID { get; set; } = Guid.Empty;
        public Guid CategoryID { get; set; } = Guid.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string InternalName { get; set; } = string.Empty;
    }
}
