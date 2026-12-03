using Atm.DTO;
using Atm.BUS;
namespace Atm.GUI;
public sealed class frmAtmStations : Form
{
    private readonly AtmService service;
    private List<AtmStation> rows=new();
    private readonly BindingSource source=new();
    private readonly DataGridView grid=new() { Name="dgvAtmStations" };
    private readonly TextBox id=new() { Width=230 }, address=new() { Width=230 }, cash=new() { Width=230 };
    private readonly ComboBox status=new() { Width=230, DropDownStyle=ComboBoxStyle.DropDownList };
    private readonly PictureBox pic=new() { Width=230, Height=130, SizeMode=PictureBoxSizeMode.Zoom, BackColor=Color.WhiteSmoke };
    private string imagePath="";
    private readonly Label pathLabel=new() { Width=230, Height=38, AutoEllipsis=true };
    private readonly Label summary=new() { Dock=DockStyle.Bottom, Height=32, TextAlign=ContentAlignment.MiddleLeft };
    public frmAtmStations(AtmService service)
    {
        this.service=service; Text="Danh sách trạm ATM và tồn quỹ"; Size=new Size(980,630); MinimumSize=new Size(650,450); BackColor=Ui.Surface; Font=new Font("Segoe UI",10);
        status.Items.AddRange(new object[]{"Hoạt động","Bảo trì","Ngừng hoạt động"}); status.SelectedIndex=0;
        var panel=new FlowLayoutPanel { Dock=DockStyle.Left, Width=270, FlowDirection=FlowDirection.TopDown, WrapContents=false, AutoScroll=true, Padding=new Padding(10) };
        var choose=Ui.Button("Chọn ảnh",230); var add=Ui.Button("Thêm trạm",110); var edit=Ui.Button("Cập nhật",110); var del=Ui.Button("Xóa",110); var clear=Ui.Button("Làm mới",110);
        var buttons=new FlowLayoutPanel { Width=240, Height=90 }; buttons.Controls.AddRange(new Control[]{add,edit,del,clear});
        panel.Controls.AddRange(new Control[]{Ui.Label("Mã trạm"),id,Ui.Label("Địa chỉ đặt máy"),address,Ui.Label("Số tiền tồn quỹ (VNĐ)"),cash,Ui.Label("Trạng thái"),status,pic,choose,pathLabel,buttons});
        Ui.Grid(grid); Ui.Col(grid,"StationId","Mã trạm",65); Ui.Col(grid,"Address","Địa chỉ",150); Ui.Col(grid,"CashBalance","Tồn quỹ (VNĐ)",115,"N0"); Ui.Col(grid,"Status","Trạng thái",90); Ui.Col(grid,"ImagePath","Ảnh hiện trường",100); grid.DataSource=source;
        Controls.Add(grid); Controls.Add(summary); Controls.Add(panel); Controls.Add(Ui.Heading("  DANH MỤC TRẠM ATM"));
        grid.SelectionChanged+=(_,_)=>ShowSelected(); choose.Click+=(_,_)=>ChooseImage(); add.Click+=(_,_)=>Save(false); edit.Click+=(_,_)=>Save(true); del.Click+=(_,_)=>Delete(); clear.Click+=(_,_)=>Clear();
        Shown+=(_,_)=>{ try { rows=service.Load(); RefreshGrid(); } catch(Exception ex) { MessageBox.Show(this,ex.Message,"Không nạp được dữ liệu"); add.Enabled=edit.Enabled=del.Enabled=false; } };
        FormClosed+=(_,_)=>{ pic.Image?.Dispose(); source.Dispose(); };
    }
    private void RefreshGrid(string? selected=null)
    {
        source.DataSource=null; source.DataSource=rows; summary.Text=$"  {rows.Count} trạm | Tổng tồn quỹ: {rows.Sum(x=>x.CashBalance):N0} VNĐ";
        if(selected!=null) { int i=rows.FindIndex(x=>x.StationId==selected); if(i>=0) source.Position=i; }
        ShowSelected();
    }
    private void ShowSelected()
    {
        if(grid.CurrentRow?.DataBoundItem is not AtmStation s) return;
        id.Text=s.StationId; address.Text=s.Address; cash.Text=s.CashBalance.ToString("0.##"); status.SelectedItem=s.Status; imagePath=s.ImagePath; ShowImage();
    }
    private void Clear() { grid.ClearSelection(); grid.CurrentCell=null; id.Clear(); address.Clear(); cash.Clear(); status.SelectedIndex=0; imagePath=""; ShowImage(); id.Focus(); }
    private void ShowImage()
    {
        pic.Image?.Dispose(); pic.Image=null; pathLabel.Text=Path.GetFileName(imagePath);
        if(!File.Exists(imagePath)) return;
        try { using var original=Image.FromFile(imagePath); pic.Image=new Bitmap(original); } catch { pathLabel.Text="Không đọc được ảnh"; }
    }
    private void ChooseImage()
    {
        using var dialog=new OpenFileDialog { Filter="Ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp", CheckFileExists=true };
        if(dialog.ShowDialog(this)==DialogResult.OK) { imagePath=dialog.FileName; ShowImage(); }
    }
    private void Save(bool update)
    {
        if(!decimal.TryParse(cash.Text,out var balance)||balance<0) { MessageBox.Show(this,"Tồn quỹ không hợp lệ."); return; }
        var old=grid.CurrentRow?.DataBoundItem as AtmStation;
        if(update && old==null) { MessageBox.Show(this,"Chọn trạm cần sửa."); return; }
        var s=new AtmStation { StationId=id.Text.Trim(), Address=address.Text.Trim(), CashBalance=balance, Status=status.Text, ImagePath=imagePath };
        var next=rows.ToList(); if(update) next[next.IndexOf(old!)]=s; else next.Add(s);
        Commit(next,s.StationId,update?"Cập nhật thành công":"Thêm trạm thành công");
    }
    private void Delete()
    {
        if(grid.CurrentRow?.DataBoundItem is not AtmStation s) return;
        if(MessageBox.Show(this,$"Xóa trạm {s.StationId}?","Xác nhận",MessageBoxButtons.YesNo)!=DialogResult.Yes) return;
        var next=rows.Where(x=>x!=s).ToList(); Commit(next,null,"Đã xóa trạm"); if(rows.Count==0) Clear();
    }
    private void Commit(List<AtmStation> next,string? selected,string text)
    {
        try { service.Save(next); rows=next; RefreshGrid(selected); (MdiParent as frmBankAtmMain)?.SetMessage(text); } catch(Exception ex) { MessageBox.Show(this,ex.Message,"Lỗi"); }
    }
}
