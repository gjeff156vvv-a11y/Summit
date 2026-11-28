namespace Summit
{
    public class Target
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public double TargetValue { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsCompleted { get; set; }
        
        // Вся история лежит прямо внутри цели
        public List<ProgressEntry> Entries { get; set; } = new();

        // Вычисляемые свойства (не сохраняются в файл, считаются сами)
        public double CurrentValue => Entries.Sum(e => e.Value);
        public double ProgressPercent => TargetValue > 0 
            ? Math.Min(100.0, (CurrentValue / TargetValue) * 100.0) 
            : 0;
    }

    public class ProgressEntry
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime Date { get; set; } = DateTime.Now;
        public double Value { get; set; }
        public string? Note { get; set; }
    }
}
