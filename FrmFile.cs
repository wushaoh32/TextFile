//引入命名空间
using System.IO;
namespace TextFile
{
    public partial class FrmFile : Form
    {
        public FrmFile()
        {
            InitializeComponent();
        }
        //写入文件
        private void btnWriteAll_Click(object sender, EventArgs e)
        {
            //[1]创建文件流
            FileStream fs = new FileStream("S:\\Works\\VS2022\\myfile.txt", FileMode.Create);
            //[2]创建写入器 
            StreamWriter sw = new StreamWriter(fs);
            //[3]以流的方式写入数据
            sw.Write(this.txtContent.Text.Trim());
            //[4]关闭写入器
            sw.Close();
            //[5]关闭文件流
            fs.Close();
        }

        private void btnReadAll_Click(object sender, EventArgs e)
        {
            //【1】创建文件流
            FileStream fs = new FileStream("S:\\Works\\VS2022\\myfile.txt", FileMode.Open);
            //【2】创建读取器
            StreamReader sr = new StreamReader(fs);
            //【3】以流的方式读取数据
            this.txtContent.Text = sr.ReadToEnd();
            //关闭读取器
            sr.Close();
            //关闭文件流
            fs.Close();
        }

        private void btnWriteLine_Click(object sender, EventArgs e)
        {
            //[1]创建文件流
            FileStream fs = new FileStream("S:\\Works\\VS2022\\myfile.txt", FileMode.Append);
            //[2]创建写入器
            StreamWriter sr = new StreamWriter(fs);
            //[3]以流的方式逐行写入数据(日志)
            sr.WriteLine(DateTime.Now.ToString() + "[文件操作正常]");
            //[4]关闭写入器
            sr.Close();
            //[5]关闭文件流
            fs.Close();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            //File是一个静态类
            File.Delete(this.txtFrom.Text.Trim());
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (File.Exists(this.txtTo.Text.Trim()))//首先判断文件是否存在
            {
                File.Delete(this.txtTo.Text.Trim());//删除文件
            }
            File.Copy(this.txtFrom.Text.Trim(), this.txtTo.Text.Trim());
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            //首先判断目标路径文件是否存在
            if (File.Exists(txtTo.Text.Trim()))
            {
                File.Delete(this.txtTo.Text.Trim());
            }
            if (File.Exists(txtFrom.Text.Trim()))
            {
                //移动文件
                File.Move(this.txtFrom.Text.Trim(), this.txtTo.Text.Trim());
            }
            else
            {
                MessageBox.Show("文件不存在！");
            }
        }
        //只能显示具体的文件
        private void btnShowAllFiles_Click(object sender, EventArgs e)
        {
            string[] files = Directory.GetFiles("S:\\Works\\VS2022\\Packages\\_Instances\\0cc75426");
            this.txtContent.Clear();
            foreach (string item in files)
            {
                this.txtContent.Text += item + "\r\n";
            }
        }

        private void btnShowSubDir_Click(object sender, EventArgs e)
        {
            string[] dirs = Directory.GetDirectories("S:\\Works\\VS2022\\Packages");
            this.txtContent.Clear();
            foreach(string item)
        }
    }
}
