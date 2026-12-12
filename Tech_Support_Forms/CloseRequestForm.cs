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
                MessageBox.Show(this, "Укажите результат выполненных работ.", "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                workBox.Focus();
                return;
            }
            if (MessageBox.Show(this, "Завершить заявку? После этого отправлять сообщения и изменять заявку нельзя.", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            WorkDescription = workBox.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
