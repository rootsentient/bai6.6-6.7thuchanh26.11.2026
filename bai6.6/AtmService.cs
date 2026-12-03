using Atm.DTO;
using Atm.DAL;
namespace Atm.BUS;
public sealed class AtmService
{
    private readonly StationRepository repo = new();
    public bool UsesSql => repo.UsesSql;
    public List<AtmStation> Load() => repo.Load();
    public void Save(List<AtmStation> rows)
    {
        if (rows.Any(x => string.IsNullOrWhiteSpace(x.StationId) || x.StationId.Length>30 || string.IsNullOrWhiteSpace(x.Address) || x.Address.Length>250 || x.CashBalance<0 || x.CashBalance>9999999999999999m || x.ImagePath.Length>1000)) throw new ArgumentException("Mã, địa chỉ, tồn quỹ hoặc đường dẫn ảnh không hợp lệ.");
        if (rows.Select(x=>x.StationId).Distinct(StringComparer.OrdinalIgnoreCase).Count()!=rows.Count) throw new ArgumentException("Mã trạm đã tồn tại.");
        repo.Save(rows);
    }
    public async Task<ReconciliationResult> ReconcileAsync(IProgress<int> progress, CancellationToken token)
    {
        return await Task.Run(async () =>
        {
            const int total = 200000; int mismatches=0; decimal amount=0;
            var random = new Random(66);
            for (int batch=1; batch<=20; batch++)
            {
                token.ThrowIfCancellationRequested();
                for (int i=0; i<10000; i++)
                {
                    token.ThrowIfCancellationRequested();
                    decimal atmAmount = random.Next(1,51)*100000m;
                    decimal coreAmount = random.Next(1000)==0 ? atmAmount+100000m : atmAmount;
                    if (atmAmount!=coreAmount) mismatches++;
                    amount += atmAmount;
                }
                await Task.Delay(250,token).ConfigureAwait(false);
                progress.Report(batch*5);
            }
            return new ReconciliationResult(total,total-mismatches,mismatches,amount);
        },token).ConfigureAwait(false);
    }
}
