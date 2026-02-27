namespace KanbanMVC
{
    partial class AddEditView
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            DateBox = new DateTimePicker();
            ResourceBox = new TextBox();
            ActivityBox = new TextBox();
            StatusBox = new ComboBox();
            label4 = new Label();
            CancelButton = new Button();
            OkButton = new Button();
            label6 = new Label();
            PriorityBox = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(75, 65);
            label1.Name = "label1";
            label1.Size = new Size(73, 25);
            label1.TabIndex = 0;
            label1.Text = "Activity";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(52, 122);
            label2.Name = "label2";
            label2.Size = new Size(96, 25);
            label2.TabIndex = 1;
            label2.Text = "Resources";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(30, 262);
            label3.Name = "label3";
            label3.Size = new Size(118, 25);
            label3.TabIndex = 2;
            label3.Text = "Complete By";
            // 
            // DateBox
            // 
            DateBox.Location = new Point(175, 262);
            DateBox.Name = "DateBox";
            DateBox.Size = new Size(255, 27);
            DateBox.TabIndex = 3;
            // 
            // ResourceBox
            // 
            ResourceBox.Location = new Point(175, 122);
            ResourceBox.Multiline = true;
            ResourceBox.Name = "ResourceBox";
            ResourceBox.Size = new Size(255, 90);
            ResourceBox.TabIndex = 4;
            // 
            // ActivityBox
            // 
            ActivityBox.Location = new Point(175, 63);
            ActivityBox.Name = "ActivityBox";
            ActivityBox.Size = new Size(255, 27);
            ActivityBox.TabIndex = 5;
            // 
            // StatusBox
            // 
            StatusBox.FormattingEnabled = true;
            StatusBox.Items.AddRange(new object[] { "ToDo", "WorkingOn", "Done" });
            StatusBox.Location = new Point(487, 66);
            StatusBox.MaxDropDownItems = 3;
            StatusBox.Name = "StatusBox";
            StatusBox.Size = new Size(122, 28);
            StatusBox.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.Location = new Point(487, 24);
            label4.Name = "label4";
            label4.Size = new Size(62, 25);
            label4.TabIndex = 8;
            label4.Text = "Status";
            // 
            // CancelButton
            // 
            CancelButton.Location = new Point(30, 328);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(94, 29);
            CancelButton.TabIndex = 9;
            CancelButton.Text = "Cancel";
            CancelButton.UseVisualStyleBackColor = true;
            CancelButton.Click += CancelButton_Click;
            // 
            // OkButton
            // 
            OkButton.Location = new Point(515, 328);
            OkButton.Name = "OkButton";
            OkButton.Size = new Size(94, 29);
            OkButton.TabIndex = 10;
            OkButton.Text = "Ok";
            OkButton.UseVisualStyleBackColor = true;
            OkButton.Click += OkButton_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F);
            label6.Location = new Point(487, 122);
            label6.Name = "label6";
            label6.Size = new Size(73, 25);
            label6.TabIndex = 11;
            label6.Text = "Priority";
            // 
            // PriorityBox
            // 
            PriorityBox.FormattingEnabled = true;
            PriorityBox.Items.AddRange(new object[] { "0 ", "1", "2" });
            PriorityBox.Location = new Point(490, 154);
            PriorityBox.Name = "PriorityBox";
            PriorityBox.Size = new Size(70, 28);
            PriorityBox.TabIndex = 12;
            // 
            // AddEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(630, 386);
            Controls.Add(PriorityBox);
            Controls.Add(label6);
            Controls.Add(OkButton);
            Controls.Add(CancelButton);
            Controls.Add(label4);
            Controls.Add(StatusBox);
            Controls.Add(ActivityBox);
            Controls.Add(ResourceBox);
            Controls.Add(DateBox);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9F);
            Name = "AddEdit";
            Text = "AddEdit";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private DateTimePicker DateBox;
        private TextBox ResourceBox;
        private TextBox ActivityBox;
        private ComboBox StatusBox;
        private Label label4;
        private Button CancelButton;
        private Button OkButton;
        private Label label6;
        private ComboBox PriorityBox;
    }
}