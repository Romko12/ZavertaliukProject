using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Project1.Pages;


namespace Project1.Services
{
    public class console
    {
        public void writeNewLine(RichTextBox richTextBox, string message, int TextColorIndex)
        {
            if (TextColorIndex == 1)
            {
                richTextBox.SelectionColor = System.Drawing.Color.Gray;
                richTextBox.Text += DateTime.Now.ToShortTimeString() + ": " ;
                richTextBox.SelectionColor = System.Drawing.Color.Red;
                richTextBox.Text += message + "\n";
            }
            else if (TextColorIndex == 2)
            {
                richTextBox.SelectionColor = System.Drawing.Color.Gray;
                richTextBox.Text += DateTime.Now.ToShortTimeString() + " ";
                richTextBox.SelectionColor = System.Drawing.Color.Green;
                richTextBox.Text += message + "\n";
            }
            else if (TextColorIndex == 3)
            {
                richTextBox.SelectionColor = System.Drawing.Color.Gray;
                richTextBox.Text += DateTime.Now.ToShortTimeString() + " ";
                richTextBox.SelectionColor = System.Drawing.Color.Blue;
                richTextBox.Text += message + "\n";
            }
            else
            {
                richTextBox.SelectionColor = System.Drawing.Color.Gray;
                richTextBox.Text += DateTime.Now.ToShortTimeString() + " ";
                richTextBox.SelectionColor = System.Drawing.Color.Black;
                richTextBox.Text += message + "\n";
            }

        }
        public void writeDamage(RichTextBox richTextBox, int index, int value)
        {
          if (index == 1)
          {
             writeNewLine(richTextBox, "You took " + value + " damage!", 2);
            }
          else if (index == 2)
          {
              writeNewLine(richTextBox, "You took " + value + " damage!", 1);
          }
        }
    }
}
