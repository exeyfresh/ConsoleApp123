namespace ConsoleApp99
{
    partial class PassangersView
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
            groupBox1 = new GroupBox();
            middleNameBox = new TextBox();
            lastNameBox = new TextBox();
            firstNameBox = new TextBox();
            dataGridView1 = new DataGridView();
            backButton = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox1.Location = new Point(446, 31);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(647, 45);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // middleNameBox
            // 
            middleNameBox.Location = new Point(879, 38);
            middleNameBox.Margin = new Padding(5);
            middleNameBox.Name = "middleNameBox";
            middleNameBox.PlaceholderText = "Отчество";
            middleNameBox.Size = new Size(200, 30);
            middleNameBox.TabIndex = 9;
            // 
            // lastNameBox
            // 
            lastNameBox.Location = new Point(669, 38);
            lastNameBox.Margin = new Padding(5);
            lastNameBox.Name = "lastNameBox";
            lastNameBox.PlaceholderText = "Фамилия";
            lastNameBox.Size = new Size(200, 30);
            lastNameBox.TabIndex = 7;
            // 
            // firstNameBox
            // 
            firstNameBox.Location = new Point(459, 38);
            firstNameBox.Margin = new Padding(5);
            firstNameBox.Name = "firstNameBox";
            firstNameBox.PlaceholderText = "Имя";
            firstNameBox.Size = new Size(200, 30);
            firstNameBox.TabIndex = 5;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 76);
            dataGridView1.Margin = new Padding(6, 3, 3, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1397, 765);
            dataGridView1.TabIndex = 1;
            // 
            // backButton
            // 
            backButton.Location = new Point(12, 40);
            backButton.Name = "backButton";
            backButton.Size = new Size(144, 30);
            backButton.TabIndex = 3;
            backButton.Text = "Назад";
            backButton.UseVisualStyleBackColor = true;
            backButton.Click += backButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(727, 5);
            label1.Name = "label1";
            label1.Size = new Size(89, 23);
            label1.TabIndex = 13;
            label1.Text = "Фильтры";
            // 
            // PassangersView
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1424, 861);
            Controls.Add(label1);
            Controls.Add(middleNameBox);
            Controls.Add(backButton);
            Controls.Add(dataGridView1);
            Controls.Add(lastNameBox);
            Controls.Add(firstNameBox);
            Controls.Add(groupBox1);
            Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MinimizeBox = false;
            MinimumSize = new Size(1440, 900);
            Name = "PassangersView";
            Text = "PassangersView";
            FormClosing += PassangersView_FormClosing;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView dataGridView1;
        private Button backButton;
        private TextBox firstNameBox;
        private TextBox middleNameBox;
        private TextBox lastNameBox;
        private Label label1;
    }
}