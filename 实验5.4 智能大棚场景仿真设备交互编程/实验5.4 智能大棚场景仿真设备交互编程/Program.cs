using System.Net.Sockets;
using System.Text;
using System;


namespace 实验5._4_智能大棚场景仿真设备交互编程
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
        private static double AnalyticData(byte[] buffer)
        {
            int flag = buffer[1] & 128;
            double value = 0;
            string data = ByteArrayToHexString(buffer);
            if (flag == 0)
            {
                uint result = Convert.ToUInt16(data.Substring(4), 16);
                value = result;
            }
            else
            {
                int result = Convert.ToInt16(data.Substring(4), 16);
                value = result;
            }
            for (int i = 0; i < (buffer[1] & 0xF); i++)
            {
                value /= 10.0;
            }
            return value;
        }

        static void enquiry()
        {
            Console.WriteLine("请输入获取数据次数");
            int count = int.Parse(Console.ReadLine());
            // 设置服务器的IP地址和端口号
            string serverIP = "192.168.137.124";
            int serverPort = 10005;

            // 创建TCP客户端
            TcpClient client = new TcpClient(serverIP, serverPort);
            string output = "";
            // 获取网络流
            NetworkStream stream = client.GetStream();
            for (int i = 0; i < count; i++)
            {
                // 向服务器发送数据
                byte[] dataToSend = { 0x15, 0x01, 0x00, 0x00, 0x00, 0x06, 0x01, 0x03, 0x00, 0x00, 0x00, 0x0A };
                stream.Write(dataToSend, 0, dataToSend.Length);
                Console.Write("进行第" + (i+1) + "次数据获取: ");
                DateTime currentTime = DateTime.Now;
                // 读取服务器发送的数据
                byte[] buffer = new byte[29];
                while (stream.Read(buffer, 0, buffer.Length)== 0) ;
                Console.WriteLine(ByteArrayToHexString(buffer));
                byte[] temp = { buffer[9], buffer[10], buffer[11], buffer[12] };
                byte[] shidu = { buffer[13], buffer[14], buffer[15], buffer[16] };
                byte[] zhaodu = { buffer[17], buffer[18], buffer[19], buffer[20] };
                byte[] tushi = { buffer[21], buffer[22], buffer[23], buffer[24] };
                byte[] co2 = { buffer[25], buffer[26], buffer[27], buffer[28] };
                output += currentTime.ToString("yyyy-MM-dd,HH:mm:ss") +  " 温度: " + AnalyticData(temp) + " ℃" +  " 湿度: "
                    + AnalyticData(shidu) + " %RH " + " 照度: " + AnalyticData(zhaodu) + " Lux" + " 土壤温度: "
                    + AnalyticData(tushi) + " ℃" + AnalyticData(co2) + " PPm" + ";\n";
            }
            // 关闭连接
            stream.Close();
            client.Close();
            string filePath = "D:\\code\\data.txt";
            Console.WriteLine("数据已保存在: " +  filePath);
            File.WriteAllText(filePath, output);
        }
        static void control()
        {
            // 设置服务器的IP地址和端口号
            string serverIP = "192.168.137.124";
            int serverPort = 10005;
            // 创建TCP客户端
            TcpClient client = new TcpClient(serverIP, serverPort);
            string output = "";
            // 获取网络流
            NetworkStream stream = client.GetStream();
            // 向服务器发送数据
            byte[] dataToSend = { 0x15, 0x01 ,0x00 ,0x00 ,0x00 ,0x0B ,0x01 ,0x10 ,0x00 ,0x00 ,0x00 ,0x08 ,0x10 ,
                0xA1 ,0x40 ,0xFF ,0xFF ,0xA2 ,0x40,0xFF ,0xFF ,0xA3 ,0x40 ,0x00 ,0x00 ,0xA4 ,0x40 ,0x00, 0x00 };

            Console.WriteLine("请输入要控制的开关量: (输入1，2，3，4 逗号分割)");
            string input = Console.ReadLine();
            input.Split(' ');
            input.Split(',');
            for (int i = 0; i < input.Length; i++) 
            {
                Console.WriteLine(input[i] + " (开1: 关0）");
                int op = int.Parse(Console.ReadLine());
                switch (input[i])
                {
                    case '1':
                        if (op == 1)
                        {
                            dataToSend[15] = 0xFF;
                            dataToSend[16] = 0xFF;
                        }else
                        {
                            dataToSend[15] = 0x0;
                            dataToSend[16] = 0x0;
                        }
                        break;
                    case '2':
                        if (op == 1)
                        {
                            dataToSend[19] = 0xFF;
                            dataToSend[20] = 0xFF;
                        }
                        else
                        {
                            dataToSend[19] = 0x0;
                            dataToSend[20] = 0x0;
                        }
                        break;
                    case '3':
                        if (op == 1)
                        {
                            dataToSend[23] = 0xFF;
                            dataToSend[24] = 0xFF;
                        }
                        else
                        {
                            dataToSend[23] = 0x0;
                            dataToSend[24] = 0x0;
                        }
                        break;
                    case '4':
                        if (op == 1)
                        {
                            dataToSend[27] = 0xFF;
                            dataToSend[28] = 0xFF;
                        }
                        else
                        {
                            dataToSend[27] = 0x0;
                            dataToSend[28] = 0x0;
                        }
                        break;
                }
            }

            stream.Write(dataToSend, 0, dataToSend.Length);
            byte[] buffer = new byte[10];
            while (stream.Read(buffer, 0, buffer.Length)== 0) ;
            Console.WriteLine(ByteArrayToHexString(buffer));
            stream.Close();
            client.Close();
        }
        static void Main(string[] args)
        {
            Console.WriteLine("请输入要选择的功能: ");
            Console.WriteLine("1: 打开通道----------- 2: 数据查询");
            int input = int.Parse(Console.ReadLine());
            switch (input)
            {
                case 1:
                    control();
                    break;
                case 2:
                    enquiry();
                    break;
                default:
                    break;
            }
        }
    }
}
