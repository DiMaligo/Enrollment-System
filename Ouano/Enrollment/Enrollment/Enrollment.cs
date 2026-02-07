using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Enrollment
{
    public partial class Enrollment : Form
    {
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\IT\2nd yr\2nd sem\appsdev\Ouano\Ouano.accdb";
        public Enrollment()
        {
            InitializeComponent();
        }

        private void IDNumberTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                OleDbConnection thisConnection = new OleDbConnection(connectionString);
                thisConnection.Open();
                OleDbCommand thisCommand = thisConnection.CreateCommand();
                thisCommand.CommandText = "SELECT * FROM STUDENTFILE";
                OleDbDataReader thisDataReader = thisCommand.ExecuteReader();

                bool found = false;

                while (thisDataReader.Read())
                {
                    if (thisDataReader["STFSTUDID"].ToString().Trim() == IDNumberTextBox.Text.Trim())
                    {
                        string name = null;
                        string course = null;
                        string year = null;
                        found = true;
                        name = thisDataReader["STFSTUDLNAME"].ToString() + ", " + thisDataReader["STFSTUDFNAME"].ToString() + " " + thisDataReader["STFSTUDMNAME"].ToString().Substring(0, 1);
                        NameLabel2.Text = name;
                        course = thisDataReader["STFSTUDCOURSE"].ToString();
                        CourseLabel2.Text = course;
                        year = thisDataReader["STFSTUDYEAR"].ToString();
                        YearLabel2.Text = year;
                        break;
                    }
                }

                if (!found)
                    MessageBox.Show("STUDENT NOT FOUND");
            }
        }

        private void EDPCodeTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                OleDbConnection thisConnection = new OleDbConnection(connectionString);
                thisConnection.Open();
                OleDbCommand thisCommand = thisConnection.CreateCommand();
                thisCommand.CommandText = "SELECT * FROM SUBJECTSCHEDFILE";
                OleDbDataReader thisDataReader = thisCommand.ExecuteReader();

                bool found = false;
                int rowscount = dataGridView1.Rows.Count;

                while (thisDataReader.Read())
                {
                    if (thisDataReader["SSFEDPCODE"].ToString().Trim() == EDPCodeTextBox.Text.Trim())
                    {
                        string edpcode = null;
                        string subjcode = null;
                        string starttime = null;
                        string endtime = null;
                        string days = null;
                        string room = null;
                        string units = null;
                        found = true;
                        int i = 0;
                        bool timeconflict = false;
                        bool dayconflict = false;

                        edpcode = thisDataReader["SSFEDPCODE"].ToString();
                        subjcode = thisDataReader["SSFSUBJCODE"].ToString();
                        starttime = thisDataReader["SSFSTARTTIME"].ToString();
                        endtime = thisDataReader["SSFENDTIME"].ToString();
                        days = thisDataReader["SSFDAYS"].ToString();
                        room = thisDataReader["SSFROOM"].ToString();

                        thisConnection.Close();
                        thisConnection = new OleDbConnection(connectionString);
                        thisConnection.Open();
                        thisCommand = thisConnection.CreateCommand();
                        thisCommand.CommandText = "SELECT * FROM SUBJECTFILE";
                        thisDataReader = thisCommand.ExecuteReader();

                        while (thisDataReader.Read())
                        {
                            if (thisDataReader["SFSUBJCODE"].ToString().Trim().ToUpper() == subjcode.ToUpper())
                                units = thisDataReader["SFSUBJUNITS"].ToString();
                        }

                        for(int j = 0; j < rowscount - 1; j++)
                        {
                            string tobeaddeddays = days.ToUpper();
                            string existingdays = dataGridView1.Rows[i].Cells[4].Value.ToString().ToUpper();

                            if (tobeaddeddays == "MWF")
                            {
                                if (existingdays == "MON")
                                    dayconflict = true;
                                else if (existingdays == "WED")
                                    dayconflict = true;
                                else if (existingdays == "FRI")
                                    dayconflict = true;
                            }
                            if (tobeaddeddays == "MW")
                            {
                                if (existingdays == "MON")
                                    dayconflict = true;
                                else if (existingdays == "WED")
                                    dayconflict = true;
                            }
                            if (tobeaddeddays == "TTH")
                            {
                                if (existingdays == "TUE")
                                    dayconflict = true;
                                else if (existingdays == "THU")
                                    dayconflict = true;
                            }
                            if (tobeaddeddays == "FS")
                            {
                                if (existingdays == "FRI")
                                    dayconflict = true;
                                else if (existingdays == "SAT")
                                    dayconflict = true;
                            }
                            if (tobeaddeddays == existingdays)
                                dayconflict = true;

                            if (existingdays == "MWF")
                            {
                                if (tobeaddeddays == "MON")
                                    dayconflict = true;
                                else if (tobeaddeddays == "WED")
                                    dayconflict = true;
                                else if (tobeaddeddays == "FRI")
                                    dayconflict = true;
                            }
                            if (existingdays == "MW")
                            {
                                if (tobeaddeddays == "MON")
                                    dayconflict = true;
                                else if (tobeaddeddays == "WED")
                                    dayconflict = true;
                            }
                            if (existingdays == "TTH")
                            {
                                if (tobeaddeddays == "TUE")
                                    dayconflict = true;
                                else if (tobeaddeddays == "THU")
                                    dayconflict = true;
                            }
                            if (existingdays == "FS")
                            {
                                if (tobeaddeddays == "FRI")
                                    dayconflict = true;
                                else if (tobeaddeddays == "SAT")
                                    dayconflict = true;
                            }
                        }

                        for (int j = 0; j < rowscount - 1; j++)
                        {
                            DateTime startTime = DateTime.Parse(starttime);
                            starttime = startTime.ToString("hh:mm tt");
                            DateTime endTime = DateTime.Parse(endtime);
                            endtime = endTime.ToString("hh:mm tt");
                            TimeSpan tobeaddedstarttime = DateTime.Parse(starttime).TimeOfDay;
                            TimeSpan tobeaddedendtime = DateTime.Parse(endtime).TimeOfDay;
                            TimeSpan existingstarttime = DateTime.Parse((dataGridView1.Rows[j].Cells[2].Value).ToString()).TimeOfDay;
                            TimeSpan existingendtime = DateTime.Parse((dataGridView1.Rows[j].Cells[3].Value).ToString()).TimeOfDay;

                            if (tobeaddedstarttime >= tobeaddedendtime || tobeaddedendtime <= existingstarttime)
                            {
                                timeconflict = false;
                            }
                            else if (tobeaddedstarttime < existingendtime && tobeaddedendtime <= existingstarttime || tobeaddedstarttime >= existingendtime && tobeaddedendtime > existingendtime)
                            {
                                timeconflict = false;
                            }
                            else if (tobeaddedstarttime >= existingstarttime && tobeaddedendtime <= existingendtime)
                            {
                                timeconflict = true;
                                break;
                            }
                            else if (tobeaddedstarttime <= existingstarttime && tobeaddedendtime >= existingendtime)
                            {
                                timeconflict = true;
                                break;
                            }
                            else if (tobeaddedstarttime == existingstarttime && tobeaddedendtime == existingendtime)
                            {
                                timeconflict = true;
                                break;
                            }
                            else
                            {
                                timeconflict = true;
                                break;
                            }
                        }

                        if (!(timeconflict && dayconflict))
                        {
                            while (i < rowscount)
                            {
                                if (dataGridView1.Rows[i].Cells[0].Value != null)
                                    i++;
                                else
                                {
                                    dataGridView1.Rows.Add();
                                    dataGridView1.Rows[i].Cells[0].Value = edpcode;
                                    dataGridView1.Rows[i].Cells[1].Value = subjcode;

                                    DateTime startTime = DateTime.Parse(starttime);
                                    dataGridView1.Rows[i].Cells[2].Value = startTime.ToString("hh:mm tt");

                                    DateTime endTime = DateTime.Parse(endtime);
                                    dataGridView1.Rows[i].Cells[3].Value = endTime.ToString("hh:mm tt");

                                    dataGridView1.Rows[i].Cells[4].Value = days;
                                    dataGridView1.Rows[i].Cells[5].Value = room;
                                    dataGridView1.Rows[i].Cells[6].Value = units;
                                    break;
                                }
                            }

                            int totalunits = 0;
                            for (i = 0; i < rowscount; i++)
                            {
                                totalunits += Convert.ToInt32(dataGridView1.Rows[i].Cells[6].Value);
                            }

                            TotalUnitsLabel.Text = totalunits.ToString();
                        }
                        else
                        {
                            MessageBox.Show("SCHEDULE IS CONFLICT!");
                        }
                        break;
                    }
                }

                if (!found)
                    MessageBox.Show("SCHEDULE NOT FOUND");
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {



            bool exist = false;
            OleDbConnection thisConnection = new OleDbConnection(connectionString);
            thisConnection.Open();
            OleDbCommand thisCommand = thisConnection.CreateCommand();
            thisCommand.CommandText = "SELECT * FROM ENROLLMENTHEADERFILE";
            OleDbDataReader thisDataReader = thisCommand.ExecuteReader();


            while (thisDataReader.Read())
            {
                if (thisDataReader["ENRHFSTUDID"].ToString().Trim().ToUpper() == IDNumberTextBox.Text.Trim().ToUpper())
                {
                    MessageBox.Show("STUDENT ALREADY ENROLLED");
                    exist = true;
                    break;
                }
            }

            if (!exist)
            {

                if (IDNumberTextBox.Text != string.Empty)
                {
                    thisConnection = new OleDbConnection(connectionString);
                    thisConnection.Open();
                    thisCommand = thisConnection.CreateCommand();
                    thisCommand.CommandText = "SELECT * FROM SUBJECTSCHEDFILE";


                    int rowscount = dataGridView1.Rows.Count;
                    bool activeclass = true;

                    int i = 0, j = 0;
                    while (i < rowscount)
                    {
                        using (thisDataReader = thisCommand.ExecuteReader())
                        {
                            while (thisDataReader.Read())
                            {
                                if (j < rowscount - 1)
                                {
                                    if (thisDataReader["SSFEDPCODE"].ToString().Trim() == dataGridView1.Rows[j].Cells[0].Value.ToString())
                                    {
                                        int maxsize = Convert.ToInt32(thisDataReader["SSFMAXSIZE"]);
                                        int classsize = Convert.ToInt32(thisDataReader["SSFCLASSSIZE"]);

                                        if (classsize == maxsize)
                                        {
                                            activeclass = false;
                                            MessageBox.Show("CLASS " + thisDataReader["SSFEDPCODE"].ToString() + " IS FULL");
                                            j = rowscount++;
                                            i = rowscount++;
                                            thisDataReader.Close();
                                            break;
                                        }
                                        j++;
                                        if (j == rowscount - 1)
                                        {
                                            thisDataReader.Close();
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                        i++;
                    }

                    if (activeclass)
                    {
                        thisConnection = new OleDbConnection(connectionString);
                        OleDbDataAdapter thisAdapter = new OleDbDataAdapter("SELECT * FROM ENROLLMENTHEADERFILE", thisConnection);
                        OleDbCommandBuilder thisBuilder = new OleDbCommandBuilder(thisAdapter);
                        DataSet thisDataSet = new DataSet();
                        thisAdapter.Fill(thisDataSet, "ENROLLMENTHEADERFILE");
                        DataRow thisRow = thisDataSet.Tables["ENROLLMENTHEADERFILE"].NewRow();

                        thisRow["ENRHFSTUDID"] = IDNumberTextBox.Text;
                        thisRow["ENRHFSTUDDATEENROLL"] = dateTimePicker1.Text;
                        thisRow["ENRHFSTUDSCHLYR"] = "2023-2024";
                        thisRow["ENRHFSTUDENCODER"] = "Ouano";
                        thisRow["ENRHFSTUDTOTALUNITS"] = TotalUnitsLabel.Text;
                        thisRow["ENRHFSTUDSTATUS"] = "EN";

                        thisDataSet.Tables["ENROLLMENTHEADERFILE"].Rows.Add(thisRow);
                        thisAdapter.Update(thisDataSet, "ENROLLMENTHEADERFILE");

                        i = 0;
                        while (i < rowscount - 1)
                        {
                            thisConnection = new OleDbConnection(connectionString);
                            thisAdapter = new OleDbDataAdapter("SELECT * FROM ENROLLMENTDETAILFILE", thisConnection);
                            thisBuilder = new OleDbCommandBuilder(thisAdapter);
                            thisDataSet = new DataSet();
                            thisAdapter.Fill(thisDataSet, "ENROLLMENTDETAILFILE");
                            thisRow = thisDataSet.Tables["ENROLLMENTDETAILFILE"].NewRow();

                            thisRow["ENRDFSTUDID"] = Convert.ToInt32(IDNumberTextBox.Text);
                            thisRow["ENRDFSTUDSUBJCODE"] = dataGridView1.Rows[i].Cells[1].Value;
                            thisRow["ENRDFSTUDEDPCODE"] = dataGridView1.Rows[i].Cells[0].Value;

                            thisDataSet.Tables["ENROLLMENTDETAILFILE"].Rows.Add(thisRow);
                            thisAdapter.Update(thisDataSet, "ENROLLMENTDETAILFILE");

                            thisConnection = new OleDbConnection(connectionString);
                            thisConnection.Open();
                            thisCommand = thisConnection.CreateCommand();
                            thisCommand.CommandText = "SELECT * FROM SUBJECTSCHEDFILE";
                            thisDataReader = thisCommand.ExecuteReader();

                            int classsize = 0;

                            while (thisDataReader.Read())
                            {
                                if (thisDataReader["SSFEDPCODE"].ToString() == dataGridView1.Rows[i].Cells[0].Value.ToString())
                                {
                                    classsize = Convert.ToInt32(thisDataReader["SSFCLASSSIZE"]);
                                    break;
                                }
                            }

                            thisConnection = new OleDbConnection(connectionString);
                            thisConnection.Open();
                            thisCommand = thisConnection.CreateCommand();
                            thisCommand.Connection = thisConnection;
                            thisCommand.CommandText = "UPDATE SUBJECTSCHEDFILE SET SSFCLASSSIZE = " + "'" + (classsize + 1) + "'" + " WHERE SSFEDPCODE = " + "'" + dataGridView1.Rows[i].Cells[0].Value + "'";
                            thisCommand.ExecuteNonQuery();
                            thisConnection.Close();

                            thisConnection = new OleDbConnection(connectionString);
                            thisConnection.Open();
                            thisCommand = thisConnection.CreateCommand();
                            thisCommand.CommandText = "SELECT * FROM SUBJECTSCHEDFILE";
                            thisDataReader = thisCommand.ExecuteReader();

                            while (thisDataReader.Read())
                            {
                                if (thisDataReader["SSFEDPCODE"].ToString() == dataGridView1.Rows[i].Cells[0].Value.ToString())
                                {
                                    if (thisDataReader["SSFCLASSSIZE"].ToString() == thisDataReader["SSFMAXSIZE"].ToString())
                                    {
                                        thisConnection = new OleDbConnection(connectionString);
                                        thisConnection.Open();
                                        thisCommand = thisConnection.CreateCommand();
                                        thisCommand.Connection = thisConnection;
                                        thisCommand.CommandText = "UPDATE SUBJECTSCHEDFILE SET SSFSTATUS = " + "'IN'" + " WHERE SSFEDPCODE = " + "'" + dataGridView1.Rows[i].Cells[0].Value + "'";
                                        thisCommand.ExecuteNonQuery();
                                        thisConnection.Close();
                                        break;
                                    }
                                }
                            }
                            i++;
                        }

                        MessageBox.Show("ENROLLED");
                        EDPCodeTextBox.Text = null;
                        NameLabel2.Text = null;
                        CourseLabel2.Text = null;
                        YearLabel2.Text = null;
                        IDNumberTextBox.Text = null;
                        dataGridView1.Rows.Clear();
                    }
                    else
                    {
                        MessageBox.Show("ENROLLMENT DECLINED, PLEASE CHECK CORRECT DETAILS");
                    }
                }
                else
                {
                    MessageBox.Show("ID NUMBER IS EMPTY");
                }
            }
        }



        private void BackButton_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            Hide();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            EDPCodeTextBox.Text = null;
            NameLabel2.Text = null;
            CourseLabel2.Text = null;
            YearLabel2.Text = null;
            IDNumberTextBox.Text = null;
            dataGridView1.Rows.Clear();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

    }
}
