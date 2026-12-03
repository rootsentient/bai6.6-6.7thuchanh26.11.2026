namespace PowerGrid.DTO;
public sealed record Substation(string StationId, string Name)
{
    public override string ToString()=>Name;
}
public sealed record GridReading(string StationId, string StationName, DateTime Time, double Voltage, int LoadPercent)
{
    public bool IsOverloaded => LoadPercent > 85;
    public string Status => IsOverloaded ? "Quá tải" : "Ổn định";
}
