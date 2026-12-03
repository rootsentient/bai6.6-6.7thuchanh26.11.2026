using PowerGrid.DTO;
using PowerGrid.DAL;
namespace PowerGrid.BUS;
public sealed class GridService
{
    private readonly GridRepository repo=new();
    public bool UsesSql=>repo.UsesSql;
    public List<Substation> GetStations()=>repo.GetStations();
    public List<GridReading> LoadRecent()=>repo.LoadRecent();
    public async Task MonitorAsync(Substation station,Action<GridReading> receive,CancellationToken token)
    {
        // Hàm này chạy trên Task.Run từ GUI; không tham chiếu bất kỳ Control nào.
        while(true)
        {
            await Task.Delay(TimeSpan.FromSeconds(2),token).ConfigureAwait(false);
            var reading=new GridReading(station.StationId,station.Name,DateTime.Now,Math.Round(108+Random.Shared.NextDouble()*7,2),Random.Shared.Next(50,99));
            await repo.SaveLogAsync(reading,token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            receive(reading);
        }
    }
}
