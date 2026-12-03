using PowerGrid.DTO;
using Microsoft.Data.SqlClient;
using System.Text.Json;
namespace PowerGrid.DAL;
public sealed class GridRepository
{
    private readonly string? connection=Environment.GetEnvironmentVariable("GRID_DB_CONNECTION");
    private readonly string file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Bai67_SCADA","overload.jsonl");
    public bool UsesSql=>!string.IsNullOrWhiteSpace(connection);
    public List<Substation> GetStations()
    {
        if(!UsesSql) return new() { new("HD110","Trạm 110kV Hà Đông"),new("CH220","Trạm 220kV Chèm") };
        using var c=new SqlConnection(connection); c.Open(); using var cmd=new SqlCommand("SELECT StationId, Name FROM dbo.Substations ORDER BY Name",c); using var r=cmd.ExecuteReader();
        var items=new List<Substation>(); while(r.Read()) items.Add(new(r.GetString(0),r.GetString(1))); return items;
    }
    public async Task SaveLogAsync(GridReading reading,CancellationToken token)
    {
        if(!reading.IsOverloaded) return;
        if(!UsesSql)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            await File.AppendAllTextAsync(file,JsonSerializer.Serialize(reading)+Environment.NewLine,token).ConfigureAwait(false); return;
        }
        using var c=new SqlConnection(connection); await c.OpenAsync(token).ConfigureAwait(false);
        using var cmd=new SqlCommand("INSERT INTO dbo.GridLogs(StationId, RecordedAt, Voltage, LoadPercent) VALUES(@id,@time,@voltage,@load)",c);
        cmd.Parameters.AddWithValue("@id",reading.StationId); cmd.Parameters.AddWithValue("@time",reading.Time); cmd.Parameters.AddWithValue("@voltage",reading.Voltage); cmd.Parameters.AddWithValue("@load",reading.LoadPercent);
        await cmd.ExecuteNonQueryAsync(token).ConfigureAwait(false);
    }
    public List<GridReading> LoadRecent()
    {
        if(!UsesSql)
        {
            if(!File.Exists(file)) return new();
            return File.ReadLines(file).Where(x=>!string.IsNullOrWhiteSpace(x)).TakeLast(200).Select(x=>JsonSerializer.Deserialize<GridReading>(x)).OfType<GridReading>().Reverse().ToList();
        }
        using var c=new SqlConnection(connection); c.Open();
        using var cmd=new SqlCommand("SELECT TOP (200) l.StationId,s.Name,l.RecordedAt,l.Voltage,l.LoadPercent FROM dbo.GridLogs l JOIN dbo.Substations s ON l.StationId=s.StationId ORDER BY l.LogId DESC",c);
        using var r=cmd.ExecuteReader(); var items=new List<GridReading>(); while(r.Read()) items.Add(new(r.GetString(0),r.GetString(1),r.GetDateTime(2),r.GetDouble(3),r.GetInt32(4))); return items;
    }
}
