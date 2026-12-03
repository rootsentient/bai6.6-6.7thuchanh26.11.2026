namespace Atm.DTO;
public sealed class AtmStation
{
    public string StationId { get; set; } = "";
    public string Address { get; set; } = "";
    public decimal CashBalance { get; set; }
    public string Status { get; set; } = "Hoạt động";
    public string ImagePath { get; set; } = "";
}
public sealed record ReconciliationResult(int Total, int Matched, int Mismatched, decimal Amount);
