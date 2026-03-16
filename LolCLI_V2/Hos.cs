using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LolCLI_V2
{
    public class Hos
    {
        public string Name { get; private set; }
        public string Title { get; private set; }
        public string Category { get; private set; }
        public string Blurb { get; private set; }
        public double HP { get; private set; }
        public double HPPerlevel { get; private set; }
    
    public Hos(string sor)
        {
            string[] temp = sor.Split(';');
            Name = temp[0];
            Title = temp[1];
            Category = temp[2];
            Blurb = temp[3];
            HP = double.Parse(temp[4]);
            HPPerlevel = double.Parse(temp[5]);
            
        
        }
        public double HpErtek(int level)
        {
            if (1 <= level && 18 >= level)
            {
                return HP + (level - 1) * HPPerlevel;
            }
            else
            {
                return -1;
            }
        }
    }
}
