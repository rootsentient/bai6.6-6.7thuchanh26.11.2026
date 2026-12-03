using Atm.DTO;
using Microsoft.Data.SqlClient;
using System.Text.Json;
namespace Atm.DAL;
public sealed class StationRepository
{
    private readonly string? connection = Environment.GetEnvironmentVariable("ATM_DB_CONNECTION");
    private readonly string file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Bai66_ATM", "stations.json");
    public bool UsesSql => !string.IsNullOrWhiteSpace(connection);
    public List<AtmStation> Load()
    {
        if (!UsesSql)
        {
            if (File.Exists(file)) return JsonSerializer.Deserialize<List<AtmStation>>(File.ReadAllText(file)) ?? new();
            var seed = new List<AtmStation> { new() { StationId="ATM001", Address="Cầu Giấy, Hà Nội", CashBalance=450000000 }, new() { StationId="ATM002", Address="Hà Đông, Hà Nội", CashBalance=120000000, Status="Bảo trì" }, new() { StationId="ATM003", Address="Đống Đa, Hà Nội", CashBalance=320000000 } };
            Save(seed); return seed;
        }
        using var c = new SqlConnection(connection); c.Open();
        using var cmd = new SqlCommand("SELECT StationId, Address, CashBalance, Status, ImagePath FROM dbo.AtmStations ORDER BY StationId", c);
        using var r = cmd.ExecuteReader(); var list = new List<AtmStation>();
        while (r.Read()) list.Add(new() { StationId=r.GetString(0), Address=r.GetString(1), CashBalance=r.GetDecimal(2), Status=r.GetString(3), ImagePath=r.GetString(4) });
        return list;
    }
    public void Save(List<AtmStation> items)
    {
        if (!UsesSql)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file+".tmp", JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented=true })); File.Move(file+".tmp", file, true); return;
        }
        // Bài thực hành một người dùng: ghi lại danh sách trong một transaction.
        using var c = new SqlConnection(connection); c.Open(); using var tx = c.BeginTransaction();
        using (var clear = new SqlCommand("DELETE FROM dbo.AtmStations", c, tx)) clear.ExecuteNonQuery();
        foreach (var x in items)
        {
            using var cmd = new SqlCommand("INSERT INTO dbo.AtmStations VALUES (@id,@address,@cash,@status,@image)", c, tx);
            cmd.Parameters.AddWithValue("@id",x.StationId); cmd.Parameters.AddWithValue("@address",x.Address); cmd.Parameters.AddWithValue("@cash",x.CashBalance); cmd.Parameters.AddWithValue("@status",x.Status); cmd.Parameters.AddWithValue("@image",x.ImagePath); cmd.ExecuteNonQuery();
        }
        tx.Commit();
    }
}
