using System;
using System.IO.Ports;
using System.Text;
using System.IO;
namespace ConsoleApp1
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

        public static int byteArrayToInt(byte[] buffer)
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
            byte[] fanO = new byte[] { 0x03, 0x06, 0x00, 0x02, 0x00, 0x01, 0xE8, 0x28 };
            byte[] fanC = new byte[] { 0x03, 0x06, 0x00, 0x03, 0x00, 0x01, 0xB9, 0xE8 };
            byte[] lampO = new byte[] { 0x03, 0x06, 0x00, 0x00, 0x00, 0x01, 0x49, 0xE8 };
            byte[] lampC = new byte[] { 0x03, 0x06, 0x00, 0x01, 0x00, 0x01, 0x18, 0x28 };
            try
            {
                serialPort.Open();
                Console.WriteLine("串口已打开");
                for (int i = 0; i < count; i++)
                {
                    byte[] data = new byte[] { 0x01, 0x04, 0x00, 0x00, 0x00, 0x08, 0xF1, 0xCC };
                    serialPort.Write(data, 0, data.Length);

                    Thread.Sleep(2000);
                    DateTime currentTime = DateTime.Now;
                    while (serialPort.BytesToRead == 0) { }
                    byte[] buffer = new byte[serialPort.BytesToRead];
                    serialPort.Read(buffer, 0, buffer.Length);
                    string receivedData = ByteArrayToHexString(buffer);
                    // Console.WriteLine("已接收数据： " + receivedData);
                    byte[] chanel = new byte[] { buffer[3], buffer[4] };
                    double circuit = 28*(byteArrayToInt(chanel) * 20.0) / 65535;
                    double tmpe = 28*byteArrayToInt(chanel) * 100.0 / 65535;
                    tmpe -= 57;
                    output += currentTime.ToString("yyyy-MM-dd,HH:mm:ss") +  "电流: " + circuit + "mA" + "   " + "温度: " + tmpe + " ℃;" + "\n";
                    if (tmpe > 10)
                    {
                        serialPort.Write(fanO, 0, fanO.Length);// 打开风扇
                    }
                    else
                    {
                        serialPort.Write(fanC, 0, fanC.Length);// 打开风扇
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
