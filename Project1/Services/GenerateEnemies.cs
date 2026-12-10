using Project1.Entities.enemies;
using Project1.Entities.shopItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project1.Services
{
    internal class GenerateEnemies
    {
        public class Enemy : BaseCreature
        {
            int moneyReward;
            public Enemy(string name, int attack, int moneyReward) : base(name, attack)
            {
                this.moneyReward = moneyReward;
            }
            public int getReward() => moneyReward;
            public void checkEnemyRandomMove(RichTextBox richTextBox, Enemy enemy, Player player, Form1 mainForm, bool LowRoundEnabled)
            {
                Random random = new Random();
                int randomNumber = random.Next(1, 101);
                if (randomNumber <= 50 && enemy.getHp() < 30 && LowRoundEnabled == false)
                {
                    if (enemy.getHp() + 20 > enemy.getMaxHp())
                    {
                        enemy.setHp(enemy.getMaxHp());
                    }
                    else
                    {
                        enemy.increaseHp(20);
                    }
                    mainForm.console.writeNewLine(richTextBox, enemy.GetName() + " used a healing potion for 20 HP!", 3);
                }
                else if (randomNumber < 15 )
                {
                    enemy.increaseHp(player.getAttack());
                    mainForm.console.writeNewLine(richTextBox, enemy.GetName() +" blocked the attack!", 3);
                }
                else if (randomNumber < 30 && LowRoundEnabled == false)
                {

                    enemy.setAttack(enemy.getAttack() + 5);
                    mainForm.console.writeNewLine(richTextBox, enemy.GetName() + " used a damage potion for 5 extra damage!", 3);
                }
            }
        }
        public static Enemy GenerateEnemy(string name, int attack, int moneyReward)
        {
            return new Enemy(name, attack, moneyReward);
        }
    }
}
