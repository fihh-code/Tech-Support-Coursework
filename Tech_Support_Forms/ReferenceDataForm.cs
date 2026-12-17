using Tech_Support_Library;

namespace Tech_Support_Forms
{
    public partial class ReferenceDataForm : Form
    {
        private int specialistId;
        private int section;
        private bool updating;
        private object? selected;

        public ReferenceDataForm()
        {
            InitializeComponent();
            closeButton.DialogResult = DialogResult.Cancel;
        }

        public ReferenceDataForm(int specialistId) : this()
        {
            this.specialistId = specialistId;
            Shown += Form_Shown;
        }

        private void Form_Shown(object? sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            updating = true;
            try
            {
                dataGrid.Rows.Clear();
                dataGrid.Columns.Clear();
                Ui.AddColumn(dataGrid, "Id", section == 2 ? "Инв. номер" : "ID", 65, 75);
                Ui.AddColumn(dataGrid, "Name", section == 2 ? "Название" : "ФИО", 160, 140);
                Ui.AddColumn(dataGrid, "Second", section == 2 ? "Расположение" : "Электронная почта", 150, 140);
                bool loaded = false;
                try
                {
                    UseWaitCursor = true;
                    if (section == 0)
                        foreach (Client client in new ClientDB().GetClients())
                            AddRow(client, client.ClientId, client.FullName, client.Email);
                    else if (section == 1)
                        foreach (SupportSpecialist specialist in new SupportSpecialistDB().GetSpecialists())
                            AddRow(specialist, specialist.SpecialistId, specialist.SpecialistName, specialist.SpecialistEmail);
                    else
                        foreach (Equipment equipment in new EquipmentDB().GetEquipments())
                            AddRow(equipment, equipment.InventoryNumber, equipment.Name, equipment.Location);
                    loaded = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, Ui.ErrorText(ex), "Не удалось выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                finally { UseWaitCursor = false; }
                saveButton.Enabled = loaded;
                footerLabel.Text = loaded ? $"Записей: {dataGrid.Rows.Count}. Выберите строку для редактирования." : "Не удалось загрузить справочник.";
                if (!loaded) dataGrid.Rows.Clear();
            }
            finally { updating = false; }
            ClearEditor();
        }

        private void AddRow(object value, object id, string name, string second)
        {
            int index = dataGrid.Rows.Add(id, name, second);
            dataGrid.Rows[index].Tag = value;
        }

        private void SetSection(int value)
        {
            section = value;
            Ui.SelectTab(clientsButton, section == 0);
            Ui.SelectTab(specialistsButton, section == 1);
            Ui.SelectTab(equipmentButton, section == 2);
            LoadData();
        }

        private void ClearEditor()
        {
            updating = true;
            dataGrid.ClearSelection();
            dataGrid.CurrentCell = null;
            updating = false;
            selected = null;
            editorTitle.Text = "Новая запись";
            idLabel.Text = section == 2 ? "Инвентарный номер" : "ID присваивается автоматически";
            inventoryBox.Visible = section == 2;
            inventoryBox.ReadOnly = false;
            inventoryBox.Clear();
            nameLabel.Text = section == 2 ? "Название оборудования" : "ФИО";
            secondLabel.Text = section == 2 ? "Расположение" : "Электронная почта";
            secondBox.MaxLength = section == 2 ? 100 : 150;
            secondBox.PlaceholderText = section == 2 ? "Например, кабинет 305" : "name@example.com";
            nameBox.PlaceholderText = section == 2 ? "Название оборудования" : "Иванов Иван Иванович";
            inventoryBox.PlaceholderText = "Например, 001";
            nameBox.Clear();
            secondBox.Clear();
            deleteButton.Enabled = false;
            if (section == 2) inventoryBox.Focus(); else nameBox.Focus();
        }

        private void DataGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (updating || dataGrid.CurrentRow == null || !dataGrid.CurrentRow.Selected) return;
            selected = dataGrid.CurrentRow.Tag;
            if (selected == null) return;
            editorTitle.Text = "Редактирование записи";
            deleteButton.Enabled = true;
            if (selected is Client client)
            {
                idLabel.Text = $"ID сотрудника: {client.ClientId}";
                nameBox.Text = client.FullName;
                secondBox.Text = client.Email;
            }
            else if (selected is SupportSpecialist specialist)
            {
                idLabel.Text = $"ID специалиста: {specialist.SpecialistId}";
                nameBox.Text = specialist.SpecialistName;
                secondBox.Text = specialist.SpecialistEmail;
                deleteButton.Enabled = specialist.SpecialistId != specialistId;
            }
            else if (selected is Equipment equipment)
            {
                inventoryBox.Text = equipment.InventoryNumber;
                inventoryBox.ReadOnly = true;
                nameBox.Text = equipment.Name;
                secondBox.Text = equipment.Location;
            }
        }

        private void ClientsButton_Click(object? sender, EventArgs e)
        {
            SetSection(0);
        }

        private void SpecialistsButton_Click(object? sender, EventArgs e)
        {
            SetSection(1);
        }

        private void EquipmentButton_Click(object? sender, EventArgs e)
        {
            SetSection(2);
        }

        private void RefreshButton_Click(object? sender, EventArgs e)
        {
            LoadData();
        }

        private void NewButton_Click(object? sender, EventArgs e)
        {
            ClearEditor();
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            string name = nameBox.Text.Trim();
            string second = secondBox.Text.Trim();
            string inventory = inventoryBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(second) || (section == 2 && string.IsNullOrWhiteSpace(inventory)))
            {
                MessageBox.Show(this, "Заполните все поля записи.", "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (section != 2 && !Ui.IsValidName(name))
            {
                MessageBox.Show(this, "Введите имя или ФИО буквами.", "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                nameBox.Focus();
                return;
            }
            if (section != 2 && (!System.Net.Mail.MailAddress.TryCreate(second, out var address) || address.Address != second || !address.Host.Contains('.')))
            {
                MessageBox.Show(this, "Введите корректный адрес электронной почты.", "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                secondBox.Focus();
                return;
            }
            string notice = "Изменения сохранены.";
            try
            {
                UseWaitCursor = true;
                if (section == 0)
                {
                    ClientDB db = new ClientDB();
                    if (selected is Client client)
                    {
                        client.ChangeInfo(name, second);
                        db.UpdateClient(client);
                    }
                    else
                    {
                        Client newClient = new Client(name, second);
                        db.InsertClient(newClient);
                        notice = $"Сотрудник добавлен. ID для входа: {newClient.ClientId}.";
                    }
                }
                else if (section == 1)
                {
                    SupportSpecialistDB db = new SupportSpecialistDB();
                    if (selected is SupportSpecialist specialist)
                    {
                        specialist.ChangeInfo(name, second);
                        db.UpdateSpecialist(specialist);
                    }
                    else
                    {
                        SupportSpecialist newSpecialist = new SupportSpecialist(name, second);
                        db.InsertSpecialist(newSpecialist);
                        notice = $"Специалист добавлен. ID для входа: {newSpecialist.SpecialistId}.";
                    }
                }
                else
                {
                    EquipmentDB db = new EquipmentDB();
                    if (selected is Equipment equipment)
                    {
                        equipment.ChangeInfo(name, second);
                        db.UpdateEquipment(equipment);
                    }
                    else
                    {
                        db.InsertEquipment(new Equipment(inventory, name, second));
                        notice = "Оборудование добавлено.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Ui.ErrorText(ex), "Не удалось выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            finally { UseWaitCursor = false; }
            MessageBox.Show(this, notice, "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
        }

        private void DeleteButton_Click(object? sender, EventArgs e)
        {
            if (selected == null) return;
            if (selected is SupportSpecialist current && current.SpecialistId == specialistId)
            {
                MessageBox.Show(this, "Нельзя удалить специалиста, под которым выполнен вход.", "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show(this, $"Удалить запись «{nameBox.Text}»?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try
            {
                UseWaitCursor = true;
                if (selected is Client client) new ClientDB().DeleteClient(client.ClientId);
                else if (selected is SupportSpecialist specialist) new SupportSpecialistDB().DeleteSpecialist(specialist.SpecialistId);
                else if (selected is Equipment equipment) new EquipmentDB().DeleteEquipment(equipment.InventoryNumber);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Ui.ErrorText(ex), "Не удалось выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            finally { UseWaitCursor = false; }
            MessageBox.Show(this, "Запись удалена.", "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
        }
    }
}
