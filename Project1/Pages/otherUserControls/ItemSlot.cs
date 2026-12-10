using System.Drawing;
using System.Windows.Forms;

namespace Project1.Pages.Inventory_user_controls
{
    public partial class ItemSlot : UserControl
    {
        public int Index; 

        public ItemSlot()
        {
            InitializeComponent();
        }

        public void SetItem(string name, int stat, int price, Image icon)
        {
            lblName.Text = name;
            lblInfo.Text = "Характеристика: " + stat + " | Ціна: " + price;
            pbIcon.Image = icon;
        }
        public void SetActive(bool active)
        {
            btnEquip.Enabled = active;
            if (active)
            {
                lblName.ForeColor = Color.White;
                lblInfo.ForeColor = Color.White;
            }
            else
            {
                lblName.ForeColor = Color.Gray;
                lblInfo.ForeColor = Color.Gray;
            }
        }
    }
}