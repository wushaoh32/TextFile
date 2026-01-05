namespace TextFile
{
    partial class FrmFile
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmFile));
            groupBox1 = new GroupBox();
            btnWriteLine = new Button();
            btnReadAll = new Button();
            btnWriteAll = new Button();
            groupBox2 = new GroupBox();
            btnRemove = new Button();
            btnCopy = new Button();
            btnDel = new Button();
            txtTo = new TextBox();
            txtFrom = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox3 = new GroupBox();
            button9 = new Button();
            button8 = new Button();
            btnShowSubDir = new Button();
            btnShowAllFiles = new Button();
            txtContent = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnWriteLine);
            groupBox1.Controls.Add(btnReadAll);
            groupBox1.Controls.Add(btnWriteAll);
            groupBox1.Location = new Point(345, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(905, 117);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "文本文件读写";
            // 
            // btnWriteLine
            // 
            btnWriteLine.Font = new Font("微软雅黑", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btnWriteLine.Location = new Point(550, 53);
            btnWriteLine.Name = "btnWriteLine";
            btnWriteLine.Size = new Size(170, 40);
            btnWriteLine.TabIndex = 0;
            btnWriteLine.Text = "模拟写入系统日志";
            btnWriteLine.UseVisualStyleBackColor = true;
            btnWriteLine.Click += btnWriteLine_Click;
            // 
            // btnReadAll
            // 
            btnReadAll.Font = new Font("微软雅黑", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btnReadAll.Location = new Point(270, 53);
            btnReadAll.Name = "btnReadAll";
            btnReadAll.Size = new Size(166, 40);
            btnReadAll.TabIndex = 0;
            btnReadAll.Text = "从文本文件中读取";
            btnReadAll.UseVisualStyleBackColor = true;
            btnReadAll.Click += btnReadAll_Click;
            // 
            // btnWriteAll
            // 
            btnWriteAll.Font = new Font("微软雅黑", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btnWriteAll.Location = new Point(60, 53);
            btnWriteAll.Name = "btnWriteAll";
            btnWriteAll.Size = new Size(132, 40);
            btnWriteAll.TabIndex = 0;
            btnWriteAll.Text = "写文本文件";
            btnWriteAll.UseVisualStyleBackColor = true;
            btnWriteAll.Click += btnWriteAll_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnRemove);
            groupBox2.Controls.Add(btnCopy);
            groupBox2.Controls.Add(btnDel);
            groupBox2.Controls.Add(txtTo);
            groupBox2.Controls.Add(txtFrom);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(345, 203);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(905, 151);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "文件操作";
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(626, 104);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(94, 29);
            btnRemove.TabIndex = 2;
            btnRemove.Text = "移动文件";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnCopy
            // 
            btnCopy.Location = new Point(343, 104);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(94, 29);
            btnCopy.TabIndex = 2;
            btnCopy.Text = "复制文件";
            btnCopy.UseVisualStyleBackColor = true;
            btnCopy.Click += btnCopy_Click;
            // 
            // btnDel
            // 
            btnDel.Location = new Point(60, 104);
            btnDel.Name = "btnDel";
            btnDel.Size = new Size(94, 29);
            btnDel.TabIndex = 2;
            btnDel.Text = "删除文件";
            btnDel.UseVisualStyleBackColor = true;
            btnDel.Click += btnDel_Click;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(541, 51);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(280, 27);
            txtTo.TabIndex = 1;
            txtTo.Text = "S:\\Works\\VS2022\\\\Temp\\\\myfile.txt";
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(133, 51);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(217, 27);
            txtFrom.TabIndex = 1;
            txtFrom.Text = "S:\\Works\\VS2022\\\\myfile.txt";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(417, 54);
            label2.Name = "label2";
            label2.Size = new Size(118, 20);
            label2.TabIndex = 0;
            label2.Text = "目的路径文件： ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 54);
            label1.Name = "label1";
            label1.Size = new Size(103, 20);
            label1.TabIndex = 0;
            label1.Text = "源路径文件： ";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(button9);
            groupBox3.Controls.Add(button8);
            groupBox3.Controls.Add(btnShowSubDir);
            groupBox3.Controls.Add(btnShowAllFiles);
            groupBox3.Location = new Point(345, 379);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(905, 175);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "文件目录操作";
            // 
            // button9
            // 
            button9.Location = new Point(440, 103);
            button9.Name = "button9";
            button9.Size = new Size(280, 29);
            button9.TabIndex = 2;
            button9.Text = "删除指定目录下的所有子目录和文件";
            button9.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            button8.Location = new Point(60, 103);
            button8.Name = "button8";
            button8.Size = new Size(223, 29);
            button8.TabIndex = 2;
            button8.Text = "在指定目录下创建一个子目录";
            button8.UseVisualStyleBackColor = true;
            // 
            // btnShowSubDir
            // 
            btnShowSubDir.Location = new Point(440, 37);
            btnShowSubDir.Name = "btnShowSubDir";
            btnShowSubDir.Size = new Size(280, 29);
            btnShowSubDir.TabIndex = 1;
            btnShowSubDir.Text = "显示目录下的所有子目录";
            btnShowSubDir.UseVisualStyleBackColor = true;
            btnShowSubDir.Click += btnShowSubDir_Click;
            // 
            // btnShowAllFiles
            // 
            btnShowAllFiles.Location = new Point(60, 37);
            btnShowAllFiles.Name = "btnShowAllFiles";
            btnShowAllFiles.Size = new Size(223, 29);
            btnShowAllFiles.TabIndex = 0;
            btnShowAllFiles.Text = "显示目录下的所有文件";
            btnShowAllFiles.UseVisualStyleBackColor = true;
            btnShowAllFiles.Click += btnShowAllFiles_Click;
            // 
            // txtContent
            // 
            txtContent.Location = new Point(12, 27);
            txtContent.Multiline = true;
            txtContent.Name = "txtContent";
            txtContent.Size = new Size(327, 527);
            txtContent.TabIndex = 4;
            // 
            // FrmFile
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1262, 721);
            Controls.Add(txtContent);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmFile";
            Text = "文件操作";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Button btnWriteLine;
        private Button btnReadAll;
        private Button btnWriteAll;
        private TextBox txtContent;
        private TextBox txtTo;
        private TextBox txtFrom;
        private Label label2;
        private Label label1;
        private Button btnRemove;
        private Button btnCopy;
        private Button btnDel;
        private Button button9;
        private Button button8;
        private Button btnShowSubDir;
        private Button btnShowAllFiles;
    }
}
