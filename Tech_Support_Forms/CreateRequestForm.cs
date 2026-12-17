using Tech_Support_Library;

namespace Tech_Support_Forms
{
    public partial class CreateRequestForm : Form
    {
        private int clientId;
        private int requestNumber;
        private bool loaded;
        private List<Equipment> equipmentList = new List<Equipment>();

        public CreateRequestForm()
        {
            InitializeComponent();
            cancelButton.DialogResult = DialogResult.Cancel;
            priorityBox.Items.AddRange(new object[] { "Низкий", "Средний", "Высокий" });
            priorityBox.SelectedIndex = 1;
            actionBox.Items.AddRange(new object[] { "Установка", "Настройка", "Устранение ошибки" });
            actionBox.SelectedIndex = 0;
            softwareNameBox.Items.AddRange(new object[] { "Microsoft Word", "Microsoft Excel", "Microsoft PowerPoint", "Microsoft Outlook", "1С:Предприятие", "Microsoft Teams", "Google Chrome", "Mozilla Firefox", "Windows", "Другое ПО" });
            softwareNameBox.SelectedIndex = -1;
            TypeChanged(null, EventArgs.Empty);
        }

        public CreateRequestForm(int clientId, int requestNumber = 0) : this()
        {
            this.clientId = clientId;
            this.requestNumber = requestNumber;
            Shown += Form_Shown;
        }

        private void Form_Shown(object? sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                UseWaitCursor = true;
                if (requestNumber == 0)
                {
                    equipmentList = new EquipmentDB().GetEquipments();
                    foreach (Equipment device in equipmentList)
                        equipmentBox.Items.Add($"{device.Name} — инв. №{device.InventoryNumber}");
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
                        equipmentList.Add(equipment.Device);
                        equipmentBox.Items.Add($"{equipment.Device.Name} — инв. №{equipment.Device.InventoryNumber}");
                        equipmentBox.SelectedIndex = 0;
                    }
                    else if (request is SoftwareRequest software)
                    {
                        softwareRadio.Checked = true;
                        if (!softwareNameBox.Items.Contains(software.SoftwareName))
                            softwareNameBox.Items.Add(software.SoftwareName);
                        softwareNameBox.SelectedItem = software.SoftwareName;
                        actionBox.SelectedIndex = (int)software.Action;
                    }
                    equipmentRadio.Enabled = softwareRadio.Enabled = false;
                    equipmentBox.Enabled = softwareNameBox.Enabled = actionBox.Enabled = false;
                    hintLabel.Text = "Можно изменить описание и приоритет новой заявки.";
                }
                loaded = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Ui.ErrorText(ex), "Не удалось выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                loaded = false;
            }
            finally { UseWaitCursor = false; }
            saveButton.Enabled = loaded;
        }

        private void TypeChanged(object? sender, EventArgs e)
        {
            equipmentPanel.Visible = equipmentRadio.Checked;
            softwarePanel.Visible = !equipmentRadio.Checked;
        }

        private void EquipmentChanged(object? sender, EventArgs e)
        {
            int index = equipmentBox.SelectedIndex;
            if (index >= 0 && index < equipmentList.Count)
                locationLabel.Text = $"Расположение: {equipmentList[index].Location}";
            else
                locationLabel.Text = "Выберите оборудование.";
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            if (!loaded) return;
            if (string.IsNullOrWhiteSpace(descriptionBox.Text))
            {
                MessageBox.Show(this, "Опишите проблему или требуемую работу.", "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                descriptionBox.Focus();
                return;
            }
            if (requestNumber == 0 && equipmentRadio.Checked && equipmentBox.SelectedIndex < 0)
            {
                MessageBox.Show(this, "Выберите оборудование из справочника.", "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                equipmentBox.Focus();
                return;
            }
            if (requestNumber == 0 && softwareRadio.Checked && softwareNameBox.SelectedIndex < 0)
            {
                MessageBox.Show(this, "Выберите программу из списка.", "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                softwareNameBox.Focus();
                return;
            }
            try
            {
                UseWaitCursor = true;
                SupportRequestDB db = new SupportRequestDB();
                SupportRequest.RequestPriority priority = (SupportRequest.RequestPriority)priorityBox.SelectedIndex;
                if (requestNumber == 0)
                {
                    Client? client = new ClientDB().GetClient(clientId);
                    if (client == null) throw new InvalidOperationException("Сотрудник не найден.");
                    SupportRequest request;
                    if (equipmentRadio.Checked)
                        request = new EquipmentRequest(descriptionBox.Text, priority, equipmentList[equipmentBox.SelectedIndex]);
                    else
                        request = new SoftwareRequest(descriptionBox.Text, priority, softwareNameBox.Text, (SoftwareRequest.SoftwareAction)actionBox.SelectedIndex);
                    request.Client = client;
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
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Ui.ErrorText(ex), "Не удалось выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            finally { UseWaitCursor = false; }
            MessageBox.Show(this, $"Заявка №{requestNumber} сохранена.", "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
