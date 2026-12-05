namespace Forms_Sup
{
    partial class Form_For_Client
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelType = new System.Windows.Forms.Label();
            this.comboBoxType = new System.Windows.Forms.ComboBox();
            this.labelPriority = new System.Windows.Forms.Label();
            this.comboBoxPriority = new System.Windows.Forms.ComboBox();
            this.labelDescription = new System.Windows.Forms.Label();
            this.richTextBoxDescription = new System.Windows.Forms.RichTextBox();
            this.panelEquipment = new System.Windows.Forms.Panel();
            this.labelEquipmentName = new System.Windows.Forms.Label();
            this.textBoxEquipmentName = new System.Windows.Forms.TextBox();
            this.labelInventoryNumber = new System.Windows.Forms.Label();
            this.textBoxInventoryNumber = new System.Windows.Forms.TextBox();
            this.labelLocation = new System.Windows.Forms.Label();
            this.textBoxLocation = new System.Windows.Forms.TextBox();
            this.panelSoftware = new System.Windows.Forms.Panel();
            this.labelSoftwareName = new System.Windows.Forms.Label();
            this.textBoxSoftwareName = new System.Windows.Forms.TextBox();
            this.labelSoftwareAction = new System.Windows.Forms.Label();
            this.comboBoxSoftwareAction = new System.Windows.Forms.ComboBox();
            this.buttonCreate = new System.Windows.Forms.Button();
            this.dataGridViewRequests = new System.Windows.Forms.DataGridView();
            this.columnRequestNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnPriority = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelCreate = new System.Windows.Forms.Label();
            this.labelAdditional = new System.Windows.Forms.Label();
            this.labelMyRequests = new System.Windows.Forms.Label();
            this.panelEquipment.SuspendLayout();
            this.panelSoftware.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRequests)).BeginInit();
            this.SuspendLayout();

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(742, 510);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form_For_Client";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Техническая поддержка — клиент";
            this.BackColor = System.Drawing.SystemColors.Control;

            this.labelCreate.Name = "labelCreate";
            this.labelCreate.Text = "Создание заявки";
            this.labelCreate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelCreate.Location = new System.Drawing.Point(29, 35);
            this.labelCreate.AutoSize = true;

            this.labelAdditional.Name = "labelAdditional";
            this.labelAdditional.Text = "Дополнительная информация";
            this.labelAdditional.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelAdditional.Location = new System.Drawing.Point(29, 285);
            this.labelAdditional.AutoSize = true;

            this.labelMyRequests.Name = "labelMyRequests";
            this.labelMyRequests.Text = "Мои заявки";
            this.labelMyRequests.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelMyRequests.Location = new System.Drawing.Point(373, 35);
            this.labelMyRequests.AutoSize = true;

            this.labelType.Name = "labelType";
            this.labelType.Text = "Тип заявки:";
            this.labelType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelType.Location = new System.Drawing.Point(29, 67);
            this.labelType.AutoSize = true;

            this.comboBoxType.Name = "comboBoxType";
            this.comboBoxType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxType.Location = new System.Drawing.Point(167, 63);
            this.comboBoxType.Size = new System.Drawing.Size(167, 23);

            this.labelPriority.Name = "labelPriority";
            this.labelPriority.Text = "Приоритет:";
            this.labelPriority.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelPriority.Location = new System.Drawing.Point(29, 107);
            this.labelPriority.AutoSize = true;

            this.comboBoxPriority.Name = "comboBoxPriority";
            this.comboBoxPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPriority.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxPriority.Location = new System.Drawing.Point(167, 103);
            this.comboBoxPriority.Size = new System.Drawing.Size(167, 23);

            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Text = "Описание проблемы:";
            this.labelDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelDescription.Location = new System.Drawing.Point(29, 145);
            this.labelDescription.AutoSize = true;

            this.richTextBoxDescription.Name = "richTextBoxDescription";
            this.richTextBoxDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.richTextBoxDescription.Location = new System.Drawing.Point(29, 168);
            this.richTextBoxDescription.Size = new System.Drawing.Size(305, 101);
            this.richTextBoxDescription.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.richTextBoxDescription.TabIndex = 2;

            this.panelEquipment.Name = "panelEquipment";
            this.panelEquipment.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.panelEquipment.Location = new System.Drawing.Point(36, 312);
            this.panelEquipment.Size = new System.Drawing.Size(290, 111);
            this.panelEquipment.Controls.Add(this.labelEquipmentName);
            this.panelEquipment.Controls.Add(this.textBoxEquipmentName);
            this.panelEquipment.Controls.Add(this.labelInventoryNumber);
            this.panelEquipment.Controls.Add(this.textBoxInventoryNumber);
            this.panelEquipment.Controls.Add(this.labelLocation);
            this.panelEquipment.Controls.Add(this.textBoxLocation);

            this.labelEquipmentName.Name = "labelEquipmentName";
            this.labelEquipmentName.Text = "Название оборудования:";
            this.labelEquipmentName.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.labelEquipmentName.Location = new System.Drawing.Point(0, 8);
            this.labelEquipmentName.Size = new System.Drawing.Size(142, 20);

            this.textBoxEquipmentName.Name = "textBoxEquipmentName";
            this.textBoxEquipmentName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxEquipmentName.Location = new System.Drawing.Point(142, 4);
            this.textBoxEquipmentName.Size = new System.Drawing.Size(145, 23);

            this.labelInventoryNumber.Name = "labelInventoryNumber";
            this.labelInventoryNumber.Text = "Инвентарный номер:";
            this.labelInventoryNumber.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.labelInventoryNumber.Location = new System.Drawing.Point(0, 43);
            this.labelInventoryNumber.Size = new System.Drawing.Size(142, 20);

            this.textBoxInventoryNumber.Name = "textBoxInventoryNumber";
            this.textBoxInventoryNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxInventoryNumber.Location = new System.Drawing.Point(142, 39);
            this.textBoxInventoryNumber.Size = new System.Drawing.Size(145, 23);

            this.labelLocation.Name = "labelLocation";
            this.labelLocation.Text = "Расположение:";
            this.labelLocation.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.labelLocation.Location = new System.Drawing.Point(0, 78);
            this.labelLocation.AutoSize = true;

            this.textBoxLocation.Name = "textBoxLocation";
            this.textBoxLocation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxLocation.Location = new System.Drawing.Point(142, 74);
            this.textBoxLocation.Size = new System.Drawing.Size(145, 23);

            this.panelSoftware.Name = "panelSoftware";
            this.panelSoftware.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.panelSoftware.Location = new System.Drawing.Point(36, 312);
            this.panelSoftware.Size = new System.Drawing.Size(290, 111);
            this.panelSoftware.Visible = false;
            this.panelSoftware.Controls.Add(this.labelSoftwareName);
            this.panelSoftware.Controls.Add(this.textBoxSoftwareName);
            this.panelSoftware.Controls.Add(this.labelSoftwareAction);
            this.panelSoftware.Controls.Add(this.comboBoxSoftwareAction);

            this.labelSoftwareName.Name = "labelSoftwareName";
            this.labelSoftwareName.Text = "Название программы:";
            this.labelSoftwareName.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.labelSoftwareName.Location = new System.Drawing.Point(0, 8);
            this.labelSoftwareName.Size = new System.Drawing.Size(142, 20);

            this.textBoxSoftwareName.Name = "textBoxSoftwareName";
            this.textBoxSoftwareName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxSoftwareName.Location = new System.Drawing.Point(142, 4);
            this.textBoxSoftwareName.Size = new System.Drawing.Size(145, 23);

            this.labelSoftwareAction.Name = "labelSoftwareAction";
            this.labelSoftwareAction.Text = "Вид работы:";
            this.labelSoftwareAction.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.labelSoftwareAction.Location = new System.Drawing.Point(0, 43);
            this.labelSoftwareAction.AutoSize = true;

            this.comboBoxSoftwareAction.Name = "comboBoxSoftwareAction";
            this.comboBoxSoftwareAction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSoftwareAction.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxSoftwareAction.Location = new System.Drawing.Point(142, 39);
            this.comboBoxSoftwareAction.Size = new System.Drawing.Size(145, 23);

            this.buttonCreate.Name = "buttonCreate";
            this.buttonCreate.Text = "Создать заявку";
            this.buttonCreate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.buttonCreate.Location = new System.Drawing.Point(121, 447);
            this.buttonCreate.Size = new System.Drawing.Size(213, 30);
            this.buttonCreate.UseVisualStyleBackColor = true;
            this.buttonCreate.TabIndex = 6;

            this.dataGridViewRequests.Name = "dataGridViewRequests";
            this.dataGridViewRequests.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dataGridViewRequests.Location = new System.Drawing.Point(373, 61);
            this.dataGridViewRequests.Size = new System.Drawing.Size(343, 418);
            this.dataGridViewRequests.AutoGenerateColumns = false;
            this.dataGridViewRequests.AllowUserToAddRows = false;
            this.dataGridViewRequests.AllowUserToDeleteRows = false;
            this.dataGridViewRequests.ReadOnly = true;
            this.dataGridViewRequests.RowHeadersVisible = false;
            this.dataGridViewRequests.MultiSelect = false;
            this.dataGridViewRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewRequests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.columnRequestNumber, this.columnDescription, this.columnPriority, this.columnStatus
            });

            this.columnRequestNumber.Name = "columnRequestNumber";
            this.columnRequestNumber.HeaderText = "№";
            this.columnRequestNumber.DataPropertyName = "RequestNumber";
            this.columnRequestNumber.FillWeight = 45F;
            this.columnRequestNumber.ReadOnly = true;

            this.columnDescription.Name = "columnDescription";
            this.columnDescription.HeaderText = "Описание";
            this.columnDescription.DataPropertyName = "Description";
            this.columnDescription.FillWeight = 142F;
            this.columnDescription.ReadOnly = true;

            this.columnPriority.Name = "columnPriority";
            this.columnPriority.HeaderText = "Приоритет";
            this.columnPriority.DataPropertyName = "Priority";
            this.columnPriority.FillWeight = 88F;
            this.columnPriority.ReadOnly = true;

            this.columnStatus.Name = "columnStatus";
            this.columnStatus.HeaderText = "Статус";
            this.columnStatus.DataPropertyName = "Status";
            this.columnStatus.FillWeight = 80F;
            this.columnStatus.ReadOnly = true;

            this.Controls.Add(this.labelCreate);
            this.Controls.Add(this.labelAdditional);
            this.Controls.Add(this.labelMyRequests);
            this.Controls.Add(this.labelType);
            this.Controls.Add(this.comboBoxType);
            this.Controls.Add(this.labelPriority);
            this.Controls.Add(this.comboBoxPriority);
            this.Controls.Add(this.labelDescription);
            this.Controls.Add(this.richTextBoxDescription);
            this.Controls.Add(this.panelEquipment);
            this.Controls.Add(this.panelSoftware);
            this.Controls.Add(this.buttonCreate);
            this.Controls.Add(this.dataGridViewRequests);

            this.panelEquipment.ResumeLayout(false);
            this.panelEquipment.PerformLayout();
            this.panelSoftware.ResumeLayout(false);
            this.panelSoftware.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRequests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label labelType;
        private System.Windows.Forms.ComboBox comboBoxType;
        private System.Windows.Forms.Label labelPriority;
        private System.Windows.Forms.ComboBox comboBoxPriority;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.RichTextBox richTextBoxDescription;
        private System.Windows.Forms.Panel panelEquipment;
        private System.Windows.Forms.Label labelEquipmentName;
        private System.Windows.Forms.TextBox textBoxEquipmentName;
        private System.Windows.Forms.Label labelInventoryNumber;
        private System.Windows.Forms.TextBox textBoxInventoryNumber;
        private System.Windows.Forms.Label labelLocation;
        private System.Windows.Forms.TextBox textBoxLocation;
        private System.Windows.Forms.Panel panelSoftware;
        private System.Windows.Forms.Label labelSoftwareName;
        private System.Windows.Forms.TextBox textBoxSoftwareName;
        private System.Windows.Forms.Label labelSoftwareAction;
        private System.Windows.Forms.ComboBox comboBoxSoftwareAction;
        private System.Windows.Forms.Button buttonCreate;
        private System.Windows.Forms.DataGridView dataGridViewRequests;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRequestNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnPriority;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnStatus;
        private System.Windows.Forms.Label labelCreate;
        private System.Windows.Forms.Label labelAdditional;
        private System.Windows.Forms.Label labelMyRequests;
    }
}
