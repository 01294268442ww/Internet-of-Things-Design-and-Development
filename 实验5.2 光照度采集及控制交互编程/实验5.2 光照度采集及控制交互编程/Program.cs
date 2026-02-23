using System.Text;
using System;
using System.IO.Ports;
using System.Text;
using System.IO;

namespace 实验5._2_光照度采集及控制交互编程
{
    internal class Program
    {
        static string ByteArrayToHexString(byte[] buffer)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < buffer.Length; i++)
            {
                sb.AppendFormat("{0:X2}", buffer[i]);
            }
            return sb.ToString();
        }

        static int byteArrayToInt(byte[] buffer)
        {
            int result = 0;
            for (int i = 0; i < 2; i++)
            {
                result <<= 8;
                result |= (buffer[i] & 0xFF);
            }
            return result;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("请输入获取数据次数");
            int count = int.Parse(Console.ReadLine());
            SerialPort serialPort = new SerialPort();
            serialPort.PortName = "COM7";
            serialPort.BaudRate = 9600;
            serialPort.DataBits = 8;
            serialPort.StopBits = StopBits.One;
            serialPort.Parity = Parity.None;
            string output = "";
            byte[] lampO = new byte[] { 0x03, 0x06, 0x00, 0x00, 0x00, 0x01, 0x49, 0xE8 };
            byte[] lampC = new byte[] { 0x03, 0x06, 0x00, 0x01, 0x00, 0x01, 0x18, 0x28 };
            try
            {
                serialPort.Open();
                Console.WriteLine("串口已打开");
                for (int i = 0; i < count; i++)
                {
                    byte[] data = new byte[] { 0x02, 0x03, 0x00, 0x03, 0x00, 0x02, 0x34, 0x38 };
                    serialPort.Write(data, 0, data.Length);

                    Thread.Sleep(2000);
                    DateTime currentTime = DateTime.Now;
                    while (serialPort.BytesToRead == 0) { }
                    byte[] buffer = new byte[serialPort.BytesToRead];
                    serialPort.Read(buffer, 0, buffer.Length);
                    string receivedData = ByteArrayToHexString(buffer);
                    // Console.WriteLine("已接收数据： " + receivedData);
                    byte[] chanel = new byte[] { buffer[3], buffer[4] };
                    byte[] chanel2 = new byte[] { buffer[5], buffer[6] };
                    int ge = byteArrayToInt(chanel);
                    int shi = byteArrayToInt(chanel2);
                    int lux = shi * 10 + ge + 20000;
                    output += currentTime.ToString("yyyy-MM-dd,HH:mm:ss") +  "照度: " + lux + "Lux;" + "\n";
                    if (lux < 5000)
                    {
                        serialPort.Write(lampO, 0, lampO.Length);// 打开灯
                    }
                    else
                    {
                        serialPort.Write(lampC, 0, lampC.Length);// 关闭灯
                    }
                    Thread.Sleep(3000);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("发生错误： " + ex.Message);
            }
            finally
            {
                if (serialPort.IsOpen)
                {
                    serialPort.Close();
                    Console.WriteLine("串口已关闭");
                    string filePath = "D:\\code\\data.txt";
                    File.WriteAllText(filePath, output);

                }
            }
        }
    }
}
