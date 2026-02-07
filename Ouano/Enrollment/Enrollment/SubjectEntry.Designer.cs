namespace Enrollment
{
    partial class SubjectEntry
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
            this.SubjectCodeLabel = new System.Windows.Forms.Label();
            this.DescriptionLabel = new System.Windows.Forms.Label();
            this.SubjectInformationGroupBox = new System.Windows.Forms.GroupBox();
            this.CourseCodeComboBox = new System.Windows.Forms.ComboBox();
            this.CategoryComboBox = new System.Windows.Forms.ComboBox();
            this.OfferingComboBox = new System.Windows.Forms.ComboBox();
            this.CurriculumTextBox = new System.Windows.Forms.TextBox();
            this.UnitsTextBox = new System.Windows.Forms.TextBox();
            this.DescriptionTextBox = new System.Windows.Forms.TextBox();
            this.SubjectCodeTextBox = new System.Windows.Forms.TextBox();
            this.CurriculumYearLabel = new System.Windows.Forms.Label();
            this.CourseCodeLabel = new System.Windows.Forms.Label();
            this.CategoryLabel = new System.Windows.Forms.Label();
            this.OfferingLabel = new System.Windows.Forms.Label();
            this.UnitsLabel = new System.Windows.Forms.Label();
            this.RequisiteInofrmationGroupBox = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.SubjectCodeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DescriptionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UnitsColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CoPreColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CoRadioButton2 = new System.Windows.Forms.RadioButton();
            this.PreRadioButton = new System.Windows.Forms.RadioButton();
            this.SubjectCode2TextBox = new System.Windows.Forms.TextBox();
            this.SubjectCodeLabel2 = new System.Windows.Forms.Label();
            this.SaveButton = new System.Windows.Forms.Button();
            this.CancelButton = new System.Windows.Forms.Button();
            this.SubjectEntryLabel = new System.Windows.Forms.Label();
            this.BackButton = new System.Windows.Forms.Button();
            this.SubjectInformationGroupBox.SuspendLayout();
            this.RequisiteInofrmationGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // SubjectCodeLabel
            // 
            this.SubjectCodeLabel.AutoSize = true;
            this.SubjectCodeLabel.Location = new System.Drawing.Point(20, 32);
            this.SubjectCodeLabel.Name = "SubjectCodeLabel";
            this.SubjectCodeLabel.Size = new System.Drawing.Size(71, 13);
            this.SubjectCodeLabel.TabIndex = 0;
            this.SubjectCodeLabel.Text = "Subject Code";
            // 
            // DescriptionLabel
            // 
            this.DescriptionLabel.AutoSize = true;
            this.DescriptionLabel.Location = new System.Drawing.Point(20, 64);
            this.DescriptionLabel.Name = "DescriptionLabel";
            this.DescriptionLabel.Size = new System.Drawing.Size(60, 13);
            this.DescriptionLabel.TabIndex = 1;
            this.DescriptionLabel.Text = "Description";
            // 
            // SubjectInformationGroupBox
            // 
            this.SubjectInformationGroupBox.Controls.Add(this.CourseCodeComboBox);
            this.SubjectInformationGroupBox.Controls.Add(this.CategoryComboBox);
            this.SubjectInformationGroupBox.Controls.Add(this.OfferingComboBox);
            this.SubjectInformationGroupBox.Controls.Add(this.CurriculumTextBox);
            this.SubjectInformationGroupBox.Controls.Add(this.UnitsTextBox);
            this.SubjectInformationGroupBox.Controls.Add(this.DescriptionTextBox);
            this.SubjectInformationGroupBox.Controls.Add(this.SubjectCodeTextBox);
            this.SubjectInformationGroupBox.Controls.Add(this.CurriculumYearLabel);
            this.SubjectInformationGroupBox.Controls.Add(this.CourseCodeLabel);
            this.SubjectInformationGroupBox.Controls.Add(this.CategoryLabel);
            this.SubjectInformationGroupBox.Controls.Add(this.OfferingLabel);
            this.SubjectInformationGroupBox.Controls.Add(this.UnitsLabel);
            this.SubjectInformationGroupBox.Controls.Add(this.DescriptionLabel);
            this.SubjectInformationGroupBox.Controls.Add(this.SubjectCodeLabel);
            this.SubjectInformationGroupBox.Location = new System.Drawing.Point(122, 101);
            this.SubjectInformationGroupBox.Name = "SubjectInformationGroupBox";
            this.SubjectInformationGroupBox.Size = new System.Drawing.Size(448, 242);
            this.SubjectInformationGroupBox.TabIndex = 2;
            this.SubjectInformationGroupBox.TabStop = false;
            this.SubjectInformationGroupBox.Text = "Subject Information";
            // 
            // CourseCodeComboBox
            // 
            this.CourseCodeComboBox.FormattingEnabled = true;
            this.CourseCodeComboBox.Items.AddRange(new object[] {
            "BSIT"});
            this.CourseCodeComboBox.Location = new System.Drawing.Point(127, 171);
            this.CourseCodeComboBox.Name = "CourseCodeComboBox";
            this.CourseCodeComboBox.Size = new System.Drawing.Size(121, 21);
            this.CourseCodeComboBox.TabIndex = 13;
            // 
            // CategoryComboBox
            // 
            this.CategoryComboBox.FormattingEnabled = true;
            this.CategoryComboBox.Items.AddRange(new object[] {
            "Lecture",
            "Laboratory"});
            this.CategoryComboBox.Location = new System.Drawing.Point(127, 144);
            this.CategoryComboBox.Name = "CategoryComboBox";
            this.CategoryComboBox.Size = new System.Drawing.Size(121, 21);
            this.CategoryComboBox.TabIndex = 12;
            // 
            // OfferingComboBox
            // 
            this.OfferingComboBox.FormattingEnabled = true;
            this.OfferingComboBox.Items.AddRange(new object[] {
            "1. First Semester",
            "2. Second Semester",
            "3. Summer"});
            this.OfferingComboBox.Location = new System.Drawing.Point(127, 115);
            this.OfferingComboBox.Name = "OfferingComboBox";
            this.OfferingComboBox.Size = new System.Drawing.Size(121, 21);
            this.OfferingComboBox.TabIndex = 11;
            // 
            // CurriculumTextBox
            // 
            this.CurriculumTextBox.Location = new System.Drawing.Point(127, 198);
            this.CurriculumTextBox.Name = "CurriculumTextBox";
            this.CurriculumTextBox.Size = new System.Drawing.Size(100, 20);
            this.CurriculumTextBox.TabIndex = 10;
            // 
            // UnitsTextBox
            // 
            this.UnitsTextBox.Location = new System.Drawing.Point(127, 89);
            this.UnitsTextBox.Name = "UnitsTextBox";
            this.UnitsTextBox.Size = new System.Drawing.Size(100, 20);
            this.UnitsTextBox.TabIndex = 9;
            // 
            // DescriptionTextBox
            // 
            this.DescriptionTextBox.Location = new System.Drawing.Point(127, 61);
            this.DescriptionTextBox.Name = "DescriptionTextBox";
            this.DescriptionTextBox.Size = new System.Drawing.Size(100, 20);
            this.DescriptionTextBox.TabIndex = 8;
            // 
            // SubjectCodeTextBox
            // 
            this.SubjectCodeTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.SubjectCodeTextBox.Location = new System.Drawing.Point(127, 25);
            this.SubjectCodeTextBox.Name = "SubjectCodeTextBox";
            this.SubjectCodeTextBox.Size = new System.Drawing.Size(100, 20);
            this.SubjectCodeTextBox.TabIndex = 7;
            // 
            // CurriculumYearLabel
            // 
            this.CurriculumYearLabel.AutoSize = true;
            this.CurriculumYearLabel.Location = new System.Drawing.Point(20, 207);
            this.CurriculumYearLabel.Name = "CurriculumYearLabel";
            this.CurriculumYearLabel.Size = new System.Drawing.Size(81, 13);
            this.CurriculumYearLabel.TabIndex = 6;
            this.CurriculumYearLabel.Text = "Curriculum Year";
            // 
            // CourseCodeLabel
            // 
            this.CourseCodeLabel.AutoSize = true;
            this.CourseCodeLabel.Location = new System.Drawing.Point(20, 179);
            this.CourseCodeLabel.Name = "CourseCodeLabel";
            this.CourseCodeLabel.Size = new System.Drawing.Size(68, 13);
            this.CourseCodeLabel.TabIndex = 5;
            this.CourseCodeLabel.Text = "Course Code";
            this.CourseCodeLabel.Click += new System.EventHandler(this.label6_Click);
            // 
            // CategoryLabel
            // 
            this.CategoryLabel.AutoSize = true;
            this.CategoryLabel.Location = new System.Drawing.Point(20, 152);
            this.CategoryLabel.Name = "CategoryLabel";
            this.CategoryLabel.Size = new System.Drawing.Size(49, 13);
            this.CategoryLabel.TabIndex = 4;
            this.CategoryLabel.Text = "Category";
            // 
            // OfferingLabel
            // 
            this.OfferingLabel.AutoSize = true;
            this.OfferingLabel.Location = new System.Drawing.Point(20, 119);
            this.OfferingLabel.Name = "OfferingLabel";
            this.OfferingLabel.Size = new System.Drawing.Size(44, 13);
            this.OfferingLabel.TabIndex = 3;
            this.OfferingLabel.Text = "Offering";
            // 
            // UnitsLabel
            // 
            this.UnitsLabel.AutoSize = true;
            this.UnitsLabel.Location = new System.Drawing.Point(20, 89);
            this.UnitsLabel.Name = "UnitsLabel";
            this.UnitsLabel.Size = new System.Drawing.Size(31, 13);
            this.UnitsLabel.TabIndex = 2;
            this.UnitsLabel.Text = "Units";
            // 
            // RequisiteInofrmationGroupBox
            // 
            this.RequisiteInofrmationGroupBox.Controls.Add(this.dataGridView1);
            this.RequisiteInofrmationGroupBox.Controls.Add(this.CoRadioButton2);
            this.RequisiteInofrmationGroupBox.Controls.Add(this.PreRadioButton);
            this.RequisiteInofrmationGroupBox.Controls.Add(this.SubjectCode2TextBox);
            this.RequisiteInofrmationGroupBox.Controls.Add(this.SubjectCodeLabel2);
            this.RequisiteInofrmationGroupBox.Location = new System.Drawing.Point(122, 360);
            this.RequisiteInofrmationGroupBox.Name = "RequisiteInofrmationGroupBox";
            this.RequisiteInofrmationGroupBox.Size = new System.Drawing.Size(641, 242);
            this.RequisiteInofrmationGroupBox.TabIndex = 3;
            this.RequisiteInofrmationGroupBox.TabStop = false;
            this.RequisiteInofrmationGroupBox.Text = "Requisite Information";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SubjectCodeColumn,
            this.DescriptionColumn,
            this.UnitsColumn,
            this.CoPreColumn});
            this.dataGridView1.Location = new System.Drawing.Point(6, 117);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.Size = new System.Drawing.Size(630, 104);
            this.dataGridView1.TabIndex = 11;
            // 
            // SubjectCodeColumn
            // 
            this.SubjectCodeColumn.HeaderText = "Subject Code";
            this.SubjectCodeColumn.MinimumWidth = 8;
            this.SubjectCodeColumn.Name = "SubjectCodeColumn";
            this.SubjectCodeColumn.Width = 150;
            // 
            // DescriptionColumn
            // 
            this.DescriptionColumn.HeaderText = "Description";
            this.DescriptionColumn.MinimumWidth = 8;
            this.DescriptionColumn.Name = "DescriptionColumn";
            this.DescriptionColumn.Width = 150;
            // 
            // UnitsColumn
            // 
            this.UnitsColumn.HeaderText = "Units";
            this.UnitsColumn.MinimumWidth = 8;
            this.UnitsColumn.Name = "UnitsColumn";
            this.UnitsColumn.Width = 150;
            // 
            // CoPreColumn
            // 
            this.CoPreColumn.HeaderText = "Co/Pre";
            this.CoPreColumn.MinimumWidth = 8;
            this.CoPreColumn.Name = "CoPreColumn";
            this.CoPreColumn.Width = 150;
            // 
            // CoRadioButton2
            // 
            this.CoRadioButton2.AutoSize = true;
            this.CoRadioButton2.Location = new System.Drawing.Point(289, 75);
            this.CoRadioButton2.Name = "CoRadioButton2";
            this.CoRadioButton2.Size = new System.Drawing.Size(85, 17);
            this.CoRadioButton2.TabIndex = 10;
            this.CoRadioButton2.TabStop = true;
            this.CoRadioButton2.Text = "Co-Requisite";
            this.CoRadioButton2.UseVisualStyleBackColor = true;
            // 
            // PreRadioButton
            // 
            this.PreRadioButton.AutoSize = true;
            this.PreRadioButton.Location = new System.Drawing.Point(289, 43);
            this.PreRadioButton.Name = "PreRadioButton";
            this.PreRadioButton.Size = new System.Drawing.Size(88, 17);
            this.PreRadioButton.TabIndex = 9;
            this.PreRadioButton.TabStop = true;
            this.PreRadioButton.Text = "Pre-Requisite";
            this.PreRadioButton.UseVisualStyleBackColor = true;
            // 
            // SubjectCode2TextBox
            // 
            this.SubjectCode2TextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.SubjectCode2TextBox.Location = new System.Drawing.Point(103, 39);
            this.SubjectCode2TextBox.Name = "SubjectCode2TextBox";
            this.SubjectCode2TextBox.Size = new System.Drawing.Size(100, 20);
            this.SubjectCode2TextBox.TabIndex = 8;
            this.SubjectCode2TextBox.TextChanged += new System.EventHandler(this.SubjectCode2TextBox_TextChanged);
            this.SubjectCode2TextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SubjectCode2TextBox_KeyPress);
            // 
            // SubjectCodeLabel2
            // 
            this.SubjectCodeLabel2.AutoSize = true;
            this.SubjectCodeLabel2.Location = new System.Drawing.Point(20, 46);
            this.SubjectCodeLabel2.Name = "SubjectCodeLabel2";
            this.SubjectCodeLabel2.Size = new System.Drawing.Size(68, 13);
            this.SubjectCodeLabel2.TabIndex = 1;
            this.SubjectCodeLabel2.Text = "SubjectCode";
            // 
            // SaveButton
            // 
            this.SaveButton.Location = new System.Drawing.Point(700, 165);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(136, 49);
            this.SaveButton.TabIndex = 4;
            this.SaveButton.Text = "Save";
            this.SaveButton.UseVisualStyleBackColor = true;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // CancelButton
            // 
            this.CancelButton.Location = new System.Drawing.Point(700, 234);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(133, 50);
            this.CancelButton.TabIndex = 5;
            this.CancelButton.Text = "Cancel";
            this.CancelButton.UseVisualStyleBackColor = true;
            this.CancelButton.Click += new System.EventHandler(this.CancelButton_Click);
            // 
            // SubjectEntryLabel
            // 
            this.SubjectEntryLabel.AutoSize = true;
            this.SubjectEntryLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubjectEntryLabel.Location = new System.Drawing.Point(491, 25);
            this.SubjectEntryLabel.Name = "SubjectEntryLabel";
            this.SubjectEntryLabel.Size = new System.Drawing.Size(414, 73);
            this.SubjectEntryLabel.TabIndex = 6;
            this.SubjectEntryLabel.Text = "Subject Entry";
            // 
            // BackButton
            // 
            this.BackButton.Location = new System.Drawing.Point(1178, 16);
            this.BackButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BackButton.Name = "BackButton";
            this.BackButton.Size = new System.Drawing.Size(77, 23);
            this.BackButton.TabIndex = 50;
            this.BackButton.Text = "Back";
            this.BackButton.UseVisualStyleBackColor = true;
            this.BackButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // SubjectEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1283, 623);
            this.Controls.Add(this.BackButton);
            this.Controls.Add(this.SubjectEntryLabel);
            this.Controls.Add(this.CancelButton);
            this.Controls.Add(this.SaveButton);
            this.Controls.Add(this.RequisiteInofrmationGroupBox);
            this.Controls.Add(this.SubjectInformationGroupBox);
            this.Name = "SubjectEntry";
            this.Text = "Form1";
            this.SubjectInformationGroupBox.ResumeLayout(false);
            this.SubjectInformationGroupBox.PerformLayout();
            this.RequisiteInofrmationGroupBox.ResumeLayout(false);
            this.RequisiteInofrmationGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label SubjectCodeLabel;
        private System.Windows.Forms.Label DescriptionLabel;
        private System.Windows.Forms.GroupBox SubjectInformationGroupBox;
        private System.Windows.Forms.ComboBox CourseCodeComboBox;
        private System.Windows.Forms.ComboBox CategoryComboBox;
        private System.Windows.Forms.ComboBox OfferingComboBox;
        private System.Windows.Forms.TextBox CurriculumTextBox;
        private System.Windows.Forms.TextBox UnitsTextBox;
        private System.Windows.Forms.TextBox DescriptionTextBox;
        private System.Windows.Forms.TextBox SubjectCodeTextBox;
        private System.Windows.Forms.Label CurriculumYearLabel;
        private System.Windows.Forms.Label CourseCodeLabel;
        private System.Windows.Forms.Label CategoryLabel;
        private System.Windows.Forms.Label OfferingLabel;
        private System.Windows.Forms.Label UnitsLabel;
        private System.Windows.Forms.GroupBox RequisiteInofrmationGroupBox;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubjectCodeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DescriptionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn UnitsColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn CoPreColumn;
        private System.Windows.Forms.RadioButton CoRadioButton2;
        private System.Windows.Forms.RadioButton PreRadioButton;
        private System.Windows.Forms.TextBox SubjectCode2TextBox;
        private System.Windows.Forms.Label SubjectCodeLabel2;
        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.Button CancelButton;
        private System.Windows.Forms.Label SubjectEntryLabel;
        private System.Windows.Forms.Button BackButton;
    }
}

