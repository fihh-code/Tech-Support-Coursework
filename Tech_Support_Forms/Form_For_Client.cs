using System;
using System.Windows.Forms;
using Tech_Support_Library;

namespace Forms_Sup
{
    public partial class Form_For_Client : Form
    {
        public static List<SupportRequest> Requests { get; } = new List<SupportRequest>();

        public Form_For_Client()
        {
            InitializeComponent();
            buttonCreate.Click += buttonCreate_Click;
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxType.SelectedIndex == -1 || comboBoxPriority.SelectedIndex == -1)
                {
                    MessageBox.Show("Выберите тип заявки и приоритет");
                    return;
                }

                if (comboBoxType.SelectedIndex == 1 && comboBoxSoftwareAction.SelectedIndex == -1)
                {
                    MessageBox.Show("Выберите вид работы с программой");
                    return;
                }
                SupportRequest request;
                SupportRequest.RequestPriority priority = (SupportRequest.RequestPriority)comboBoxPriority.SelectedIndex;

                if (comboBoxType.SelectedIndex == 0)
                {
                    Equipment equipment = new Equipment(textBoxInventoryNumber.Text, textBoxEquipmentName.Text, textBoxLocation.Text);

                    request = new EquipmentRequest(richTextBoxDescription.Text, priority, equipment);
                }
                else
                {
                    SoftwareRequest.SoftwareAction action = (SoftwareRequest.SoftwareAction)comboBoxSoftwareAction.SelectedIndex;

                    request = new SoftwareRequest(richTextBoxDescription.Text, priority, textBoxSoftwareName.Text, action);
                }


                Requests.Add(request);

                dataGridViewRequests.DataSource = null;
                dataGridViewRequests.DataSource = Requests;

                MessageBox.Show("Заявка успешно создана");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
