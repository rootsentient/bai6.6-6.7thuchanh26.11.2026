using Atm.BUS;
namespace Atm.GUI;
public sealed class frmBankAtmMain : Form
{
    private readonly ToolStripStatusLabel user = new("Giao dịch viên: demo");
    private readonly ToolStripStatusLabel core = new("Core Banking: mô phỏng");
    private readonly ToolStripStatusLabel message = new("Sẵn sàng") { Spring=true, TextAlign=ContentAlignment.MiddleLeft };
    private readonly ToolStripProgressBar progress = new() { Minimum=0, Maximum=100, Width=180, Visible=false };
    private readonly AtmService service = new();
    private string operatorName = "demo";
    public frmBankAtmMain()
    {
        Text="ATM CONTROL CENTER | Bài 6.6"; IsMdiContainer=true; WindowState=FormWindowState.Maximized; MinimumSize=new Size(900,650); Font=new Font("Segoe UI",10);
        var menu=new MenuStrip(); var system=new ToolStripMenuItem("Hệ thống"); var atm=new ToolStripMenuItem("Quản lý ATM"); var windows=new ToolStripMenuItem("Cửa sổ");
        system.DropDownItems.Add("Đăng xuất",null,(_,_)=>Login(true)); system.DropDownItems.Add("Khóa màn hình",null,(_,_)=>Login(false)); system.DropDownItems.Add("Thoát",null,(_,_)=>Close());
        atm.DropDownItems.Add("Danh sách Trạm ATM & Tồn quỹ",null,(_,_)=>OpenChild(()=>new frmAtmStations(service)));
        atm.DropDownItems.Add("Đối soát Giao dịch Cuối ngày",null,(_,_)=>OpenChild(()=>new frmAtmReconciliation(service)));
        windows.DropDownItems.Add("Xếp tầng",null,(_,_)=>LayoutMdi(MdiLayout.Cascade)); windows.DropDownItems.Add("Xếp ngang",null,(_,_)=>LayoutMdi(MdiLayout.TileHorizontal)); windows.DropDownItems.Add("Xếp dọc",null,(_,_)=>LayoutMdi(MdiLayout.TileVertical)); windows.DropDownItems.Add("Đóng tất cả",null,(_,_)=>CloseChildren());
        menu.Items.AddRange(new ToolStripItem[]{system,atm,windows}); MainMenuStrip=menu;
        var strip=new StatusStrip(); strip.Items.AddRange(new ToolStripItem[]{user,core,message,progress});
        Controls.Add(menu); Controls.Add(strip); menu.BringToFront(); strip.BringToFront();
        Shown+=(_,_)=>OpenChild(()=>new frmAtmStations(service));
        FormClosing+=(_,e)=>{ if(MessageBox.Show(this,"Bạn có chắc chắn muốn thoát?","Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) e.Cancel=true; };
    }
    private void OpenChild<T>(Func<T> factory) where T:Form
    {
        foreach(var child in MdiChildren) if(child is T) { if(child.WindowState==FormWindowState.Minimized) child.WindowState=FormWindowState.Normal; child.Activate(); return; }
        var form=factory(); form.MdiParent=this; form.Show();
    }
    private void CloseChildren() { foreach(var child in MdiChildren) child.Close(); }
    public void SetMessage(string text) => message.Text=text;
    public void SetProgress(int value, bool visible) { progress.Visible=visible; progress.Value=Math.Clamp(value,0,100); }
    private void Login(bool logout)
    {
        if(logout) CloseChildren();
        using var dialog=new Form { Text=logout?"Đăng nhập demo":"Màn hình đã khóa", StartPosition=FormStartPosition.CenterParent, ClientSize=new Size(360,220), FormBorderStyle=FormBorderStyle.FixedDialog, ControlBox=false, Font=Font };
        var box=new TextBox { Text=operatorName, Width=310, Enabled=logout }; var pin=new TextBox { Width=310, UseSystemPasswordChar=true }; var ok=Ui.Button("Mở khóa / Đăng nhập",200);
        var panel=new FlowLayoutPanel { Dock=DockStyle.Fill, FlowDirection=FlowDirection.TopDown, Padding=new Padding(15), WrapContents=false }; panel.Controls.AddRange(new Control[]{Ui.Label("Tên giao dịch viên (demo)"),box,Ui.Label("PIN demo: 1234"),pin,ok}); dialog.Controls.Add(panel); dialog.AcceptButton=ok;
        ok.Click+=(_,_)=>{ if(string.IsNullOrWhiteSpace(box.Text)||pin.Text!="1234") { MessageBox.Show(dialog,"Tên hoặc PIN demo không hợp lệ."); return; } operatorName=box.Text.Trim(); dialog.DialogResult=DialogResult.OK; };
        dialog.ShowDialog(this); user.Text="Giao dịch viên: "+operatorName; SetMessage("Đã mở khóa / đăng nhập");
    }
}
