namespace EmailSender;

public sealed class MainForm : Form
{
    private readonly TextBox txtTaiKhoan = new() { PlaceholderText = "ten@gmail.com" };
    private readonly TextBox txtAppPassword = new() { UseSystemPasswordChar = true, PlaceholderText = "App password 16 ký tự" };
    private readonly TextBox txtTenHienThi = new() { Text = "Vũ Thị Bảo Liên" };
    private readonly TextBox txtNguoiNhan = new() { PlaceholderText = "a@gmail.com; b@uit.edu.vn" };
    private readonly TextBox txtTieuDe = new() { Text = "Thông báo bài tập Lập trình mạng căn bản" };
    private readonly TextBox txtNoiDung = new()
    {
        Multiline = true, ScrollBars = ScrollBars.Vertical, AcceptsReturn = true,
        Text = "Chào bạn,\r\n\r\nĐây là email thử nghiệm có tiếng Việt và tệp đính kèm, gửi từ chương trình C# dùng MailKit.\r\n\r\nTrân trọng,\r\nBảo Liên"
    };
    private readonly ListBox lstTep = new() { SelectionMode = SelectionMode.MultiExtended };
    private readonly Button btnThem = new() { Text = "Thêm tệp..." };
    private readonly Button btnXoa = new() { Text = "Xóa tệp chọn" };
    private readonly Button btnGui = new() { Text = "Gửi email" };
    private readonly TextBox txtNhatKy = new()
    {
        Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false,
        Font = new Font("Consolas", 9F), BackColor = Color.White
    };
    private readonly Label lblTrangThai = new() { AutoSize = true, Text = "Sẵn sàng." };
    private readonly MailService dichVu = new();

    public MainForm()
    {
        Text = "Gửi Email qua Gmail SMTP (MailKit)";
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(900, 700);
        Size = new Size(1000, 760);
        StartPosition = FormStartPosition.CenterScreen;

        var luoi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(12), RowCount = 9 };
        luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 4; i++) luoi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        luoi.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // tiêu đề
        luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 35)); // nội dung
        luoi.RowStyles.Add(new RowStyle(SizeType.Absolute, 110)); // tệp
        luoi.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // nút
        luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 65)); // nhật ký

        Them(luoi, 0, "Gmail:", txtTaiKhoan);
        Them(luoi, 1, "App password:", txtAppPassword);
        Them(luoi, 2, "Tên người gửi:", txtTenHienThi);
        Them(luoi, 3, "Người nhận:", txtNguoiNhan);
        Them(luoi, 4, "Tiêu đề:", txtTieuDe);
        Them(luoi, 5, "Nội dung:", txtNoiDung);

        lstTep.Dock = DockStyle.Fill;
        var panelTep = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        panelTep.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panelTep.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        var nutTep = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown };
        btnThem.Width = 120; btnXoa.Width = 120;
        nutTep.Controls.AddRange(new Control[] { btnThem, btnXoa });
        panelTep.Controls.Add(lstTep, 0, 0);
        panelTep.Controls.Add(nutTep, 1, 0);
        luoi.Controls.Add(new Label { Text = "Đính kèm:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 0, 6) }, 0, 6);
        luoi.Controls.Add(panelTep, 1, 6);

        var hang = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        btnGui.Width = 130; btnGui.Height = 36;
        hang.Controls.Add(btnGui);
        hang.Controls.Add(lblTrangThai);
        lblTrangThai.Margin = new Padding(12, 10, 0, 0);
        luoi.Controls.Add(hang, 1, 7);

        luoi.Controls.Add(new Label { Text = "Nhật ký SMTP:", AutoSize = true, Margin = new Padding(0, 6, 0, 6) }, 0, 8);
        txtNhatKy.Dock = DockStyle.Fill;
        luoi.Controls.Add(txtNhatKy, 1, 8);

        Controls.Add(luoi);

        btnThem.Click += (_, _) => ThemTep();
        btnXoa.Click += (_, _) => XoaTep();
        btnGui.Click += async (_, _) => await GuiAsync();
    }

    private static void Them(TableLayoutPanel luoi, int hang, string nhan, Control o)
    {
        o.Dock = DockStyle.Fill;
        luoi.Controls.Add(new Label { Text = nhan, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 0, 6) }, 0, hang);
        luoi.Controls.Add(o, 1, hang);
    }

    private void ThemTep()
    {
        using var hop = new OpenFileDialog { Multiselect = true, Title = "Chọn tệp đính kèm" };
        if (hop.ShowDialog(this) != DialogResult.OK) return;
        foreach (var f in hop.FileNames)
            if (!lstTep.Items.Contains(f)) lstTep.Items.Add(f);
    }

    private void XoaTep()
    {
        foreach (var m in lstTep.SelectedItems.Cast<object>().ToList())
            lstTep.Items.Remove(m);
    }

    private async Task GuiAsync()
    {
        var nguoiNhan = txtNguoiNhan.Text.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (string.IsNullOrWhiteSpace(txtTaiKhoan.Text) || string.IsNullOrEmpty(txtAppPassword.Text) || nguoiNhan.Length == 0)
        {
            MessageBox.Show(this, "Nhập Gmail, App password và ít nhất một người nhận.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnGui.Enabled = false;
        lblTrangThai.Text = "Đang gửi...";
        txtNhatKy.Clear();
        try
        {
            var nhatKy = await dichVu.SendAsync(
                txtTaiKhoan.Text.Trim(), txtAppPassword.Text.Replace(" ", ""), txtTenHienThi.Text.Trim(),
                nguoiNhan, txtTieuDe.Text, txtNoiDung.Text, lstTep.Items.Cast<string>());
            txtNhatKy.Text = nhatKy;
            lblTrangThai.Text = "Đã gửi thành công.";
        }
        catch (Exception ex)
        {
            lblTrangThai.Text = "Gửi thất bại.";
            MessageBox.Show(this, ex.Message, "Lỗi gửi email", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnGui.Enabled = true;
        }
    }
}
