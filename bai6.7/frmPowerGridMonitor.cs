using System.ComponentModel;
using PowerGrid.DTO;
using PowerGrid.BUS;
namespace PowerGrid.GUI;
public sealed class frmPowerGridMonitor : Form
{
    private readonly GridService service=new();
    private readonly ComboBox cboStation=new() { Name="cboStation", DropDownStyle=ComboBoxStyle.DropDownList, Width=265, Margin=new Padding(8) };
    private readonly Button btnStart=Ui.Button("Bắt đầu giám sát SCADA",220), btnStop=Ui.Button("Ngắt kết nối",150);
    private readonly Label lblVoltage=new() { Name="lblVoltage", Text="-- kV", Dock=DockStyle.Fill, TextAlign=ContentAlignment.MiddleCenter, Font=new Font("Segoe UI",30,FontStyle.Bold), ForeColor=Ui.Blue };
    private readonly Label lblLoadPercent=new() { Name="lblLoadPercent", Text="-- %", Dock=DockStyle.Fill, TextAlign=ContentAlignment.MiddleCenter, Font=new Font("Segoe UI",30,FontStyle.Bold) };
    private readonly Label warning=new() { Text="Chưa kết nối", Dock=DockStyle.Fill, TextAlign=ContentAlignment.MiddleCenter, Font=new Font("Segoe UI",19,FontStyle.Bold) };
    private readonly DataGridView dgvGridLogs=new() { Name="dgvGridLogs" };
    private readonly BindingList<GridReading> logs=new();
    private readonly ToolStripStatusLabel connection=new("Chưa kết nối"), lastPacket=new("Gói tin cuối: --:--:--"), cyclesLabel=new("Chu kỳ: 0");
    private CancellationTokenSource? cts;
    private int cycles;
    private bool closePending;
    public frmPowerGridMonitor()
    {
        Text="SCADA | Trung tâm giám sát lưới điện - Bài 6.7"; Size=new Size(1100,730); MinimumSize=new Size(820,580); StartPosition=FormStartPosition.CenterScreen; BackColor=Ui.Surface; Font=new Font("Segoe UI",10);
        btnStop.Enabled=false; btnStart.Enabled=false;
        var actions=new FlowLayoutPanel { Dock=DockStyle.Top, Height=58, Padding=new Padding(8), WrapContents=false };
        actions.Controls.AddRange(new Control[]{Ui.Label("Trạm biến áp:"),cboStation,btnStart,btnStop});
        var dashboard=new TableLayoutPanel { Dock=DockStyle.Top, Height=150, ColumnCount=3, RowCount=1, Padding=new Padding(10) };
        for(int i=0;i<3;i++) dashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100f/3));
        dashboard.Controls.Add(Card("Điện áp hiện tại",lblVoltage),0,0); dashboard.Controls.Add(Card("Mức mang tải",lblLoadPercent),1,0); dashboard.Controls.Add(Card("Cảnh báo (ngưỡng > 85%)",warning),2,0);
        var logPanel=new Panel { Dock=DockStyle.Fill, Padding=new Padding(10) }; var heading=Ui.Label("NHẬT KÝ QUÁ TẢI | 200 sự kiện gần nhất"); heading.Dock=DockStyle.Top; heading.Height=32; heading.Font=new Font("Segoe UI",11,FontStyle.Bold);
        Ui.Grid(dgvGridLogs); Ui.Col(dgvGridLogs,"Time","Thời điểm",105,"dd/MM/yyyy HH:mm:ss"); Ui.Col(dgvGridLogs,"StationName","Trạm biến áp",150); Ui.Col(dgvGridLogs,"Voltage","Điện áp (kV)",75,"N2"); Ui.Col(dgvGridLogs,"LoadPercent","Mức tải (%)",75); Ui.Col(dgvGridLogs,"Status","Trạng thái",80); dgvGridLogs.DataSource=logs;
        logPanel.Controls.Add(dgvGridLogs); logPanel.Controls.Add(heading); var strip=new StatusStrip(); strip.Items.AddRange(new ToolStripItem[]{connection,lastPacket,cyclesLabel});
        Controls.Add(logPanel); Controls.Add(dashboard); Controls.Add(actions); Controls.Add(Ui.Heading("  TRUNG TÂM ĐIỀU ĐỘ LƯỚI ĐIỆN | SCADA DEMO")); Controls.Add(strip);
        btnStart.Click+=async (_,_)=>await StartAsync(); btnStop.Click+=(_,_)=>Stop();
        Shown+=(_,_)=>InitializeData(); FormClosing+=OnClosing;
    }
    private static GroupBox Card(string caption,Control value)
    {
        var card=new GroupBox { Text=caption, Dock=DockStyle.Fill, BackColor=Color.White, Padding=new Padding(10), Margin=new Padding(6) }; card.Controls.Add(value); return card;
    }
    private void InitializeData()
    {
        try { cboStation.DataSource=service.GetStations(); foreach(var log in service.LoadRecent()) logs.Add(log); btnStart.Enabled=cboStation.Items.Count>0; }
        catch(Exception ex) { MessageBox.Show(this,ex.Message,"Lỗi nạp dữ liệu"); }
    }
    private async Task StartAsync()
    {
        if(cts!=null||cboStation.SelectedItem is not Substation station) return;
        using var tokenSource=new CancellationTokenSource(); cts=tokenSource;
        cycles=0; cyclesLabel.Text="Chu kỳ: 0"; lastPacket.Text="Gói tin cuối: --:--:--"; lblVoltage.Text="-- kV"; lblLoadPercent.Text="-- %"; lblLoadPercent.ForeColor=Color.Black; warning.Text="Đang chờ dữ liệu"; warning.ForeColor=Color.DimGray;
        btnStart.Enabled=false; btnStop.Enabled=true; cboStation.Enabled=false; connection.Text="Đang giám sát (mô phỏng)";
        string final="Đã ngắt kết nối";
        try { await Task.Run(()=>service.MonitorAsync(station,r=>Receive(r,tokenSource.Token),tokenSource.Token),tokenSource.Token); }
        catch(OperationCanceledException) { }
        catch(Exception ex) { final="Lỗi giám sát"; if(!closePending) MessageBox.Show(this,ex.Message,"Lỗi"); }
        finally
        {
            cts=null; connection.Text=final; warning.Text=final; warning.ForeColor=Color.DimGray; btnStart.Enabled=true; btnStop.Enabled=false; cboStation.Enabled=true;
            if(closePending) Close();
        }
    }
    // Được gọi từ Thread phụ. Không cập nhật Control trước khi chuyển về UI Thread.
    private void Receive(GridReading reading,CancellationToken token)
    {
        if(token.IsCancellationRequested) return;
        if(this.InvokeRequired)
        {
            this.Invoke(new Action(()=>{ if(!token.IsCancellationRequested) ApplyReading(reading); }));
        }
        else if(!token.IsCancellationRequested) ApplyReading(reading);
    }
    private void ApplyReading(GridReading reading)
    {
        lblVoltage.Text=$"{reading.Voltage:N2} kV"; lblLoadPercent.Text=$"{reading.LoadPercent}%";
        lblLoadPercent.ForeColor=reading.IsOverloaded?Color.Firebrick:Color.ForestGreen;
        warning.Text=reading.IsOverloaded?"CẢNH BÁO QUÁ TẢI":"ỔN ĐỊNH"; warning.ForeColor=lblLoadPercent.ForeColor;
        lastPacket.Text=$"Gói tin cuối: {reading.Time:HH:mm:ss}"; cyclesLabel.Text=$"Chu kỳ: {++cycles}";
        if(reading.IsOverloaded) { logs.Insert(0,reading); if(logs.Count>200) logs.RemoveAt(logs.Count-1); }
    }
    private void Stop() { cts?.Cancel(); btnStop.Enabled=false; connection.Text="Đang ngắt kết nối..."; }
    private void OnClosing(object? sender,FormClosingEventArgs e)
    {
        if(cts==null) return;
        // Không chặn UI bằng Wait/Result; chờ vòng lặp thoát rồi đóng Form.
        e.Cancel=true; closePending=true; Stop();
    }
}
