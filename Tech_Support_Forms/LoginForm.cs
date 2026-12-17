using Tech_Support_Library;

namespace Tech_Support_Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            ShowInTaskbar = true;
            roleBox.Items.AddRange(new object[] { "Сотрудник организации", "Специалист технической поддержки" });
            roleBox.SelectedIndexChanged += RoleBox_SelectedIndexChanged;
            roleBox.SelectedIndex = 0;
            ActiveControl = nameBox;
        }

        private void RoleBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            idLabel.Text = roleBox.SelectedIndex == 0 ? "ID сотрудника" : "ID специалиста";
        }

        private void LoginButton_Click(object? sender, EventArgs e)
        {
            if (!Ui.IsValidName(nameBox.Text))
            {
                MessageBox.Show(this, "Введите имя или ФИО буквами.", "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                nameBox.Focus();
                return;
            }
            if (!int.TryParse(idBox.Text, out int id) || id <= 0)
            {
                MessageBox.Show(this, "Введите положительный целочисленный ID.", "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                idBox.Focus();
                return;
            }

            IRequestCommunication? user = null;
            try
            {
                UseWaitCursor = true;
                if (roleBox.SelectedIndex == 0)
                    user = new ClientDB().GetClient(id);
                else
                    user = new SupportSpecialistDB().GetSpecialist(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Ui.ErrorText(ex), "Не удалось выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            finally { UseWaitCursor = false; }

            if (user == null || !string.Equals(user.ParticipantName.Trim(), nameBox.Text.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this, "Пользователь не найден. Проверьте роль, ФИО и ID.", "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (MainForm main = new MainForm(user))
            {
                Hide();
                try
                {
                    main.ShowDialog();
                }
                finally
                {
                    Show();
                    nameBox.Clear();
                    idBox.Clear();
                    nameBox.Focus();
                }
            }
        }
    }
}
