namespace Tech_Support_Forms
{
    public partial class CloseRequestForm : Form
    {
        public string WorkDescription { get; private set; } = "";

        public CloseRequestForm()
        {
            InitializeComponent();
            cancelButton.DialogResult = DialogResult.Cancel;
        }

        public CloseRequestForm(int requestNumber) : this()
        {
            titleLabel.Text = $"Завершение заявки №{requestNumber}";
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(workBox.Text))
            {
                Ui.Notice(this, "Укажите результат выполненных работ.");
                workBox.Focus();
                return;
            }
            if (!Ui.Confirm(this, "Завершить заявку? После этого отправлять сообщения и изменять заявку нельзя.")) return;
            WorkDescription = workBox.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
