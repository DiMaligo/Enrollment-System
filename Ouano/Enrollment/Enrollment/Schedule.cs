using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enrollment
{
    public partial class Schedule : Form
    {
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\IT\2nd yr\2nd sem\appsdev\Ouano\Ouano.accdb";
        public Schedule()
        {
            InitializeComponent();
        }

        private void Schedule_Load(object sender, EventArgs e)
        {

        }

        private void SubjectCodeTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                OleDbConnection thisConnection = new OleDbConnection(connectionString);
                thisConnection.Open();
                OleDbCommand thisCommand = thisConnection.CreateCommand();
                thisCommand.CommandText = "SELECT * FROM SUBJECTFILE";
                OleDbDataReader thisDataReader = thisCommand.ExecuteReader();

                bool found = false;

                while (thisDataReader.Read())
                {
                    if (thisDataReader["SFSUBJCODE"].ToString().Trim().ToUpper() == SubjectCodeTextBox.Text.Trim())
                    {
                        string description = null;
                        found = true;
                        description = thisDataReader["SFSUBJDESC"].ToString();
                        DescriptionLabel2.Text = description;
                        break;
                    }
                }

                if (!found)
                    MessageBox.Show("SUBJECT CODE NOT FOUND");
            }
        }

        private bool IsEmpty(TextBox textBox)
        {
            return string.IsNullOrEmpty(textBox.Text.Trim());
        }

        private bool IsEmptyComboBox(ComboBox comboBox)
        {
            return comboBox.SelectedIndex == -1;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            bool exist = false;
            OleDbConnection thisConnection = new OleDbConnection(connectionString);
            thisConnection.Open();
            OleDbCommand thisCommand = thisConnection.CreateCommand();
            thisCommand.CommandText = "SELECT * FROM SUBJECTSCHEDFILE";
            OleDbDataReader thisDataReader = thisCommand.ExecuteReader();


            while (thisDataReader.Read())
            {
                if (thisDataReader["SSFEDPCODE"].ToString().Trim().ToUpper() == EDPCodeTextBox.Text.Trim().ToUpper())
                {
                    MessageBox.Show("EDP CODE ALREADY EXISTS");
                    exist = true;
                    break;
                }
            }



            if (!exist)
            {

                if (IsEmpty(EDPCodeTextBox) || IsEmpty(SubjectCodeTextBox) || IsEmpty(DaysTextBox) ||
            IsEmptyComboBox(AMComboBox) || IsEmpty(RoomTextBox) || IsEmpty(SectionTextBox) || IsEmpty(SchoolYearTextBox))
                {
                    MessageBox.Show("Please fill in all required fields.");
                    return;
                }

                if (!int.TryParse(SchoolYearTextBox.Text, out _))
                {
                    MessageBox.Show("School Year must be a valid integer.");
                    return;
                }

                

                thisConnection = new OleDbConnection(connectionString);
                OleDbDataAdapter thisAdapter = new OleDbDataAdapter("SELECT * FROM SUBJECTSCHEDFILE", thisConnection);
                OleDbCommandBuilder thisBuilder = new OleDbCommandBuilder(thisAdapter);
                DataSet thisDataSet = new DataSet();
                thisAdapter.Fill(thisDataSet, "SUBJECTSCHEDFILE");
                DataRow thisRow = thisDataSet.Tables["SUBJECTSCHEDFILE"].NewRow();



                thisRow["SSFEDPCODE"] = EDPCodeTextBox.Text;
                thisRow["SSFSUBJCODE"] = SubjectCodeTextBox.Text;
                thisRow["SSFSTARTTIME"] = StartTimePicker.Text;
                thisRow["SSFENDTIME"] = EndTimePicker.Text;
                thisRow["SSFDAYS"] = DaysTextBox.Text;
                thisRow["SSFROOM"] = RoomTextBox.Text;
                thisRow["SSFMAXSIZE"] = 15;
                thisRow["SSFCLASSSIZE"] = 0;
                thisRow["SSFSTATUS"] = "AC";
                thisRow["SSFXM"] = AMComboBox.Text;
                thisRow["SSFSECTION"] = SectionTextBox.Text;
                thisRow["SSFSCHOOLYEAR"] = SchoolYearTextBox.Text;
                thisDataSet.Tables["SUBJECTSCHEDFILE"].Rows.Add(thisRow);
                thisAdapter.Update(thisDataSet, "SUBJECTSCHEDFILE");

                

                MessageBox.Show("RECORDED");

                EDPCodeTextBox.Text = null;
                SubjectCodeTextBox.Text = null;
                DescriptionLabel2.Text = null;
                DaysTextBox.Text = null;
                AMComboBox.SelectedIndex = -1;
                RoomTextBox.Text = null;
                SectionTextBox.Text = null;
                SchoolYearTextBox.Text = null;
            }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            Hide();
        }

        private void StartTimePicker_ValueChanged(object sender, EventArgs e)
        {

        }

        private void DescriptionLabel2_Click(object sender, EventArgs e)
        {

        }

        private void SubjectCodeTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
