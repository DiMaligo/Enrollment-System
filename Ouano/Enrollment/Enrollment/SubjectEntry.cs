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
    public partial class SubjectEntry : Form
    {
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\IT\2nd yr\2nd sem\appsdev\Ouano\Ouano.accdb";


        public SubjectEntry()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            SubjectCodeTextBox.Text = null;
            DescriptionTextBox.Text = null;
            UnitsTextBox.Text = null;
            OfferingComboBox.SelectedIndex = -1;
            CategoryComboBox.SelectedIndex = -1;
            CourseCodeComboBox.SelectedIndex = -1;
            CurriculumTextBox.Text = null;
            SubjectCode2TextBox.Text = null;
            PreRadioButton.Checked = false;
            CoRadioButton2.Checked = false;
            dataGridView1.Rows[0].Cells[0].Value = null;
            dataGridView1.Rows[0].Cells[1].Value = null;
            dataGridView1.Rows[0].Cells[2].Value = null;
            dataGridView1.Rows[0].Cells[3].Value = null;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {

            if (IsEmpty(SubjectCodeTextBox) || IsEmpty(DescriptionTextBox) || IsEmpty(UnitsTextBox) ||
          OfferingComboBox.SelectedIndex == -1 || CategoryComboBox.SelectedIndex == -1 ||
          CourseCodeComboBox.SelectedIndex == -1 || IsEmpty(CurriculumTextBox))
            {
                MessageBox.Show("Please fill in all required fields.");
                return; 
            }


            bool exist = false;
            OleDbConnection thisConnection = new OleDbConnection(connectionString);
            thisConnection.Open();
            OleDbCommand thisCommand = thisConnection.CreateCommand();
            thisCommand.CommandText = "SELECT * FROM SUBJECTFILE";
            OleDbDataReader thisDataReader = thisCommand.ExecuteReader();


            while (thisDataReader.Read())
            {
                if (thisDataReader["SFSUBJCODE"].ToString().Trim().ToUpper() == SubjectCodeTextBox.Text.Trim().ToUpper())
                {
                    MessageBox.Show("SUBJECT CODE ALREADY EXISTS");
                    exist = true;
                    break;
                }
            }

            if (!exist)
            {
                thisConnection = new OleDbConnection(connectionString);
                OleDbDataAdapter thisAdapter = new OleDbDataAdapter("SELECT * FROM SUBJECTFILE", thisConnection);
                OleDbCommandBuilder thisBuilder = new OleDbCommandBuilder(thisAdapter);
                DataSet thisDataSet = new DataSet();
                thisAdapter.Fill(thisDataSet, "SUBJECTFILE");
                DataRow thisRow = thisDataSet.Tables["SUBJECTFILE"].NewRow();

                thisRow["SFSUBJCODE"] = SubjectCodeTextBox.Text;
                thisRow["SFSUBJDESC"] = DescriptionTextBox.Text;
                thisRow["SFSUBJUNITS"] = UnitsTextBox.Text;
                thisRow["SFSUBJREGOFRNG"] = OfferingComboBox.Text.Substring(0, 1);
                thisRow["SFSUBJCATEGORY"] = CategoryComboBox.Text.Substring(0, 3).ToUpper();
                thisRow["SFSUBJSTATUS"] = "AC";
                thisRow["SFSUBJCOURSECODE"] = CourseCodeComboBox.Text;
                thisRow["SFSUBJCURRCODE"] = CurriculumTextBox.Text;

                thisDataSet.Tables["SUBJECTFILE"].Rows.Add(thisRow);
                thisAdapter.Update(thisDataSet, "SUBJECTFILE");

                if (SubjectCode2TextBox.Text != string.Empty)
                {
                    bool radiobuttonchecked = false;
                    string category = null;
                    if (PreRadioButton.Checked || CoRadioButton2.Checked)
                        radiobuttonchecked = true;

                    if (radiobuttonchecked)
                    {
                        thisConnection = new OleDbConnection(connectionString);
                        thisAdapter = new OleDbDataAdapter("SELECT * FROM SUBJECTPREQFILE", thisConnection);
                        thisBuilder = new OleDbCommandBuilder(thisAdapter);
                        thisDataSet = new DataSet();
                        thisAdapter.Fill(thisDataSet, "SUBJECTPREQFILE");
                        thisRow = thisDataSet.Tables["SUBJECTPREQFILE"].NewRow();

                        thisRow["SUBJCODE"] = SubjectCodeTextBox.Text;
                        thisRow["SUBJPRECODE"] = SubjectCode2TextBox.Text;

                        if (PreRadioButton.Checked)
                            category = "PR";
                        else
                            category = "CR";

                        thisRow["SUBJCATEGORY"] = category;

                        thisDataSet.Tables["SUBJECTPREQFILE"].Rows.Add(thisRow);
                        thisAdapter.Update(thisDataSet, "SUBJECTPREQFILE");
                    }
                }

                MessageBox.Show("RECORDED");

                SubjectCodeTextBox.Text = null;
                DescriptionTextBox.Text = null;
                UnitsTextBox.Text = null;
                OfferingComboBox.SelectedIndex = -1;
                CategoryComboBox.SelectedIndex = -1;
                CourseCodeComboBox.SelectedIndex = -1;
                CurriculumTextBox.Text = null;
                SubjectCode2TextBox.Text = null;
                PreRadioButton.Checked = false;
                CoRadioButton2.Checked = false;
            }
        }

        private void SubjectCode2TextBox_KeyPress(object sender, KeyPressEventArgs e)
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
                    if (thisDataReader["SFSUBJCODE"].ToString().Trim().ToUpper() == SubjectCode2TextBox.Text.Trim())
                    {
                        string subjectcode = null;
                        string description = null;
                        string units = null;
                        found = true;
                        subjectcode = thisDataReader["SFSUBJCODE"].ToString();
                        description = thisDataReader["SFSUBJDESC"].ToString();
                        units = thisDataReader["SFSUBJUNITS"].ToString();
                        dataGridView1.Rows[0].Cells[0].Value = subjectcode;
                        dataGridView1.Rows[0].Cells[1].Value = description;
                        dataGridView1.Rows[0].Cells[2].Value = units;
                        break;
                    }
                }

                if (found == false)
                    MessageBox.Show("SUBJECT CODE NOT FOUND");

                thisConnection = new OleDbConnection(connectionString);
                thisConnection.Open();
                thisCommand = thisConnection.CreateCommand();
                thisCommand.CommandText = "SELECT * FROM SUBJECTPREQFILE";
                thisDataReader = thisCommand.ExecuteReader();

                found = false;

                while (thisDataReader.Read())
                {
                    if (thisDataReader["SUBJCODE"].ToString().Trim().ToUpper() == SubjectCode2TextBox.Text.Trim().ToUpper())
                    {
                        string requisite = null;
                        found = true;
                        requisite = thisDataReader["SUBJPRECODE"].ToString();
                        dataGridView1.Rows[0].Cells[3].Value = requisite;
                        break;
                    }
                }
            }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            Hide();
        }

        private void SubjectCode2TextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private bool IsEmpty(TextBox textBox)
        {
            return string.IsNullOrEmpty(textBox.Text.Trim());
        }

    }
}
