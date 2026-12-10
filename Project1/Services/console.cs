using Project1.Pages;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Project1.Services
{
    public class console
    {
        public void writeNewLine(RichTextBox richTextBox, string message, int TextColorIndex)
        {
            Color messageColor = Color.Black;

            if (TextColorIndex == 1)
            {
                messageColor = Color.Red;
            }
            else if (TextColorIndex == 2)
            {
                messageColor = Color.Green;
            }
            else if (TextColorIndex == 3)
            {
                messageColor = Color.Blue;
            }

            richTextBox.SelectionStart = richTextBox.TextLength;
            richTextBox.SelectionLength = 0;

            richTextBox.SelectionColor = Color.Gray;
            richTextBox.AppendText(DateTime.Now.ToShortTimeString() + ": ");

            richTextBox.SelectionColor = messageColor;
            richTextBox.AppendText(message + Environment.NewLine);
        }
        public void writeDamage(RichTextBox richTextBox, int index, int value)
        {
          if (index == 1)
          {
             writeNewLine(richTextBox, "You took " + value + " damage!", 2);
            }
          else if (index == 2)
          {
              writeNewLine(richTextBox, "Enemy took " + value + " damage!", 1);
          }
        }
    }
}
