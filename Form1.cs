using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BitMiracle.LibTiff.Classic;
using IronXL;
using System.Windows.Forms.DataVisualization.Charting;


namespace arduino_temp_01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        int time = 0;

        private void serialPort1_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
     
            try
            {
                //readline 
                string data = serialPort1.ReadExisting();

                this.BeginInvoke(new Action(() =>
                {
                    char[] arr = new char[] { '\n' };
                    string[] clean = data.Split(arr);
                    foreach (var item in clean)
                    {

                    listBox1.Items.Add(item);
                        if (item.StartsWith("IR Heat:"))
                        {
                            string valueText = item.Replace("IR Heat: ", "").Trim();
                            valueText = valueText.Replace(".", ",").Trim();

                            if (float.TryParse(valueText, out float value))
                            {
                                listBox2.Items.Add(value);
                                dataGridView1.Rows[0].Cells[0].Value = time;
                                
                                
                            }
                        }
                        if (item.StartsWith("K-Type Heat:"))
                        {
                            string valueText2 = item.Replace("K-Type Heat:", "").Trim();
                            valueText2 = valueText2.Replace(".", ",").Trim();

                            if (float.TryParse(valueText2, out float value2))
                            {
                                listBox3.Items.Add(value2);
                                dataGridView1.Rows.Add(time, value2, "");

                            }
                        }
                        

                        
                    time++;
                    }

                   
                }));
            }
            catch
            {
                // Arduino reset sırasında hata olabilir, görmezden gel
            }

        }


        private void Form1_Load(object sender, EventArgs e)
        {
            if (!serialPort1.IsOpen)
            {

            serialPort1.Open();
            }
            dataGridView1.Columns.Add("Time", "Time");
            dataGridView1.Columns.Add("K-Type Heat", "K-Type Heat");
            dataGridView1.Columns.Add("IR Heat", "IR Heat");
            time = 0;

            chart1.Series.Clear();
            var series = chart1.Series.Add("K-TİP");
            series.ChartType = SeriesChartType.Column;
            series.XValueType = ChartValueType.Time;
            timer1.Start();
        }


        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (serialPort1.IsOpen)
                    serialPort1.Close();
            }
            catch { }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            WorkBook workbook = WorkBook.Create();
            WorkSheet worksheet = workbook.CreateWorkSheet("veriCiktisi");

            try
            {
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    {
                        string cellAddress = ConvertToCellAddress(i, j);
                        var cellValue = dataGridView1.Rows[i].Cells[j].Value;
                        worksheet[cellAddress].Value = cellValue != null ? cellValue.ToString() : string.Empty;

                    }
                }
                workbook.SaveAs("DataGridViewEport.xlsx");
                MessageBox.Show("Data eported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An exception occurred: " + ex.Message);
            }

            }
        private string ConvertToCellAddress(int row, int column)
        {
            string columnLabel = "";
            while (column >= 0)
            {
                columnLabel = (char)('A' + column % 26) + columnLabel;
                column = column / 26 - 1;
            }
            string rowLabel = (row + 1).ToString();
            return columnLabel + rowLabel;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 1)
            {
                int lastRowIndex = dataGridView1.Rows.Count - 2;
                string t_time = dataGridView1.Rows[lastRowIndex].Cells[0].Value.ToString();
                double heat = Convert.ToDouble(dataGridView1.Rows[lastRowIndex].Cells[1].Value);

                chart1.Series["Temperature"].Points.AddXY(t_time, heat);

                chart1.ResetAutoValues();
            }

        }
    }
}


/* kolonları oluşturdun 
 * line okudun 
 * k aldın ır aldın
 * ikisinde alınca yeni bir row açıp gerlüğki indexe yerleştiriceksin
*/