using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace winforms_pract14_romanov
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string bucket = "";
            Stack<int> indexStack = new Stack<int>();

            for (int i = 0; i < textBox1.Text.Length; i++)
            {
                if (textBox1.Text[i] == '(' || textBox1.Text[i] == ')')
                {
                    bucket += textBox1.Text[i];
                    indexStack.Push(i);
                }


            }

            int countleft = 0;
            int countright = 0;
            int count = 0;
            int[] IndexArray = indexStack.ToArray();

            for (int i = IndexArray.Length - 1; i >= 0; i--)
            {
                if (bucket[i] == '(' && countleft == 0)
                {
                    countleft++;
                    IndexArray[count] = -1;
                    count++;
                }
                else if (bucket[i] == ')' && countright == 0)
                {
                    countright++;
                    IndexArray[count] = -1;
                    count++;
                }
                else
                { count++; }

                
            }

            string indexbucket = "";
            for (int i = 0; i < IndexArray.Length; i++)
            {
                if (IndexArray[i] != -1)
                {
                    indexbucket += IndexArray[i] + " ";
                    textBox1.Text = textBox1.Text.Remove(IndexArray[i], 1);
                    textBox1.Text = textBox1.Text.Insert(IndexArray[i], " ");
                    error_label.Text = $"Лишние скобки в {indexbucket} позициях";
                }
            }

            textBox1.Text = textBox1.Text.Replace(" ", "");


            using (StreamWriter sw = File.AppendText("t.text"))
            {
                sw.WriteLine(textBox1.Text);
            }
            
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < textBox1.Text.Length;)
            {
                if (char.IsLetter(textBox1.Text[i]))
                {
                    textBox1.Text = textBox1.Text.Remove(i, 1);
                    textBox1.SelectionStart = textBox1.Text.Length;
                }
                else
                {
                    i++;
                }
            }

            
        }
    }
}
