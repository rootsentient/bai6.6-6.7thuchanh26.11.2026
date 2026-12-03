using Atm.BUS;
namespace Atm.GUI;
public sealed class frmAtmReconciliation : Form
{
    private readonly AtmService service;
    private CancellationTokenSource? cts;
    private readonly Button run=Ui.Button("Chạy đối soát tự động",220), stop=Ui.Button("Dừng đối soát",170);
    private readonly ProgressBar bar=new() { Width=510, Height=25, Maximum=100 };
    private readonly Label percent=Ui.Label("0%"), state=Ui.Label("Sẵn sàng"), result=new() { AutoSize=true, Font=new Font("Segoe UI",12), Padding=new Padding(6) };
    public frmAtmReconciliation(AtmService service)
    {
        this.service=service; Text="Đối soát giao dịch cuối ngày"; Size=new Size(710,420); BackColor=Ui.Surface; Font=new Font("Segoe UI",10); stop.Enabled=false;
        var panel=new FlowLayoutPanel { Dock=DockStyle.Fill, FlowDirection=FlowDirection.TopDown, WrapContents=false, AutoScroll=true, Padding=new Padding(18) };
        var actions=new FlowLayoutPanel { Width=550, Height=48 }; actions.Controls.AddRange(new Control[]{run,stop});
        panel.Controls.AddRange(new Control[]{Ui.Label("Giả lập đối soát 200.000 giao dịch ATM và Core Banking."),actions,bar,percent,state,result}); Controls.Add(panel); Controls.Add(Ui.Heading("  ĐỐI SOÁT CUỐI NGÀY"));
        run.Click+=async (_,_)=>await RunAsync(); stop.Click+=(_,_)=>{ cts?.Cancel(); stop.Enabled=false; state.Text="Đang yêu cầu dừng..."; };
        FormClosing+=(_,_)=>{ cts?.Cancel(); (MdiParent as frmBankAtmMain)?.SetProgress(0,false); };
    }
    private async Task RunAsync()
    {
        if(cts!=null) return;
        using var tokenSource=new CancellationTokenSource(); cts=tokenSource; var parent=MdiParent as frmBankAtmMain;
        run.Enabled=false; stop.Enabled=true; result.Text=""; bar.Value=0; percent.Text="0%"; state.Text="Đang đối soát..."; parent?.SetProgress(0,true); parent?.SetMessage("Đang đối soát giao dịch");
        var report=new Progress<int>(p=>{ if(IsDisposed||Disposing||cts!=tokenSource||tokenSource.IsCancellationRequested) return; bar.Value=p; percent.Text=$"{p}%"; if(parent is { IsDisposed:false }) { parent.SetProgress(p,true); parent.SetMessage($"Đối soát: {p}%"); } });
        try
        {
            var data=await service.ReconcileAsync(report,tokenSource.Token);
            if(IsDisposed||Disposing) return;
            bar.Value=100; percent.Text="100%"; state.Text="Hoàn tất";
            result.Text=$"Tổng giao dịch: {data.Total:N0}\nKhớp: {data.Matched:N0}\nChênh lệch: {data.Mismatched:N0}\nTổng giá trị: {data.Amount:N0} VNĐ";
            if(parent is { IsDisposed:false }) { parent.SetProgress(100,true); parent.SetMessage("Đối soát hoàn tất"); }
        }
        catch(OperationCanceledException) { if(!IsDisposed&&!Disposing) { state.Text="Đã dừng đối soát"; parent?.SetMessage("Đã dừng đối soát"); } }
        catch(Exception ex) { if(!IsDisposed&&!Disposing) { state.Text="Lỗi: "+ex.Message; parent?.SetMessage("Đối soát gặp lỗi"); } }
        finally { cts=null; if(!IsDisposed&&!Disposing) { run.Enabled=true; stop.Enabled=false; if(parent is { IsDisposed:false }) parent.SetProgress(0,false); } }
    }
}
