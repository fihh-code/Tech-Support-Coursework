using System.Drawing;
using System.Windows.Forms;

namespace Tech_Support_Forms
{
    partial class CloseRequestForm
    {
        private System.ComponentModel.IContainer? components = null;
        private Label titleLabel = null!;
        private Label descriptionLabel = null!;
        private TextBox workBox = null!;
        private Label hintLabel = null!;
        private Button cancelButton = null!;
        private Button saveButton = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            titleLabel = new Label();
            descriptionLabel = new Label();
            workBox = new TextBox();
            hintLabel = new Label();
            cancelButton = new Button();
            saveButton = new Button();
            SuspendLayout();
            titleLabel.Location = new Point(24, 16);
            titleLabel.Size = new Size(522, 42);
            titleLabel.Name = "titleLabel";
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Завершение заявки";
            titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(29, 44, 65);
            titleLabel.AutoEllipsis = true;
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            descriptionLabel.Location = new Point(24, 75);
            descriptionLabel.Size = new Size(522, 25);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.TabIndex = 1;
            descriptionLabel.Text = "Описание выполненных работ";
            descriptionLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            descriptionLabel.ForeColor = Color.FromArgb(29, 44, 65);
            descriptionLabel.AutoEllipsis = true;
            descriptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            workBox.Location = new Point(24, 108);
            workBox.Size = new Size(522, 166);
            workBox.Name = "workBox";
            workBox.TabIndex = 2;
            workBox.MaxLength = 1000;
            workBox.Multiline = true;
            workBox.ScrollBars = ScrollBars.Vertical;
            workBox.AcceptsReturn = true;
            hintLabel.Location = new Point(24, 282);
            hintLabel.Size = new Size(522, 25);
            hintLabel.Name = "hintLabel";
            hintLabel.TabIndex = 3;
            hintLabel.Text = "Укажите устранённую причину, действия и результат.";
            hintLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            hintLabel.ForeColor = Color.FromArgb(89, 104, 123);
            hintLabel.AutoEllipsis = true;
            hintLabel.TextAlign = ContentAlignment.MiddleLeft;
            cancelButton.Location = new Point(269, 318);
            cancelButton.Size = new Size(120, 36);
            cancelButton.Name = "cancelButton";
            cancelButton.TabIndex = 4;
            cancelButton.Text = "Отмена";
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.BackColor = Color.FromArgb(255, 255, 255);
            cancelButton.ForeColor = Color.FromArgb(29, 44, 65);
            cancelButton.FlatAppearance.BorderColor = Color.FromArgb(219, 226, 235);
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Cursor = Cursors.Hand;
            saveButton.Location = new Point(399, 318);
            saveButton.Size = new Size(147, 36);
            saveButton.Name = "saveButton";
            saveButton.TabIndex = 5;
            saveButton.Text = "Завершить";
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.BackColor = Color.FromArgb(36, 89, 166);
            saveButton.ForeColor = Color.FromArgb(255, 255, 255);
            saveButton.FlatAppearance.BorderColor = Color.FromArgb(36, 89, 166);
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Cursor = Cursors.Hand;
            saveButton.Click += SaveButton_Click;
            Controls.Add(titleLabel);
            Controls.Add(descriptionLabel);
            Controls.Add(workBox);
            Controls.Add(hintLabel);
            Controls.Add(cancelButton);
            Controls.Add(saveButton);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(570, 365);
            MinimumSize = new Size(586, 404);
            BackColor = Color.FromArgb(245, 247, 250);
            ForeColor = Color.FromArgb(29, 44, 65);
            Font = new Font("Segoe UI", 10F);
            Text = "Завершение заявки";
            Name = "CloseRequestForm";
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MaximizeBox = false;
            MinimizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            AcceptButton = saveButton;
            CancelButton = cancelButton;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
