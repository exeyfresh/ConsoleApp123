namespace ConsoleApp99
{
    partial class TripsView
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
            timeInBox = new TextBox();
            timeOutBox = new TextBox();
            toTownBox = new TextBox();
            fromTownBox = new TextBox();
            companyBox = new ComboBox();
            dataGridView1 = new DataGridView();
            backButton = new Button();
            addButton = new Button();
            editButton = new Button();
            deleteButton = new Button();
            viewPassangers = new Button();
            adminPanel = new GroupBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            adminPanel.SuspendLayout();
            SuspendLayout();
            // 
            // timeInBox
            // 
            timeInBox.Location = new Point(1146, 44);
            timeInBox.Margin = new Padding(5);
            timeInBox.Name = "timeInBox";
            timeInBox.PlaceholderText = "Дата прибытия";
            timeInBox.Size = new Size(264, 30);
            timeInBox.TabIndex = 11;
            // 
            // timeOutBox
            // 
            timeOutBox.Location = new Point(914, 44);
            timeOutBox.Margin = new Padding(5);
            timeOutBox.Name = "timeOutBox";
            timeOutBox.PlaceholderText = "Дата вылета";
            timeOutBox.Size = new Size(222, 30);
            timeOutBox.TabIndex = 9;
            // 
            // toTownBox
            // 
            toTownBox.Location = new Point(707, 44);
            toTownBox.Margin = new Padding(5);
            toTownBox.Name = "toTownBox";
            toTownBox.PlaceholderText = "Город прибытия";
            toTownBox.Size = new Size(197, 30);
            toTownBox.TabIndex = 7;
            // 
            // fromTownBox
            // 
            fromTownBox.Location = new Point(472, 44);
            fromTownBox.Margin = new Padding(5);
            fromTownBox.Name = "fromTownBox";
            fromTownBox.PlaceholderText = "Город отправления";
            fromTownBox.Size = new Size(225, 30);
            fromTownBox.TabIndex = 5;
            // 
            // companyBox
            // 
            companyBox.FormattingEnabled = true;
            companyBox.Location = new Point(238, 43);
            companyBox.Margin = new Padding(5, 5, 3, 3);
            companyBox.Name = "companyBox";
            companyBox.Size = new Size(226, 31);
            companyBox.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(238, 80);
            dataGridView1.Margin = new Padding(6, 3, 3, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1174, 792);
            dataGridView1.TabIndex = 1;
            // 
            // backButton
            // 
            backButton.Location = new Point(18, 38);
            backButton.Name = "backButton";
            backButton.Size = new Size(82, 32);
            backButton.TabIndex = 3;
            backButton.Text = "Назад";
            backButton.UseVisualStyleBackColor = true;
            backButton.Click += backButton_Click;
            // 
            // addButton
            // 
            addButton.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            addButton.Location = new Point(6, 32);
            addButton.Margin = new Padding(3, 10, 3, 3);
            addButton.Name = "addButton";
            addButton.Size = new Size(200, 40);
            addButton.TabIndex = 4;
            addButton.Text = "Добавить";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // editButton
            // 
            editButton.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            editButton.Location = new Point(8, 90);
            editButton.Margin = new Padding(3, 15, 3, 3);
            editButton.Name = "editButton";
            editButton.Size = new Size(200, 40);
            editButton.TabIndex = 5;
            editButton.Text = "Изменить";
            editButton.UseVisualStyleBackColor = true;
            editButton.Click += editButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            deleteButton.Location = new Point(8, 148);
            deleteButton.Margin = new Padding(3, 15, 3, 3);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(200, 40);
            deleteButton.TabIndex = 6;
            deleteButton.Text = "Удалить";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // viewPassangers
            // 
            viewPassangers.Location = new Point(18, 340);
            viewPassangers.Name = "viewPassangers";
            viewPassangers.Size = new Size(200, 60);
            viewPassangers.TabIndex = 7;
            viewPassangers.Text = "Просмотр списка пассажиров";
            viewPassangers.UseVisualStyleBackColor = true;
            viewPassangers.Click += viewPassangers_Click;
            // 
            // adminPanel
            // 
            adminPanel.Controls.Add(addButton);
            adminPanel.Controls.Add(editButton);
            adminPanel.Controls.Add(deleteButton);
            adminPanel.Location = new Point(12, 80);
            adminPanel.Name = "adminPanel";
            adminPanel.Size = new Size(215, 216);
            adminPanel.TabIndex = 8;
            adminPanel.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(779, 9);
            label1.Name = "label1";
            label1.Size = new Size(89, 23);
            label1.TabIndex = 12;
            label1.Text = "Фильтры";
            // 
            // TripsView
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1424, 861);
            Controls.Add(label1);
            Controls.Add(timeInBox);
            Controls.Add(adminPanel);
            Controls.Add(viewPassangers);
            Controls.Add(timeOutBox);
            Controls.Add(backButton);
            Controls.Add(dataGridView1);
            Controls.Add(toTownBox);
            Controls.Add(companyBox);
            Controls.Add(fromTownBox);
            Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MinimizeBox = false;
            MinimumSize = new Size(1280, 720);
            Name = "TripsView";
            Text = "TripsView";
            FormClosing += TripsView_FormClosing;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            adminPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dataGridView1;
        private Button backButton;
        private ComboBox companyBox;
        private TextBox fromTownBox;
        private TextBox timeInBox;
        private TextBox timeOutBox;
        private TextBox toTownBox;
        private Button addButton;
        private Button editButton;
        private Button deleteButton;
        private Button viewPassangers;
        private GroupBox adminPanel;
        private Label label1;
    }
}