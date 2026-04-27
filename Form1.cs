using BitMiracle.LibTiff.Classic;
using Google.Protobuf.WellKnownTypes;
using Excel = Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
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
                float k_val = 0;
                float ir_val = 0;
                time++;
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


                            ir_val = float.Parse(valueText);

                            listBox2.Items.Add(ir_val);
                            // dataGridView1.Rows[time].Cells[2].Value = ir_val;




                            //if (float.TryParse(valueText, out float value))
                            //{
                            //    listBox2.Items.Add(value);

                            //    //dataGridView1.Rows[0].Cells[0].Value = time;
                            //    dataGridView1.Rows.Add(time, value2 , value );


                            //}
                            //else if (float.TryParse(valueText,out float value3))
                            //{
                            //    listBox2.Items.Add(value3);
                            //    dataGridView1.Rows.Add(time,"", value3);
                            //}
                            //else if (float.TryParse(valueText,out float value4))
                            //{
                            //    listBox3.Items.Add(value4);
                            //    dataGridView1.Rows.Add(time, value4, "");
                            //}
                        }
                        else if (item.StartsWith("K-Type Heat:"))
                        {
                            string valueText = item.Replace("K-Type Heat: ", "").Trim();
                            valueText = valueText.Replace(".", ",").Trim();


                            k_val = float.Parse(valueText);
                            //  dataGridView1.Rows[time].Cells[1].Value = value;

                            listBox3.Items.Add(k_val);

                        }

                        //if (item.StartsWith("K-Type Heat:"))
                        //{
                        //    string valueText2 = item.Replace("K-Type Heat:", "").Trim();
                        //    valueText2 = valueText2.Replace(".", ",").Trim();

                        //    if (float.TryParse(valueText2, out float value2))
                        //    {
                        //        listBox3.Items.Add(value2);
                        //        dataGridView1.Rows.Add(time, value2, "");

                        //    }
                        //}




                    }

                    dataGridView1.Rows.Add(time, k_val, ir_val);

                }));


            }
            catch { }
            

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
            var series = chart1.Series.Add("Sıcaklık");
            series.ChartType = SeriesChartType.Spline;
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
        private void button1_click(object sender, EventArgs e)
        {
            DataGridView dgv = dataGridView1;
            Excel.Application excelApp = new Excel.Application();
            if (excelApp == null)
            {
                MessageBox.Show("Excel yüklü değil!");
                return;
            }
            else
            {
                MessageBox.Show("Excel'e Aktarıldı.");
            }
            Excel.Workbook workbook = excelApp.Workbooks.Add(System.Type.Missing);
            Excel.Worksheet worksheet = (Excel.Worksheet)workbook.ActiveSheet;
            worksheet.Name = "Veri Aktarımı";
            // Başlıkları (Sütun İsimlerini) Aktarma
            for (int i = 1; i < dgv.Columns.Count + 1; i++)
            {
                worksheet.Cells[1, i] = dgv.Columns[i - 1].HeaderText;
            }

            // Veri Satırlarını Aktarma
            for (int i = 0; i < dgv.Rows.Count; i++)
            {
                for (int j = 0; j < dgv.Columns.Count; j++)
                {
                    // Hücre boş değilse aktar
                    if (dgv.Rows[i].Cells[j].Value != null)
                    {
                        worksheet.Cells[i + 2, j + 1] = dgv.Rows[i].Cells[j].Value.ToString();
                    }
                }
            }

            // Excel'i görünür yapma
            excelApp.Visible = true;
            
            
        }


            


        private void timer1_Tick(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 1)
            {
                int lastRowIndex = dataGridView1.Rows.Count - 2;
                var cellValue = dataGridView1.Rows[lastRowIndex].Cells[0].Value;
                if (cellValue != null)
                {
                    string t_time = cellValue.ToString();
                    var heatValue = dataGridView1.Rows[lastRowIndex].Cells[2].Value;
                    
                    
                    double heat = Convert.ToDouble(heatValue);
                    chart1.Series["Sıcaklık"].Points.AddXY(t_time, heat);
                    chart1.ResetAutoValues();
                    
                }
            }

        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}


