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
            if (string.IsNullOrWhiteSpace(nameBox.Text))
            {
                Ui.Notice(this, "Введите ФИО.");
                nameBox.Focus();
                return;
            }
            if (!int.TryParse(idBox.Text, out int id) || id <= 0)
            {
                Ui.Notice(this, "Введите положительный целочисленный ID.");
                idBox.Focus();
                return;
            }

            IRequestCommunication? user = null;
            if (!Ui.Run(this, () =>
            {
                if (roleBox.SelectedIndex == 0)
                    user = new ClientDB().GetClient(id);
                else
                    user = new SupportSpecialistDB().GetSpecialist(id);
            })) return;

            if (user == null || !string.Equals(user.ParticipantName.Trim(), nameBox.Text.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                Ui.Notice(this, "Пользователь не найден. Проверьте роль, ФИО и ID.");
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
