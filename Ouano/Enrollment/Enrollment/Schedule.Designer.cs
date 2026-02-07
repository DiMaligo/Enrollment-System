namespace Enrollment
{
    partial class Schedule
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
            this.CancelButton = new System.Windows.Forms.Button();
            this.SaveButton = new System.Windows.Forms.Button();
            this.AMComboBox = new System.Windows.Forms.ComboBox();
            this.DescriptionLabel2 = new System.Windows.Forms.Label();
            this.SchoolYearTextBox = new System.Windows.Forms.TextBox();
            this.RoomTextBox = new System.Windows.Forms.TextBox();
            this.SectionTextBox = new System.Windows.Forms.TextBox();
            this.DaysTextBox = new System.Windows.Forms.TextBox();
            this.SubjectCodeTextBox = new System.Windows.Forms.TextBox();
            this.EDPCodeTextBox = new System.Windows.Forms.TextBox();
            this.AmPmLabel = new System.Windows.Forms.Label();
            this.SchoolYearLabel = new System.Windows.Forms.Label();
            this.RoomLabel = new System.Windows.Forms.Label();
            this.SectionLabel = new System.Windows.Forms.Label();
            this.DaysLabel = new System.Windows.Forms.Label();
            this.TimeEndLabel = new System.Windows.Forms.Label();
            this.TimeStartLabel = new System.Windows.Forms.Label();
            this.DescriptionLabel = new System.Windows.Forms.Label();
            this.SubjectCodeLabel = new System.Windows.Forms.Label();
            this.EdpCodeLabel = new System.Windows.Forms.Label();
            this.SubjectScheduleLabel = new System.Windows.Forms.Label();
            this.StartTimePicker = new System.Windows.Forms.DateTimePicker();
            this.EndTimePicker = new System.Windows.Forms.DateTimePicker();
            this.BackButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // CancelButton
            // 
            this.CancelButton.Location = new System.Drawing.Point(733, 450);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(75, 23);
            this.CancelButton.TabIndex = 46;
            this.CancelButton.Text = "Cancel";
            this.CancelButton.UseVisualStyleBackColor = true;
            // 
            // SaveButton
            // 
            this.SaveButton.Location = new System.Drawing.Point(733, 411);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(75, 23);
            this.SaveButton.TabIndex = 45;
            this.SaveButton.Text = "Save";
            this.SaveButton.UseVisualStyleBackColor = true;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // AMComboBox
            // 
            this.AMComboBox.FormattingEnabled = true;
            this.AMComboBox.Items.AddRange(new object[] {
            "AM",
            "PM"});
            this.AMComboBox.Location = new System.Drawing.Point(842, 319);
            this.AMComboBox.Name = "AMComboBox";
            this.AMComboBox.Size = new System.Drawing.Size(121, 21);
            this.AMComboBox.TabIndex = 44;
            // 
            // DescriptionLabel2
            // 
            this.DescriptionLabel2.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.DescriptionLabel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.DescriptionLabel2.Location = new System.Drawing.Point(472, 262);
            this.DescriptionLabel2.Name = "DescriptionLabel2";
            this.DescriptionLabel2.Size = new System.Drawing.Size(260, 19);
            this.DescriptionLabel2.TabIndex = 43;
            this.DescriptionLabel2.Click += new System.EventHandler(this.DescriptionLabel2_Click);
            // 
            // SchoolYearTextBox
            // 
            this.SchoolYearTextBox.Location = new System.Drawing.Point(475, 521);
            this.SchoolYearTextBox.Name = "SchoolYearTextBox";
            this.SchoolYearTextBox.Size = new System.Drawing.Size(100, 20);
            this.SchoolYearTextBox.TabIndex = 42;
            // 
            // RoomTextBox
            // 
            this.RoomTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.RoomTextBox.Location = new System.Drawing.Point(475, 482);
            this.RoomTextBox.Name = "RoomTextBox";
            this.RoomTextBox.Size = new System.Drawing.Size(100, 20);
            this.RoomTextBox.TabIndex = 41;
            // 
            // SectionTextBox
            // 
            this.SectionTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.SectionTextBox.Location = new System.Drawing.Point(475, 443);
            this.SectionTextBox.Name = "SectionTextBox";
            this.SectionTextBox.Size = new System.Drawing.Size(100, 20);
            this.SectionTextBox.TabIndex = 40;
            // 
            // DaysTextBox
            // 
            this.DaysTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.DaysTextBox.Location = new System.Drawing.Point(475, 408);
            this.DaysTextBox.MaxLength = 3;
            this.DaysTextBox.Name = "DaysTextBox";
            this.DaysTextBox.Size = new System.Drawing.Size(100, 20);
            this.DaysTextBox.TabIndex = 39;
            // 
            // SubjectCodeTextBox
            // 
            this.SubjectCodeTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.SubjectCodeTextBox.Location = new System.Drawing.Point(475, 227);
            this.SubjectCodeTextBox.Name = "SubjectCodeTextBox";
            this.SubjectCodeTextBox.Size = new System.Drawing.Size(100, 20);
            this.SubjectCodeTextBox.TabIndex = 36;
            this.SubjectCodeTextBox.TextChanged += new System.EventHandler(this.SubjectCodeTextBox_TextChanged);
            this.SubjectCodeTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SubjectCodeTextBox_KeyPress);
            // 
            // EDPCodeTextBox
            // 
            this.EDPCodeTextBox.Location = new System.Drawing.Point(475, 191);
            this.EDPCodeTextBox.Name = "EDPCodeTextBox";
            this.EDPCodeTextBox.Size = new System.Drawing.Size(100, 20);
            this.EDPCodeTextBox.TabIndex = 35;
            // 
            // AmPmLabel
            // 
            this.AmPmLabel.AutoSize = true;
            this.AmPmLabel.Location = new System.Drawing.Point(744, 327);
            this.AmPmLabel.Name = "AmPmLabel";
            this.AmPmLabel.Size = new System.Drawing.Size(47, 13);
            this.AmPmLabel.TabIndex = 34;
            this.AmPmLabel.Text = "AM/PM:";
            // 
            // SchoolYearLabel
            // 
            this.SchoolYearLabel.AutoSize = true;
            this.SchoolYearLabel.Location = new System.Drawing.Point(313, 528);
            this.SchoolYearLabel.Name = "SchoolYearLabel";
            this.SchoolYearLabel.Size = new System.Drawing.Size(65, 13);
            this.SchoolYearLabel.TabIndex = 33;
            this.SchoolYearLabel.Text = "School Year";
            // 
            // RoomLabel
            // 
            this.RoomLabel.AutoSize = true;
            this.RoomLabel.Location = new System.Drawing.Point(313, 489);
            this.RoomLabel.Name = "RoomLabel";
            this.RoomLabel.Size = new System.Drawing.Size(35, 13);
            this.RoomLabel.TabIndex = 32;
            this.RoomLabel.Text = "Room";
            // 
            // SectionLabel
            // 
            this.SectionLabel.AutoSize = true;
            this.SectionLabel.Location = new System.Drawing.Point(313, 450);
            this.SectionLabel.Name = "SectionLabel";
            this.SectionLabel.Size = new System.Drawing.Size(43, 13);
            this.SectionLabel.TabIndex = 31;
            this.SectionLabel.Text = "Section";
            // 
            // DaysLabel
            // 
            this.DaysLabel.AutoSize = true;
            this.DaysLabel.Location = new System.Drawing.Point(313, 411);
            this.DaysLabel.Name = "DaysLabel";
            this.DaysLabel.Size = new System.Drawing.Size(34, 13);
            this.DaysLabel.TabIndex = 30;
            this.DaysLabel.Text = "Days:";
            // 
            // TimeEndLabel
            // 
            this.TimeEndLabel.AutoSize = true;
            this.TimeEndLabel.Location = new System.Drawing.Point(313, 363);
            this.TimeEndLabel.Name = "TimeEndLabel";
            this.TimeEndLabel.Size = new System.Drawing.Size(55, 13);
            this.TimeEndLabel.TabIndex = 29;
            this.TimeEndLabel.Text = "Time End:";
            // 
            // TimeStartLabel
            // 
            this.TimeStartLabel.AutoSize = true;
            this.TimeStartLabel.Location = new System.Drawing.Point(313, 314);
            this.TimeStartLabel.Name = "TimeStartLabel";
            this.TimeStartLabel.Size = new System.Drawing.Size(58, 13);
            this.TimeStartLabel.TabIndex = 28;
            this.TimeStartLabel.Text = "Time Start:";
            // 
            // DescriptionLabel
            // 
            this.DescriptionLabel.AutoSize = true;
            this.DescriptionLabel.Location = new System.Drawing.Point(313, 268);
            this.DescriptionLabel.Name = "DescriptionLabel";
            this.DescriptionLabel.Size = new System.Drawing.Size(60, 13);
            this.DescriptionLabel.TabIndex = 27;
            this.DescriptionLabel.Text = "Description";
            // 
            // SubjectCodeLabel
            // 
            this.SubjectCodeLabel.AutoSize = true;
            this.SubjectCodeLabel.Location = new System.Drawing.Point(313, 227);
            this.SubjectCodeLabel.Name = "SubjectCodeLabel";
            this.SubjectCodeLabel.Size = new System.Drawing.Size(71, 13);
            this.SubjectCodeLabel.TabIndex = 26;
            this.SubjectCodeLabel.Text = "Subject Code";
            // 
            // EdpCodeLabel
            // 
            this.EdpCodeLabel.AutoSize = true;
            this.EdpCodeLabel.Location = new System.Drawing.Point(313, 191);
            this.EdpCodeLabel.Name = "EdpCodeLabel";
            this.EdpCodeLabel.Size = new System.Drawing.Size(96, 13);
            this.EdpCodeLabel.TabIndex = 25;
            this.EdpCodeLabel.Text = "Subject EDP Code";
            // 
            // SubjectScheduleLabel
            // 
            this.SubjectScheduleLabel.AutoSize = true;
            this.SubjectScheduleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubjectScheduleLabel.Location = new System.Drawing.Point(453, 89);
            this.SubjectScheduleLabel.Name = "SubjectScheduleLabel";
            this.SubjectScheduleLabel.Size = new System.Drawing.Size(286, 39);
            this.SubjectScheduleLabel.TabIndex = 24;
            this.SubjectScheduleLabel.Text = "Subject Schedule";
            // 
            // StartTimePicker
            // 
            this.StartTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.StartTimePicker.Location = new System.Drawing.Point(472, 314);
            this.StartTimePicker.Margin = new System.Windows.Forms.Padding(2);
            this.StartTimePicker.Name = "StartTimePicker";
            this.StartTimePicker.Size = new System.Drawing.Size(135, 20);
            this.StartTimePicker.TabIndex = 47;
            this.StartTimePicker.ValueChanged += new System.EventHandler(this.StartTimePicker_ValueChanged);
            // 
            // EndTimePicker
            // 
            this.EndTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.EndTimePicker.Location = new System.Drawing.Point(472, 359);
            this.EndTimePicker.Margin = new System.Windows.Forms.Padding(2);
            this.EndTimePicker.Name = "EndTimePicker";
            this.EndTimePicker.Size = new System.Drawing.Size(135, 20);
            this.EndTimePicker.TabIndex = 48;
            // 
            // BackButton
            // 
            this.BackButton.Location = new System.Drawing.Point(1130, 25);
            this.BackButton.Margin = new System.Windows.Forms.Padding(2);
            this.BackButton.Name = "BackButton";
            this.BackButton.Size = new System.Drawing.Size(77, 23);
            this.BackButton.TabIndex = 49;
            this.BackButton.Text = "Back";
            this.BackButton.UseVisualStyleBackColor = true;
            this.BackButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // Schedule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1276, 630);
            this.Controls.Add(this.BackButton);
            this.Controls.Add(this.EndTimePicker);
            this.Controls.Add(this.StartTimePicker);
            this.Controls.Add(this.CancelButton);
            this.Controls.Add(this.SaveButton);
            this.Controls.Add(this.AMComboBox);
            this.Controls.Add(this.DescriptionLabel2);
            this.Controls.Add(this.SchoolYearTextBox);
            this.Controls.Add(this.RoomTextBox);
            this.Controls.Add(this.SectionTextBox);
            this.Controls.Add(this.DaysTextBox);
            this.Controls.Add(this.SubjectCodeTextBox);
            this.Controls.Add(this.EDPCodeTextBox);
            this.Controls.Add(this.AmPmLabel);
            this.Controls.Add(this.SchoolYearLabel);
            this.Controls.Add(this.RoomLabel);
            this.Controls.Add(this.SectionLabel);
            this.Controls.Add(this.DaysLabel);
            this.Controls.Add(this.TimeEndLabel);
            this.Controls.Add(this.TimeStartLabel);
            this.Controls.Add(this.DescriptionLabel);
            this.Controls.Add(this.SubjectCodeLabel);
            this.Controls.Add(this.EdpCodeLabel);
            this.Controls.Add(this.SubjectScheduleLabel);
            this.Name = "Schedule";
            this.Text = "Schedule";
            this.Load += new System.EventHandler(this.Schedule_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button CancelButton;
        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.ComboBox AMComboBox;
        private System.Windows.Forms.Label DescriptionLabel2;
        private System.Windows.Forms.TextBox SchoolYearTextBox;
        private System.Windows.Forms.TextBox RoomTextBox;
        private System.Windows.Forms.TextBox SectionTextBox;
        private System.Windows.Forms.TextBox DaysTextBox;
        private System.Windows.Forms.TextBox SubjectCodeTextBox;
        private System.Windows.Forms.TextBox EDPCodeTextBox;
        private System.Windows.Forms.Label AmPmLabel;
        private System.Windows.Forms.Label SchoolYearLabel;
        private System.Windows.Forms.Label RoomLabel;
        private System.Windows.Forms.Label SectionLabel;
        private System.Windows.Forms.Label DaysLabel;
        private System.Windows.Forms.Label TimeEndLabel;
        private System.Windows.Forms.Label TimeStartLabel;
        private System.Windows.Forms.Label DescriptionLabel;
        private System.Windows.Forms.Label SubjectCodeLabel;
        private System.Windows.Forms.Label EdpCodeLabel;
        private System.Windows.Forms.Label SubjectScheduleLabel;
        private System.Windows.Forms.DateTimePicker StartTimePicker;
        private System.Windows.Forms.DateTimePicker EndTimePicker;
        private System.Windows.Forms.Button BackButton;
    }
}