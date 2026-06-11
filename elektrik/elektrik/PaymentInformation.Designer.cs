namespace elektrik
{
    partial class PaymentInformation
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
            txtID = new TextBox();
            label12 = new Label();
            txtCCN = new TextBox();
            txtname = new TextBox();
            txtCustomerID = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtED = new TextBox();
            label4 = new Label();
            txtCVV = new TextBox();
            label5 = new Label();
            dataGridView1 = new DataGridView();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            button5 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtID
            // 
            txtID.Location = new Point(252, 149);
            txtID.Name = "txtID";
            txtID.Size = new Size(100, 23);
            txtID.TabIndex = 37;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(30, 157);
            label12.Name = "label12";
            label12.Size = new Size(18, 15);
            label12.TabIndex = 36;
            label12.Text = "ID";
            // 
            // txtCCN
            // 
            txtCCN.Location = new Point(252, 264);
            txtCCN.Name = "txtCCN";
            txtCCN.Size = new Size(100, 23);
            txtCCN.TabIndex = 35;
            // 
            // txtname
            // 
            txtname.Location = new Point(252, 226);
            txtname.Name = "txtname";
            txtname.Size = new Size(100, 23);
            txtname.TabIndex = 34;
            // 
            // txtCustomerID
            // 
            txtCustomerID.Location = new Point(252, 185);
            txtCustomerID.Name = "txtCustomerID";
            txtCustomerID.Size = new Size(100, 23);
            txtCustomerID.TabIndex = 33;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 267);
            label3.Name = "label3";
            label3.Size = new Size(114, 15);
            label3.TabIndex = 32;
            label3.Text = "Credit Card Number";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 229);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 31;
            label2.Text = "Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 193);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 30;
            label1.Text = "CustomerID";
            // 
            // txtED
            // 
            txtED.Location = new Point(252, 302);
            txtED.Name = "txtED";
            txtED.Size = new Size(100, 23);
            txtED.TabIndex = 39;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(31, 305);
            label4.Name = "label4";
            label4.Size = new Size(87, 15);
            label4.TabIndex = 38;
            label4.Text = "Expiration Date";
            // 
            // txtCVV
            // 
            txtCVV.Location = new Point(252, 343);
            txtCVV.Name = "txtCVV";
            txtCVV.Size = new Size(100, 23);
            txtCVV.TabIndex = 41;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(31, 346);
            label5.Name = "label5";
            label5.Size = new Size(29, 15);
            label5.TabIndex = 40;
            label5.Text = "CVV";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(429, 33);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(338, 328);
            dataGridView1.TabIndex = 42;
            // 
            // button4
            // 
            button4.Location = new Point(692, 386);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 46;
            button4.Text = "Show";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Location = new Point(233, 88);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 45;
            button3.Text = "Update";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(127, 88);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 44;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(24, 88);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 43;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button5
            // 
            button5.Location = new Point(24, 415);
            button5.Name = "button5";
            button5.Size = new Size(75, 23);
            button5.TabIndex = 47;
            button5.Text = "Return";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // PaymentInformation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(800, 450);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(txtCVV);
            Controls.Add(label5);
            Controls.Add(txtED);
            Controls.Add(label4);
            Controls.Add(txtID);
            Controls.Add(label12);
            Controls.Add(txtCCN);
            Controls.Add(txtname);
            Controls.Add(txtCustomerID);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "PaymentInformation";
            Text = "PaymentInformation";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtID;
        private Label label12;
        private TextBox txtCCN;
        private TextBox txtname;
        private TextBox txtCustomerID;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtED;
        private Label label4;
        private TextBox txtCVV;
        private Label label5;
        private DataGridView dataGridView1;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private Button button5;
    }
}