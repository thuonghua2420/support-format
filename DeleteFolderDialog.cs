namespace SupportTool;

public class DeleteFolderDialog : Form
{
    private Label lblPrompt = null!;
    private TextBox txtFolderName = null!;
    private Button btnOK = null!;
    private Button btnCancel = null!;

    public string FolderName => txtFolderName.Text;

    public DeleteFolderDialog()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Xóa Folder";
        this.Size = new Size(380, 160);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;

        lblPrompt = new Label
        {
            Text = "Nhập tên folder cần xóa:",
            AutoSize = true,
            Location = new Point(12, 15)
        };

        txtFolderName = new TextBox
        {
            Location = new Point(12, 40),
            Width = 340
        };

        btnOK = new Button
        {
            Text = "OK",
            DialogResult = DialogResult.OK,
            Location = new Point(175, 80),
            Width = 80
        };

        btnCancel = new Button
        {
            Text = "Hủy",
            DialogResult = DialogResult.Cancel,
            Location = new Point(265, 80),
            Width = 80
        };

        this.AcceptButton = btnOK;
        this.CancelButton = btnCancel;

        this.Controls.AddRange(new Control[] { lblPrompt, txtFolderName, btnOK, btnCancel });
    }
}
