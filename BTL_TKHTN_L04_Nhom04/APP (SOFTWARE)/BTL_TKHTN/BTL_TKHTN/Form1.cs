using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Deployment.Application;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace BTL_TKHTN
{
    public partial class BTL_TKHTN : Form
    {
        private enum ReceiveState { WaitingForStart1, WaitingForStart2, WaitingForID, ReceivingData, WaitingForChecksum, WaitingForEnd1, WaitingForEnd2 }
        private ReceiveState currentState = ReceiveState.WaitingForStart1;

        private List<byte> receiveBuffer = new List<byte>();
        private const int FRAME_LENGTH = 10; // [0x15] [0x15] [ID_Data] [Data]x4 [Checksum] [0xAA] [0xAA]

        private const byte ID_TEMP = 0x16;
        private const byte ID_HUM = 0x17;  
        private const byte ID_DUST = 0x18; 
        public BTL_TKHTN()
        {
            InitializeComponent();
            string[] Baudrate = { "2400", "9600", "115200" };
            combox_baud.Items.AddRange(Baudrate);
            if (combox_baud.Items.Contains("9600")) combox_baud.Text = "9600";
            combox_port.DataSource = SerialPort.GetPortNames();
            serCOM.DataReceived += new SerialDataReceivedEventHandler(SerCOM_DataReceived);
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {
        }

        private void button_connect_Click(object sender, EventArgs e)
        {
            if (serCOM.IsOpen)
            {
                serCOM.Close();
                UpdateConnectionUI(false, "NOT CONNECTED", Color.Red);
            }
            else
            {
                try
                { 
                    if (string.IsNullOrEmpty(combox_port.Text) || string.IsNullOrEmpty(combox_baud.Text))
                    {
                        MessageBox.Show("Vui lòng chọn Cổng COM và Baud Rate!", "Lỗi Cấu hình", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    serCOM.PortName = combox_port.Text;
                    serCOM.BaudRate = Convert.ToInt32(combox_baud.Text);
                    serCOM.ReadTimeout = 2000; 
                    serCOM.Open();
                    UpdateConnectionUI(true, "CONNECTED", Color.Green);
                }
                catch (Exception ex)
                {
                    UpdateConnectionUI(false, "FAILED", Color.Orange);
                    MessageBox.Show($"Không thể kết nối tới cổng {combox_port.Text}. Lỗi: {ex.Message}",
                                    "Lỗi Kết nối COM", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }
        private void UpdateConnectionUI(bool isConnected, string statusText, Color statusColor)
        {
            label_status.Text = statusText;
            label_status.ForeColor = statusColor;
            button_connect.Text = isConnected ? "Disconnect" : "Connect";
            combox_port.Enabled = !isConnected;
            combox_baud.Enabled = !isConnected;
        }
        private void SerCOM_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                int bytesToRead = serCOM.BytesToRead;
                byte[] buffer = new byte[bytesToRead];
                serCOM.Read(buffer, 0, bytesToRead);
                this.BeginInvoke(new Action(() =>
                {
                    SerCOM_Dataprocessing(buffer);
                }));
            }
            catch (System.IO.IOException ex)
            {
                this.BeginInvoke(new Action(() =>
                {
                    MessageBox.Show("Kết nối COM bị ngắt đột ngột! Vui lòng kiểm tra cáp.", "Lỗi I/O", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (serCOM.IsOpen) serCOM.Close();
                    UpdateConnectionUI(false, "DISCONNECTED (I/O ERROR)", Color.Red);
                }));
            }
        }

        private void SerCOM_Dataprocessing(byte[] newBytes)
        {
            foreach (byte b in newBytes)
            {
                switch (currentState)
                {
                    case ReceiveState.WaitingForStart1:
                        if (b == 0x15)
                        {
                            receiveBuffer.Clear();
                            currentState = ReceiveState.WaitingForStart2;
                            receiveBuffer.Add(0x15);
                        }
                        break;
                    case ReceiveState.WaitingForStart2:
                        if (b == 0x15)
                        {
                            receiveBuffer.Add(0x15);
                            currentState = ReceiveState.WaitingForID;
                        }
                        else
                        {
                            currentState = ReceiveState.WaitingForStart1;
                            receiveBuffer.Clear();
                        }
                        break;

                    case ReceiveState.WaitingForID:
                        receiveBuffer.Add(b);
                        currentState = ReceiveState.ReceivingData;
                        break;

                    case ReceiveState.ReceivingData:
                        receiveBuffer.Add(b);
                        if (receiveBuffer.Count == 7)
                        {
                            currentState = ReceiveState.WaitingForChecksum;
                        }
                        break;

                    case ReceiveState.WaitingForChecksum:
                        receiveBuffer.Add(b);
                        currentState = ReceiveState.WaitingForEnd1;
                        break;

                    case ReceiveState.WaitingForEnd1:
                        if (b == 0xAA) 
                        { 
                            currentState = ReceiveState.WaitingForEnd2;
                            receiveBuffer.Add(b);
                        }
                        else currentState = ReceiveState.WaitingForStart1;
                        break;

                    case ReceiveState.WaitingForEnd2:
                        if (b == 0xAA)
                        {
                            receiveBuffer.Add(b);
                            if (receiveBuffer.Count == FRAME_LENGTH)
                            {
                                SerCOM_Display(receiveBuffer.ToArray());
                            }
                        }
                        currentState = ReceiveState.WaitingForStart1;
                        receiveBuffer.Clear();
                        break;
                }
            }
        }
        private void SerCOM_Display(byte[] packet)
        {
            if (packet.Length != FRAME_LENGTH)
            {
                return;
            }

            byte id = packet[2];
            byte calculatedChecksum = packet[2];  
            for (int i = 0; i < 4; i++) 
            {
                calculatedChecksum ^= packet[3 + i];
            }
            byte receivedChecksum = packet[7];

            if (calculatedChecksum != receivedChecksum)
            {
                //System.Diagnostics.Debug.WriteLine($"Lỗi Checksum: Gói tin ID 0x{id:X2} không hợp lệ.");
                return;
            }

            byte[] floatBytes = new byte[4];
            Array.Copy(packet, 3, floatBytes, 0, 4);
            float value = BitConverter.ToSingle(floatBytes, 0);

            switch (id)
            {
                case ID_TEMP:
                    textbox_temp.Text = value.ToString("0.00");
                    break;
                case ID_HUM:
                    textbox_hum.Text = value.ToString("0.00");
                    break;
                case ID_DUST:
                    textbox_dust.Text = value.ToString("0.00");
                    break;
                default:
                    System.Diagnostics.Debug.WriteLine($"ID không xác định: 0x{id:X2}");
                    break;
            }
        }
        private void BTL_TKHTN_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (serCOM != null && serCOM.IsOpen)
            {
                serCOM.Close();
            }
        }


    }
}
