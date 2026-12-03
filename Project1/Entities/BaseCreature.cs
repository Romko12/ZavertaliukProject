using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project1.Entities.enemies
{
    public class BaseCreature : BaseEntity
    {
        public Random random = new Random();
        private protected int Hp = 100;
        private protected int MaxHp = 100;
        private protected int Attack = 5;
        private protected int criticalChance = 5;
        private protected int Defense = 0;

        public BaseCreature(string name, int attack) : base(name)
        {
            Hp = MaxHp = 100;
            Attack = attack;
            criticalChance = 10;
            Defense = 0;
        }

        public void increaseHp(int hp)
        {
            Hp += hp;
            if (Hp >= MaxHp)
            {
                Hp = MaxHp;
            }
        }
        public void decreaseHp(int hp)
        {
            Hp -= hp;
            if (Hp <= 0)
            {
                Hp = 0;
            }
        }
        public int getHp() => Hp;
        public int getMaxHp() => MaxHp;
        public void setHp(int HpValue)
        {
            Hp = HpValue;
        }

        public void setDefense(int DefenseValue)
        {
            Defense = DefenseValue;
        }
        public int getDefense() => Defense;

        public void setAttack(int AttackValue)
        {
            Attack = AttackValue;
        }

        public int getAttack() => Attack;

        public void CheckCritical(Form1 mainForm, RichTextBox richTextBox)
        {
            mainForm.console.writeNewLine(richTextBox, this.GetName() + " performed a critical hit!", 3);
            int chance = random.Next(0, 100);
            if (chance < criticalChance)
            {
                Attack *= 2;
            }
        }
    }
}