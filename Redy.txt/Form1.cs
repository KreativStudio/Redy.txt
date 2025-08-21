using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Redy.txt
{

    
   public partial class Form1 : Form
   {
    public static string ReplaceMarkdownCharsWithSpaces(string text)
    {
     char[] charsToReplace = { '_', '*', '[', ']', '(', ')', '~', '`', '>', '#', '+', '-', '=', '|', '{', '}' };
    
     foreach (char c in charsToReplace)
     {
        text = text.Replace(c.ToString(), "");
     }
    
     return text;
    }
        public Form1()
        {
            InitializeComponent();
            MessageBox.Show("Перед началом работы  вставьте текст в файл RedyTxt", "Info", MessageBoxButtons.OKCancel, MessageBoxIcon.Stop);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string path = @"C:\Users\ASUser\Desktop\Redy.txt\RedyTxt.txt";
            if (File.Exists(path))
            {
                string line = File.ReadAllText(path);
                label1.Text = line;
                Thread.Sleep(1000);

               
                string cleanedLine = ReplaceMarkdownCharsWithSpaces(line);

                File.WriteAllText(path, cleanedLine);
                progressBar1.Value = 100;
                label1.Text = cleanedLine;

            }
            else
            {
                MessageBox.Show("Error 404: File Not Found", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
