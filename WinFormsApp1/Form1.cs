using brain;
using ImagePr;
using Newtonsoft.Json;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        simpleBrain1 br = new simpleBrain1();

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            var res = ofd.ShowDialog();

            if (res == DialogResult.OK)
            {
                StreamReader sr = new StreamReader(ofd.FileName);
                var d = sr.ReadToEnd();
                sr.Close();

                var kk = JsonConvert.DeserializeObject<float[,]>(d);

                br.LoadCurrentValues(kk);
                RefreshModelInfo();
            }
        }

        private void LoadImageClick(object sender, EventArgs e)
        {
            if (!br.dataIsSet)
            {
                return;
            }

            OpenFileDialog ofd = new OpenFileDialog();
            var res = ofd.ShowDialog();

            if (res == DialogResult.OK)
            {
                var matrix = ImageProcessor.LoadImage(ofd.FileName);
                bool pred = br.MakePrediction(matrix.GetData());

                var result = MessageBox.Show("Box?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                bool isPredicted = result == DialogResult.Yes;

                br.Correction(matrix.GetData(), isPredicted);

                label1.BackColor = pred ? Color.Green : Color.Red;

                RefreshModelInfo();
            }
        }

        private void RefreshModelInfo()
        {
            var info = br.ExportModel();

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < info.GetLength(0); i++)
            {
                for (int j = 0; j < info.GetLength(1); j++)
                {
                    var w = info[i, j];
                    sb.Append(w.ToString("0.0") + " ");
                }
                sb.AppendLine();
            }

            this.textBox1.Text = sb.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            float[,] v = new float[20, 20];

            for (int i = 0; i < v.GetLength(0); i++)
            {
                for (int j = 0; j < v.GetLength(1); j++)
                {
                    v[i, j] = 0.5F;
                }
            }

            br.LoadCurrentValues(v);
            RefreshModelInfo();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            var res = sfd.ShowDialog();

            if (res == DialogResult.OK)
            {
                var aa = JsonConvert.SerializeObject(br.ExportModel());

                StreamWriter sw = new StreamWriter(sfd.FileName);
                sw.WriteLine(aa.ToString());

                sw.Close();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (!br.dataIsSet)
            {
                return;
            }

            OpenFileDialog ofd = new OpenFileDialog();
            var res = ofd.ShowDialog();

            if (res == DialogResult.OK)
            {
                var matrix = ImageProcessor.LoadImage(ofd.FileName);
                bool pred = br.MakePrediction(matrix.GetData());

                label1.BackColor = pred ? Color.Green : Color.Red;
            }
        }
    }
}
