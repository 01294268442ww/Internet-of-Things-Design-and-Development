using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;
using System.Threading;
using System.IO;

namespace 实验5._3_电参表仿真设备交互编程
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); 
            string[] portNames = SerialPort.GetPortNames();
            for(int i = 0; i < portNames.Length; i++)
            {
                comboBox1.Items.Add(portNames[i]); 
            }
        }

        static string ByteArrayToHexString(byte[] buffer)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < buffer.Length; i++)
            {
                sb.AppendFormat("{0:X2}", buffer[i]);
            }
            return sb.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            SerialPort serialPort = new SerialPort();
            serialPort.PortName = comboBox1.SelectedItem.ToString();
            serialPort.BaudRate = 9600;
            serialPort.DataBits = 8;
            serialPort.StopBits = StopBits.One;
            serialPort.Parity = Parity.None;
            string output = "";
            byte[] byteArray = new byte[] { 0x01, 0x04, 0x00, 0x00, 0x00, 0x08, 0xF1, 0xCC };
            try
            {
                serialPort.Open();
                int size = int.Parse(textBox1.Text);
                for(int i = 0; i < size; i++) 
                {
                    serialPort.Write(byteArray,0,byteArray.Length);
                    int bytesToRead = serialPort.BytesToRead;
                    if (bytesToRead > 0)
                    {
                        byte[] buffer = new byte[bytesToRead];
                        serialPort.Read(buffer, 0, bytesToRead);
                        string receivedData = ByteArrayToHexString(buffer);
                        DateTime currentTime = DateTime.Now;
                        output += currentTime.ToString("yyyy-MM-dd,HH:mm:ss +");
                        output += receivedData + ";\n";
                        Thread.Sleep(1000);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("发生错误： " + ex.Message);
            }
            finally
            {
                if (serialPort.IsOpen)
                {
                    serialPort.Close();
                    MessageBox.Show("串口已关闭");
                    string filePath = "D:\\code\\data.txt";
                    using (StreamWriter writer = new StreamWriter(filePath))
                    {
                        writer.Write(output);
                        MessageBox.Show("已经将获取数据保存到" + filePath);
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = true; // 确定可以打开多个文件
            ofd.Title = "请选择文件";
            ofd.Filter = "txt格式（*.txt）|*.txt|所有文件|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string file = ofd.FileName;
                richTextBox1.AppendText(file + "\n"); // 显示路径
                richTextBox1.AppendText("WT310 返回数据: " + "\n");
                System.IO.StreamReader streamReader = new System.IO.StreamReader(file, System.Text.Encoding.Default);
                String data = streamReader.ReadToEnd().TrimStart();
                String[] substrings = data.Split('\n');
                String output = "";
                // 解析数据
                for(int i = 0; i < substrings.Length; i++)
                {
                    int spaceIndex = substrings[i].IndexOf(" ");
                    output += "第" + (i + 1) + "组数据: ";
                    output += substrings[i].Substring(0, spaceIndex+1) + "\n";
                    String[] factors = substrings[i].Substring(spaceIndex+1).Split(',');
                    double number = Double.Parse(factors[0]);
                    output += "电压: " + number + "\n";

                    number = Double.Parse(factors[1]);
                    output += "电流: " + number + "\n";

                    number += Double.Parse(factors[2]);
                    output += "功率: " + number + "\n" ;

                    number = Double.Parse(factors[3]);
                    output += "频率: " + number + "\n";

                    number = Double.Parse(factors[4]);
                    output += "耗电量: " + number + "\n";
                    string o = factors[5].Substring(0, factors[5].Length - 2);
                    number = Double.Parse(factors[5].Substring(0, factors[5].Length - 2));
                    output += "功率因数: " + number + "\n\n";
                }

                richTextBox1.AppendText(output + "\n");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
