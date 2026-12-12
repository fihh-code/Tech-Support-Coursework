using Tech_Support_Library;

namespace Tech_Support_Forms
{
    public partial class CreateRequestForm : Form
    {
        private int clientId;
        private int requestNumber;
        private bool loaded;
        private sealed record EquipmentItem(Equipment Device)
        {
            public override string ToString() => $"{Device.Name} — инв. №{Device.InventoryNumber}";
        }

        public CreateRequestForm()
        {
            InitializeComponent();
            cancelButton.DialogResult = DialogResult.Cancel;
            priorityBox.Items.AddRange(new object[] { "Низкий", "Средний", "Высокий" });
            priorityBox.SelectedIndex = 1;
            actionBox.Items.AddRange(new object[] { "Установка", "Настройка", "Устранение ошибки" });
            actionBox.SelectedIndex = 0;
            TypeChanged(null, EventArgs.Empty);
        }

        public CreateRequestForm(int clientId, int requestNumber = 0) : this()
        {
            this.clientId = clientId;
            this.requestNumber = requestNumber;
            Shown += (s, e) => LoadData();
        }

        private void LoadData()
        {
            loaded = Ui.Run(this, () =>
            {
                if (requestNumber == 0)
                {
                    foreach (Equipment device in new EquipmentDB().GetEquipments())
                        equipmentBox.Items.Add(new EquipmentItem(device));
                    if (equipmentBox.Items.Count > 0) equipmentBox.SelectedIndex = 0;
                    else locationLabel.Text = "Нет оборудования в справочнике. Можно выбрать заявку на ПО.";
                }
                else
                {
                    SupportRequest request = Ui.GetRequest(requestNumber);
                    if (request.Client?.ClientId != clientId || request.Status != SupportRequest.RequestStatus.New || request.AssignedSpecialist != null)
                        throw new InvalidOperationException("Можно изменить только свою новую заявку.");
                    titleLabel.Text = $"Редактирование заявки №{requestNumber}";
                    Text = "Редактирование заявки";
                    saveButton.Text = "Сохранить";
                    descriptionBox.Text = request.Description;
                    priorityBox.SelectedIndex = (int)request.Priority;
                    if (request is EquipmentRequest equipment)
                    {
                        equipmentRadio.Checked = true;
                        equipmentBox.Items.Add(new EquipmentItem(equipment.Device));
                        equipmentBox.SelectedIndex = 0;
                    }
                    else if (request is SoftwareRequest software)
                    {
                        softwareRadio.Checked = true;
                        softwareNameBox.Text = software.SoftwareName;
                        actionBox.SelectedIndex = (int)software.Action;
                    }
                    equipmentRadio.Enabled = softwareRadio.Enabled = false;
                    equipmentBox.Enabled = softwareNameBox.Enabled = actionBox.Enabled = false;
                    hintLabel.Text = "Можно изменить описание и приоритет новой заявки.";
                }
            });
            saveButton.Enabled = loaded;
        }

        private void TypeChanged(object? sender, EventArgs e)
        {
            equipmentPanel.Visible = equipmentRadio.Checked;
            softwarePanel.Visible = !equipmentRadio.Checked;
        }

        private void EquipmentChanged(object? sender, EventArgs e)
        {
            locationLabel.Text = equipmentBox.SelectedItem is EquipmentItem item ? $"Расположение: {item.Device.Location}" : "Выберите оборудование.";
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            if (!loaded) return;
            if (string.IsNullOrWhiteSpace(descriptionBox.Text))
            {
                Ui.Notice(this, "Опишите проблему или требуемую работу.");
                descriptionBox.Focus();
                return;
            }
            if (requestNumber == 0 && equipmentRadio.Checked && equipmentBox.SelectedItem == null)
            {
                Ui.Notice(this, "Выберите оборудование из справочника.");
                equipmentBox.Focus();
                return;
            }
            if (requestNumber == 0 && softwareRadio.Checked && string.IsNullOrWhiteSpace(softwareNameBox.Text))
            {
                Ui.Notice(this, "Введите название программы.");
                softwareNameBox.Focus();
                return;
            }
            if (!Ui.Run(this, () =>
            {
                SupportRequestDB db = new SupportRequestDB();
                SupportRequest.RequestPriority priority = (SupportRequest.RequestPriority)priorityBox.SelectedIndex;
                if (requestNumber == 0)
                {
                    Client client = new ClientDB().GetClient(clientId) ?? throw new InvalidOperationException("Сотрудник не найден.");
                    SupportRequest request;
                    if (equipmentRadio.Checked)
                        request = new EquipmentRequest(descriptionBox.Text, priority, ((EquipmentItem)equipmentBox.SelectedItem!).Device);
                    else
                        request = new SoftwareRequest(descriptionBox.Text, priority, softwareNameBox.Text, (SoftwareRequest.SoftwareAction)actionBox.SelectedIndex);
                    request.AssignClient(client);
                    db.InsertRequest(request);
                    requestNumber = request.RequestNumber;
                }
                else
                {
                    SupportRequest request = Ui.GetRequest(requestNumber);
                    if (request.Client?.ClientId != clientId || request.Status != SupportRequest.RequestStatus.New || request.AssignedSpecialist != null)
                        throw new InvalidOperationException("Заявка уже принята в работу или недоступна.");
                    request.Description = descriptionBox.Text;
                    request.PriorityChange(priority);
                    db.UpdateRequest(request);
                }
            })) return;
            Ui.Notice(this, $"Заявка №{requestNumber} сохранена.");
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
