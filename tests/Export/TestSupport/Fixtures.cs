using ArturRios.Data.Export.Attributes;

namespace ArturRios.Data.Tests.Export.TestSupport;

/// <summary>Simple record with value equality, for round-trip content assertions.</summary>
public record Widget
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

/// <summary>One member of each kind whose MessagePack encoding the exporter's default options must keep stable.</summary>
public class MessagePackFormatRow
{
    public int Id { get; set; } = -42;
    public long Long { get; set; } = 1L << 40;
    public string Name { get; set; } = "héllo";
    public string? Missing { get; set; }
    public decimal Price { get; set; } = 1234.5678m;
    public double Ratio { get; set; } = 3.25;
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; } = new(2026, 12, 7, 13, 46, 5, DateTimeKind.Utc);
    public DateTimeOffset UpdatedAt { get; set; } = new(2026, 12, 7, 13, 46, 5, TimeSpan.FromHours(-3));
    public DateOnly Day { get; set; } = new(2026, 12, 7);
    public TimeSpan Duration { get; set; } = TimeSpan.FromMinutes(90);
    public Guid Key { get; set; } = Guid.Parse("0f8fad5b-d9cb-469f-a165-70867728950e");
    public DayOfWeek Weekday { get; set; } = DayOfWeek.Monday;
    public int? Quantity { get; set; } = 7;
    public byte[] Payload { get; set; } = [1, 2, 3];
    public List<string> Tags { get; set; } = ["a", "b"];
    public Dictionary<string, int> Counts { get; set; } = new() { ["x"] = 1 };
    public Widget Widget { get; set; } = new() { Id = 1, Name = "a", Price = 2.5m };
}

/// <summary>Drives column-mapping behavior (ignore, rename, reorder).</summary>
public class AttributedRow
{
    [ExportColumn(Order = 0, Name = "Identifier")] public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    [ExportIgnore] public string Internal { get; set; } = string.Empty;
}
