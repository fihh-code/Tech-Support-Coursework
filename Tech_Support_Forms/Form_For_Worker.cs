using Forms_Sup;
using Tech_Support_Library;

namespace Tech_Support_Forms
{
    public partial class Form_For_Worker : Form
    {
        public Form_For_Worker()
        {
            InitializeComponent();
            dataGridViewAllRequests.SelectionChanged += dataGridViewAllRequests_SelectionChanged;
            dataGridViewAllRequests.AutoGenerateColumns = false;
            this.Activated += Form_For_Worker_Activated;
        }
        private void Form_For_Worker_Activated(object sender, EventArgs e)
        {
            ShowRequests(Form_For_Client.Requests);
        }
        public void ShowRequests(List<SupportRequest> requests)
        {
            dataGridViewAllRequests.DataSource = null;
            dataGridViewAllRequests.DataSource = requests;
        }

        private void buttonTake_Click(object sender, EventArgs e)
        {
            if (dataGridViewAllRequests.CurrentRow?.DataBoundItem is not SupportRequest request)
            {
                MessageBox.Show("Выберите заявку");
                return;
            }

            if (request.Status == SupportRequest.RequestStatus.Closed)
            {
                MessageBox.Show("Заявка уже закрыта");
                return;
            }

            request.ChangeStatus(SupportRequest.RequestStatus.InProgress);
            dataGridViewAllRequests.Refresh();
            richTextBoxInfo.Text = request.GetInfo();
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            if (dataGridViewAllRequests.CurrentRow?.DataBoundItem is not SupportRequest request)
            {
                MessageBox.Show("Выберите заявку");
                return;
            }

            if (request.Status != SupportRequest.RequestStatus.InProgress)
            {
                MessageBox.Show("Сначала возьмите заявку в работу");
                return;
            }

            request.ChangeStatus(SupportRequest.RequestStatus.Closed);
            dataGridViewAllRequests.Refresh();
            richTextBoxInfo.Text = request.GetInfo();
        }
        private void dataGridViewAllRequests_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewAllRequests.CurrentRow?.DataBoundItem is SupportRequest request)
            {
                richTextBoxInfo.Text = request.GetInfo();
            }
            else
            {
                richTextBoxInfo.Clear();
            }
        }
    }
}
