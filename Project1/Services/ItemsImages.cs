using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project1.Services
{
    internal class ItemsImages
    {
        public static List<Image> ArmorImages = new List<Image>()
        {Properties.Resources.IronArmor, Properties.Resources.GoldArmor, Properties.Resources.DiamondArmor};

        public static List<Image> WeaponImages = new List<Image>()
        {Properties.Resources.IronSword, Properties.Resources.GoldSword, Properties.Resources.DiamondSword, Properties.Resources.IronWand,
            Properties.Resources.GoldWand, Properties.Resources.DiamondWand};
        public static List<Image> PotionImages = new List<Image>()
            {Properties.Resources.HealPotion, Properties.Resources.DamagePotion};

    }
}
