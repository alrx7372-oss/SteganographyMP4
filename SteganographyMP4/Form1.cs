using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SteganographyMP4
{
    public partial class Form1 : Form
    {
        private string filePath = "";
        private const int SIGN_SIZE = 8;

        public Form1()
        {
            InitializeComponent();
        }

        // ---------------- UI ----------------

        private void UpdateProgress(int value, string text = "")
        {
            progressBar.Visible = value > 0 && value < 100;
            progressBar.Value = value;
            if (!string.IsNullOrEmpty(text))
                lblInfo.Text = text;
        }

        // ---------------- File Search ----------------

        private long FindVideoStart(byte[] data)
        {
            for (int i = 0; i < data.Length - 4; i++)
                if (data[i] == 'm' && data[i + 1] == 'd' && data[i + 2] == 'a' && data[i + 3] == 't')
                    return i + 8;

            return 1024;
        }

        private long FindAudioStart(long videoStart)
        {
            return videoStart + 50000;
        }

        // ---------------- LSB ----------------

        private void WriteLSB(byte[] file, byte[] data, long pos)
        {
            int bit = 0;
            for (long i = pos; i < file.Length && bit < data.Length * 8; i++)
            {
                int b = (data[bit / 8] >> (7 - bit % 8)) & 1;
                file[i] = (byte)((file[i] & 0xFE) | b);
                bit++;
            }
        }

        private byte[] ReadLSB(byte[] file, long pos, int size)
        {
            byte[] result = new byte[size];
            int bit = 0;

            for (long i = pos; i < file.Length && bit < size * 8; i++)
            {
                int b = file[i] & 1;
                result[bit / 8] |= (byte)(b << (7 - bit % 8));
                bit++;
            }
            return result;
        }

        // ---------------- Signature ----------------

        private byte[] MakeSignature(int len)
        {
            byte[] sign = new byte[SIGN_SIZE];
            BitConverter.GetBytes(len).CopyTo(sign, 0);
            byte xor = 0;
            foreach (byte b in BitConverter.GetBytes(len))
                xor ^= b;
            for (int i = 4; i < SIGN_SIZE; i++)
                sign[i] = xor;
            return sign;
        }

        private int GetLength(byte[] sign)
        {
            int len = BitConverter.ToInt32(sign, 0);
            byte xor = 0;
            foreach (byte b in BitConverter.GetBytes(len))
                xor ^= b;
            return sign[4] == xor ? len : -1;
        }

        // ---------------- Buttons ----------------

        private void BtnSelect_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog.FileName;
                lblFile.Text = Path.GetFileName(filePath);
            }
        }

        private void BtnEncode_Click(object sender, EventArgs e)
        {
            byte[] file = File.ReadAllBytes(filePath);
            byte[] msg = Encoding.UTF8.GetBytes(txtMessage.Text);

            long video = FindVideoStart(file);
            long audio = FindAudioStart(video);

            WriteLSB(file, MakeSignature(msg.Length), audio);
            WriteLSB(file, msg, video);

            saveFileDialog.Filter = "MP4|*.mp4";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
                File.WriteAllBytes(saveFileDialog.FileName, file);

            MessageBox.Show("Сообщение скрыто");
        }

        private void BtnDecode_Click(object sender, EventArgs e)
        {
            byte[] file = File.ReadAllBytes(filePath);

            long video = FindVideoStart(file);
            long audio = FindAudioStart(video);

            int len = GetLength(ReadLSB(file, audio, SIGN_SIZE));
            if (len <= 0) return;

            txtMessage.Text = Encoding.UTF8.GetString(ReadLSB(file, video, len));
        }

        private void TxtMessage_TextChanged(object sender, EventArgs e)
        {
            lblLength.Text = $"Длина: {txtMessage.Text.Length}";
        }
    }
}
