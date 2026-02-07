namespace Enrollment
{
    partial class Enrollment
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
            this.EnrollmentEntryLabel = new System.Windows.Forms.Label();
            this.IdNumberLabel = new System.Windows.Forms.Label();
            this.StudentInfoGroupBox = new System.Windows.Forms.GroupBox();
            this.YearLabel2 = new System.Windows.Forms.Label();
            this.CourseLabel2 = new System.Windows.Forms.Label();
            this.NameLabel2 = new System.Windows.Forms.Label();
            this.IDNumberTextBox = new System.Windows.Forms.TextBox();
            this.YearLabel = new System.Windows.Forms.Label();
            this.NameLabel = new System.Windows.Forms.Label();
            this.CourseLabel = new System.Windows.Forms.Label();
            this.EdpCodeLabel = new System.Windows.Forms.Label();
            this.EDPCodeTextBox = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.EDPCodeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SubjectCodeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StartTimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EndTimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DaysColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RoomColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UnitsColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.DateLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TotalUnitsLabel = new System.Windows.Forms.Label();
            this.SaveButton = new System.Windows.Forms.Button();
            this.BackButton = new System.Windows.Forms.Button();
            this.CancelButton = new System.Windows.Forms.Button();
            this.StudentInfoGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // EnrollmentEntryLabel
            // 
            this.EnrollmentEntryLabel.AutoSize = true;
            this.EnrollmentEntryLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EnrollmentEntryLabel.Location = new System.Drawing.Point(422, 25);
            this.EnrollmentEntryLabel.Name = "EnrollmentEntryLabel";
            this.EnrollmentEntryLabel.Size = new System.Drawing.Size(378, 55);
            this.EnrollmentEntryLabel.TabIndex = 0;
            this.EnrollmentEntryLabel.Text = "Enrollment Entry";
            // 
            // IdNumberLabel
            // 
            this.IdNumberLabel.AutoSize = true;
            this.IdNumberLabel.Location = new System.Drawing.Point(27, 30);
            this.IdNumberLabel.Name = "IdNumberLabel";
            this.IdNumberLabel.Size = new System.Drawing.Size(58, 13);
            this.IdNumberLabel.TabIndex = 1;
            this.IdNumberLabel.Text = "ID Number";
            // 
            // StudentInfoGroupBox
            // 
            this.StudentInfoGroupBox.Controls.Add(this.YearLabel2);
            this.StudentInfoGroupBox.Controls.Add(this.CourseLabel2);
            this.StudentInfoGroupBox.Controls.Add(this.NameLabel2);
            this.StudentInfoGroupBox.Controls.Add(this.IDNumberTextBox);
            this.StudentInfoGroupBox.Controls.Add(this.YearLabel);
            this.StudentInfoGroupBox.Controls.Add(this.NameLabel);
            this.StudentInfoGroupBox.Controls.Add(this.CourseLabel);
            this.StudentInfoGroupBox.Controls.Add(this.IdNumberLabel);
            this.StudentInfoGroupBox.Location = new System.Drawing.Point(324, 104);
            this.StudentInfoGroupBox.Name = "StudentInfoGroupBox";
            this.StudentInfoGroupBox.Size = new System.Drawing.Size(501, 189);
            this.StudentInfoGroupBox.TabIndex = 2;
            this.StudentInfoGroupBox.TabStop = false;
            this.StudentInfoGroupBox.Text = " Student Info";
            // 
            // YearLabel2
            // 
            this.YearLabel2.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.YearLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.YearLabel2.Location = new System.Drawing.Point(307, 127);
            this.YearLabel2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.YearLabel2.Name = "YearLabel2";
            this.YearLabel2.Size = new System.Drawing.Size(150, 24);
            this.YearLabel2.TabIndex = 12;
            // 
            // CourseLabel2
            // 
            this.CourseLabel2.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.CourseLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.CourseLabel2.Location = new System.Drawing.Point(131, 127);
            this.CourseLabel2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.CourseLabel2.Name = "CourseLabel2";
            this.CourseLabel2.Size = new System.Drawing.Size(139, 24);
            this.CourseLabel2.TabIndex = 11;
            // 
            // NameLabel2
            // 
            this.NameLabel2.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.NameLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.NameLabel2.Location = new System.Drawing.Point(131, 76);
            this.NameLabel2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.NameLabel2.Name = "NameLabel2";
            this.NameLabel2.Size = new System.Drawing.Size(150, 24);
            this.NameLabel2.TabIndex = 10;
            // 
            // IDNumberTextBox
            // 
            this.IDNumberTextBox.Location = new System.Drawing.Point(131, 27);
            this.IDNumberTextBox.Name = "IDNumberTextBox";
            this.IDNumberTextBox.Size = new System.Drawing.Size(100, 20);
            this.IDNumberTextBox.TabIndex = 6;
            this.IDNumberTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.IDNumberTextBox_KeyPress);
            // 
            // YearLabel
            // 
            this.YearLabel.AutoSize = true;
            this.YearLabel.Location = new System.Drawing.Point(273, 134);
            this.YearLabel.Name = "YearLabel";
            this.YearLabel.Size = new System.Drawing.Size(29, 13);
            this.YearLabel.TabIndex = 5;
            this.YearLabel.Text = "Year";
            // 
            // NameLabel
            // 
            this.NameLabel.AutoSize = true;
            this.NameLabel.Location = new System.Drawing.Point(27, 76);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.Size = new System.Drawing.Size(35, 13);
            this.NameLabel.TabIndex = 3;
            this.NameLabel.Text = "Name";
            // 
            // CourseLabel
            // 
            this.CourseLabel.AutoSize = true;
            this.CourseLabel.Location = new System.Drawing.Point(27, 134);
            this.CourseLabel.Name = "CourseLabel";
            this.CourseLabel.Size = new System.Drawing.Size(40, 13);
            this.CourseLabel.TabIndex = 2;
            this.CourseLabel.Text = "Course";
            // 
            // EdpCodeLabel
            // 
            this.EdpCodeLabel.AutoSize = true;
            this.EdpCodeLabel.Location = new System.Drawing.Point(410, 316);
            this.EdpCodeLabel.Name = "EdpCodeLabel";
            this.EdpCodeLabel.Size = new System.Drawing.Size(57, 13);
            this.EdpCodeLabel.TabIndex = 3;
            this.EdpCodeLabel.Text = "EDP Code";
            // 
            // EDPCodeTextBox
            // 
            this.EDPCodeTextBox.Location = new System.Drawing.Point(505, 313);
            this.EDPCodeTextBox.Name = "EDPCodeTextBox";
            this.EDPCodeTextBox.Size = new System.Drawing.Size(100, 20);
            this.EDPCodeTextBox.TabIndex = 9;
            this.EDPCodeTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.EDPCodeTextBox_KeyPress);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.EDPCodeColumn,
            this.SubjectCodeColumn,
            this.StartTimeColumn,
            this.EndTimeColumn,
            this.DaysColumn,
            this.RoomColumn,
            this.UnitsColumn});
            this.dataGridView1.Location = new System.Drawing.Point(273, 354);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.Size = new System.Drawing.Size(746, 150);
            this.dataGridView1.TabIndex = 10;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // EDPCodeColumn
            // 
            this.EDPCodeColumn.HeaderText = "EDP Code";
            this.EDPCodeColumn.MinimumWidth = 8;
            this.EDPCodeColumn.Name = "EDPCodeColumn";
            this.EDPCodeColumn.Width = 150;
            // 
            // SubjectCodeColumn
            // 
            this.SubjectCodeColumn.HeaderText = "Subject Code";
            this.SubjectCodeColumn.MinimumWidth = 8;
            this.SubjectCodeColumn.Name = "SubjectCodeColumn";
            this.SubjectCodeColumn.Width = 150;
            // 
            // StartTimeColumn
            // 
            this.StartTimeColumn.HeaderText = "Start Time";
            this.StartTimeColumn.MinimumWidth = 8;
            this.StartTimeColumn.Name = "StartTimeColumn";
            this.StartTimeColumn.Width = 150;
            // 
            // EndTimeColumn
            // 
            this.EndTimeColumn.HeaderText = "End Time";
            this.EndTimeColumn.MinimumWidth = 8;
            this.EndTimeColumn.Name = "EndTimeColumn";
            this.EndTimeColumn.Width = 150;
            // 
            // DaysColumn
            // 
            this.DaysColumn.HeaderText = "Days";
            this.DaysColumn.MinimumWidth = 8;
            this.DaysColumn.Name = "DaysColumn";
            this.DaysColumn.Width = 150;
            // 
            // RoomColumn
            // 
            this.RoomColumn.HeaderText = "Room";
            this.RoomColumn.MinimumWidth = 8;
            this.RoomColumn.Name = "RoomColumn";
            this.RoomColumn.Width = 150;
            // 
            // UnitsColumn
            // 
            this.UnitsColumn.HeaderText = "Units";
            this.UnitsColumn.MinimumWidth = 8;
            this.UnitsColumn.Name = "UnitsColumn";
            this.UnitsColumn.Width = 150;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(556, 547);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker1.TabIndex = 11;
            // 
            // DateLabel
            // 
            this.DateLabel.AutoSize = true;
            this.DateLabel.Location = new System.Drawing.Point(473, 554);
            this.DateLabel.Name = "DateLabel";
            this.DateLabel.Size = new System.Drawing.Size(30, 13);
            this.DateLabel.TabIndex = 12;
            this.DateLabel.Text = "Date";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(854, 554);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Total Units";
            // 
            // TotalUnitsLabel
            // 
            this.TotalUnitsLabel.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.TotalUnitsLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.TotalUnitsLabel.Location = new System.Drawing.Point(931, 547);
            this.TotalUnitsLabel.Name = "TotalUnitsLabel";
            this.TotalUnitsLabel.Size = new System.Drawing.Size(79, 20);
            this.TotalUnitsLabel.TabIndex = 14;
            // 
            // SaveButton
            // 
            this.SaveButton.Location = new System.Drawing.Point(609, 590);
            this.SaveButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(61, 28);
            this.SaveButton.TabIndex = 15;
            this.SaveButton.Text = "Save";
            this.SaveButton.UseVisualStyleBackColor = true;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // BackButton
            // 
            this.BackButton.Location = new System.Drawing.Point(1012, 15);
            this.BackButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BackButton.Name = "BackButton";
            this.BackButton.Size = new System.Drawing.Size(77, 23);
            this.BackButton.TabIndex = 50;
            this.BackButton.Text = "Back";
            this.BackButton.UseVisualStyleBackColor = true;
            this.BackButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // CancelButton
            // 
            this.CancelButton.Location = new System.Drawing.Point(720, 590);
            this.CancelButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(60, 28);
            this.CancelButton.TabIndex = 51;
            this.CancelButton.Text = "Cancel";
            this.CancelButton.UseVisualStyleBackColor = true;
            this.CancelButton.Click += new System.EventHandler(this.CancelButton_Click);
            // 
            // Enrollment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1253, 636);
            this.Controls.Add(this.CancelButton);
            this.Controls.Add(this.BackButton);
            this.Controls.Add(this.SaveButton);
            this.Controls.Add(this.TotalUnitsLabel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.DateLabel);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.EDPCodeTextBox);
            this.Controls.Add(this.EdpCodeLabel);
            this.Controls.Add(this.StudentInfoGroupBox);
            this.Controls.Add(this.EnrollmentEntryLabel);
            this.Name = "Enrollment";
            this.Text = "Enrollment";
            this.StudentInfoGroupBox.ResumeLayout(false);
            this.StudentInfoGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label EnrollmentEntryLabel;
        private System.Windows.Forms.Label IdNumberLabel;
        private System.Windows.Forms.GroupBox StudentInfoGroupBox;
        private System.Windows.Forms.TextBox IDNumberTextBox;
        private System.Windows.Forms.Label YearLabel;
        private System.Windows.Forms.Label NameLabel;
        private System.Windows.Forms.Label CourseLabel;
        private System.Windows.Forms.Label EdpCodeLabel;
        private System.Windows.Forms.TextBox EDPCodeTextBox;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn EDPCodeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubjectCodeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn StartTimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn EndTimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DaysColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RoomColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn UnitsColumn;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label DateLabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label TotalUnitsLabel;
        private System.Windows.Forms.Label YearLabel2;
        private System.Windows.Forms.Label CourseLabel2;
        private System.Windows.Forms.Label NameLabel2;
        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.Button BackButton;
        private System.Windows.Forms.Button CancelButton;
    }
}