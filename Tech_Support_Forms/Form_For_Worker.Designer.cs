namespace Tech_Support_Forms
{
    partial class Form_For_Worker
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewAllRequests = new DataGridView();
            richTextBoxInfo = new RichTextBox();
            buttonTake = new Button();
            buttonClose = new Button();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAllRequests).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewAllRequests
            // 
            dataGridViewAllRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAllRequests.Location = new Point(12, 25);
            dataGridViewAllRequests.Name = "dataGridViewAllRequests";
            dataGridViewAllRequests.Size = new Size(369, 259);
            dataGridViewAllRequests.TabIndex = 0;
            // 
            // richTextBoxInfo
            // 
            richTextBoxInfo.Location = new Point(400, 25);
            richTextBoxInfo.Name = "richTextBoxInfo";
            richTextBoxInfo.ReadOnly = true;
            richTextBoxInfo.Size = new Size(324, 191);
            richTextBoxInfo.TabIndex = 1;
            richTextBoxInfo.Text = "";
            // 
            // buttonTake
            // 
            buttonTake.Location = new Point(400, 237);
            buttonTake.Name = "buttonTake";
            buttonTake.Size = new Size(148, 47);
            buttonTake.TabIndex = 2;
            buttonTake.Text = "Взяь в работу";
            buttonTake.UseVisualStyleBackColor = true;
            buttonTake.Click += buttonTake_Click;
            // 
            // buttonClose
            // 
            buttonClose.Location = new Point(576, 237);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(148, 47);
            buttonClose.TabIndex = 3;
            buttonClose.Text = "Закрыть заявку";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 7);
            label1.Name = "label1";
            label1.Size = new Size(71, 15);
            label1.TabIndex = 4;
            label1.Text = "Мои заявки";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(400, 9);
            label2.Name = "label2";
            label2.Size = new Size(129, 15);
            label2.TabIndex = 5;
            label2.Text = "Информация о заявке";
            // 
            // Form_For_Worker
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(738, 304);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonClose);
            Controls.Add(buttonTake);
            Controls.Add(richTextBoxInfo);
            Controls.Add(dataGridViewAllRequests);
            Name = "Form_For_Worker";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewAllRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewAllRequests;
        private RichTextBox richTextBoxInfo;
        private Button buttonTake;
        private Button buttonClose;
        private Label label1;
        private Label label2;
    }
}
