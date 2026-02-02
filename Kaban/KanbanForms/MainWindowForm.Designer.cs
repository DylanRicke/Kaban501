
namespace KanbanForms
{
    partial class MainWindowForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            NewButton = new Button();
            EditButton = new Button();
            ToDoListBox = new ListBox();
            WorkingOnListBox = new ListBox();
            DoneListBox = new ListBox();
            DeleteButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label1.Location = new Point(33, 78);
            label1.Name = "label1";
            label1.Size = new Size(250, 43);
            label1.TabIndex = 2;
            label1.Text = "To Do";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label2.Location = new Point(311, 78);
            label2.Name = "label2";
            label2.Size = new Size(250, 43);
            label2.TabIndex = 7;
            label2.Text = "Working On";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label3.Location = new Point(589, 78);
            label3.Name = "label3";
            label3.Size = new Size(250, 43);
            label3.TabIndex = 8;
            label3.Text = "Done";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label4.Location = new Point(33, 9);
            label4.Name = "label4";
            label4.Size = new Size(806, 46);
            label4.TabIndex = 9;
            label4.Text = "My KanBan";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // NewButton
            // 
            NewButton.Location = new Point(33, 427);
            NewButton.Name = "NewButton";
            NewButton.Size = new Size(109, 44);
            NewButton.TabIndex = 10;
            NewButton.Text = "New";
            NewButton.UseVisualStyleBackColor = true;
            NewButton.Click += NewButton_Click;
            // 
            // EditButton
            // 
            EditButton.Enabled = false;
            EditButton.Location = new Point(196, 427);
            EditButton.Name = "EditButton";
            EditButton.Size = new Size(109, 44);
            EditButton.TabIndex = 11;
            EditButton.Text = "Edit";
            EditButton.UseVisualStyleBackColor = true;
            EditButton.Click += EditButton_Click;
            // 
            // ToDoListBox
            // 
            ToDoListBox.BackColor = Color.White;
            ToDoListBox.ForeColor = Color.Black;
            ToDoListBox.FormattingEnabled = true;
            ToDoListBox.Location = new Point(33, 124);
            ToDoListBox.Name = "ToDoListBox";
            ToDoListBox.Size = new Size(250, 224);
            ToDoListBox.TabIndex = 15;
            ToDoListBox.SelectedIndexChanged += ToDoListBox_SelectedIndexChanged;
            // 
            // WorkingOnListBox
            // 
            WorkingOnListBox.FormattingEnabled = true;
            WorkingOnListBox.Location = new Point(311, 124);
            WorkingOnListBox.Name = "WorkingOnListBox";
            WorkingOnListBox.Size = new Size(250, 224);
            WorkingOnListBox.TabIndex = 16;
            WorkingOnListBox.SelectedIndexChanged += WorkingOnListBox_SelectedIndexChanged;
            // 
            // DoneListBox
            // 
            DoneListBox.FormattingEnabled = true;
            DoneListBox.Location = new Point(589, 124);
            DoneListBox.Name = "DoneListBox";
            DoneListBox.Size = new Size(250, 224);
            DoneListBox.TabIndex = 17;
            DoneListBox.SelectedIndexChanged += DoneListBox_SelectedIndexChanged;
            // 
            // DeleteButton
            // 
            DeleteButton.Enabled = false;
            DeleteButton.Location = new Point(730, 427);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(109, 44);
            DeleteButton.TabIndex = 18;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = true;
            DeleteButton.Click += DeleteButton_Click;
            // 
            // MainWindowForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 503);
            Controls.Add(DeleteButton);
            Controls.Add(DoneListBox);
            Controls.Add(WorkingOnListBox);
            Controls.Add(ToDoListBox);
            Controls.Add(EditButton);
            Controls.Add(NewButton);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "MainWindowForm";
            Text = "MainWindow";

            ResumeLayout(false);
        }


        #endregion
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button NewButton;
        private Button EditButton;
        private ListBox ToDoListBox;
        private ListBox WorkingOnListBox;
        private ListBox DoneListBox;
        private Button DeleteButton;
    }
}
