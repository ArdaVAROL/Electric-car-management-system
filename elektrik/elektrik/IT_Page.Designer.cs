namespace elektrik
{
    partial class IT_Page
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            button1 = new Button();
            txtReceiverID = new TextBox();
            label9 = new Label();
            txtMessage = new TextBox();
            label8 = new Label();
            button2 = new Button();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(28, 30);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(487, 150);
            dataGridView1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(440, 186);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 3;
            button1.Text = "Show";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtReceiverID
            // 
            txtReceiverID.Location = new Point(114, 281);
            txtReceiverID.Name = "txtReceiverID";
            txtReceiverID.Size = new Size(100, 23);
            txtReceiverID.TabIndex = 37;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(39, 289);
            label9.Name = "label9";
            label9.Size = new Size(62, 15);
            label9.TabIndex = 36;
            label9.Text = "ReceiverID";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(114, 328);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(329, 69);
            txtMessage.TabIndex = 35;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(39, 336);
            label8.Name = "label8";
            label8.Size = new Size(53, 15);
            label8.TabIndex = 34;
            label8.Text = "Message";
            // 
            // button2
            // 
            button2.Location = new Point(368, 415);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 39;
            button2.Text = "Sent";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(17, 415);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 40;
            button3.Text = "Return";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // IT_Page
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(544, 450);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(txtReceiverID);
            Controls.Add(label9);
            Controls.Add(txtMessage);
            Controls.Add(label8);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Name = "IT_Page";
            Text = "IT_Page";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button button1;
        private TextBox txtReceiverID;
        private Label label9;
        private TextBox txtMessage;
        private Label label8;
        private Button button2;
        private Button button3;
    }
}