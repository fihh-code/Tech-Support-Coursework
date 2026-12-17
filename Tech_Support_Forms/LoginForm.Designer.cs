using System.Drawing;
using System.Windows.Forms;

namespace Tech_Support_Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer? components = null;
        private Label titleLabel = null!;
        private Label subtitleLabel = null!;
        private Label roleLabel = null!;
        private ComboBox roleBox = null!;
        private Label nameLabel = null!;
        private TextBox nameBox = null!;
        private Label idLabel = null!;
        private MaskedTextBox idBox = null!;
        private Button loginButton = null!;
        private Label helpLabel = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            titleLabel = new Label();
            subtitleLabel = new Label();
            roleLabel = new Label();
            roleBox = new ComboBox();
            nameLabel = new Label();
            nameBox = new TextBox();
            idLabel = new Label();
            idBox = new MaskedTextBox();
            loginButton = new Button();
            helpLabel = new Label();
            SuspendLayout();
            titleLabel.Location = new Point(32, 25);
            titleLabel.Size = new Size(405, 45);
            titleLabel.Name = "titleLabel";
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Техническая поддержка";
            titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(29, 44, 65);
            titleLabel.AutoEllipsis = true;
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            subtitleLabel.Location = new Point(32, 72);
            subtitleLabel.Size = new Size(405, 30);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.TabIndex = 1;
            subtitleLabel.Text = "Вход в систему учёта заявок";
            subtitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            subtitleLabel.ForeColor = Color.FromArgb(89, 104, 123);
            subtitleLabel.AutoEllipsis = true;
            subtitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            roleLabel.Location = new Point(32, 119);
            roleLabel.Size = new Size(405, 24);
            roleLabel.Name = "roleLabel";
            roleLabel.TabIndex = 2;
            roleLabel.Text = "Режим работы";
            roleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            roleLabel.ForeColor = Color.FromArgb(29, 44, 65);
            roleLabel.AutoEllipsis = true;
            roleLabel.TextAlign = ContentAlignment.MiddleLeft;
            roleBox.Location = new Point(32, 147);
            roleBox.Size = new Size(405, 32);
            roleBox.Name = "roleBox";
            roleBox.TabIndex = 3;
            roleBox.DropDownStyle = ComboBoxStyle.DropDownList;
            roleBox.FormattingEnabled = true;
            nameLabel.Location = new Point(32, 191);
            nameLabel.Size = new Size(405, 24);
            nameLabel.Name = "nameLabel";
            nameLabel.TabIndex = 4;
            nameLabel.Text = "Фамилия, имя, отчество";
            nameLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            nameLabel.ForeColor = Color.FromArgb(29, 44, 65);
            nameLabel.AutoEllipsis = true;
            nameLabel.TextAlign = ContentAlignment.MiddleLeft;
            nameBox.Location = new Point(32, 218);
            nameBox.Size = new Size(405, 30);
            nameBox.Name = "nameBox";
            nameBox.TabIndex = 5;
            nameBox.MaxLength = 100;
            idLabel.Location = new Point(32, 261);
            idLabel.Size = new Size(405, 24);
            idLabel.Name = "idLabel";
            idLabel.TabIndex = 6;
            idLabel.Text = "ID сотрудника";
            idLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            idLabel.ForeColor = Color.FromArgb(29, 44, 65);
            idLabel.AutoEllipsis = true;
            idLabel.TextAlign = ContentAlignment.MiddleLeft;
            idBox.Location = new Point(32, 288);
            idBox.Size = new Size(405, 30);
            idBox.Name = "idBox";
            idBox.TabIndex = 7;
            idBox.Mask = "9999999999";
            idBox.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            loginButton.Location = new Point(32, 341);
            loginButton.Size = new Size(405, 43);
            loginButton.Name = "loginButton";
            loginButton.TabIndex = 8;
            loginButton.Text = "Войти";
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.BackColor = Color.FromArgb(36, 89, 166);
            loginButton.ForeColor = Color.FromArgb(255, 255, 255);
            loginButton.FlatAppearance.BorderColor = Color.FromArgb(36, 89, 166);
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Cursor = Cursors.Hand;
            loginButton.Click += LoginButton_Click;
            helpLabel.Location = new Point(32, 394);
            helpLabel.Size = new Size(405, 28);
            helpLabel.Name = "helpLabel";
            helpLabel.TabIndex = 9;
            helpLabel.Text = "Введите имя и ID, указанные в справочнике.";
            helpLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            helpLabel.ForeColor = Color.FromArgb(89, 104, 123);
            helpLabel.AutoEllipsis = true;
            helpLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(titleLabel);
            Controls.Add(subtitleLabel);
            Controls.Add(roleLabel);
            Controls.Add(roleBox);
            Controls.Add(nameLabel);
            Controls.Add(nameBox);
            Controls.Add(idLabel);
            Controls.Add(idBox);
            Controls.Add(loginButton);
            Controls.Add(helpLabel);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(470, 440);
            MinimumSize = new Size(486, 479);
            BackColor = Color.FromArgb(245, 247, 250);
            ForeColor = Color.FromArgb(29, 44, 65);
            Font = new Font("Segoe UI", 10F);
            Text = "Техническая поддержка — вход";
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MaximizeBox = false;
            MinimizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            AcceptButton = loginButton;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
