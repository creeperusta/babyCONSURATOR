using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace baby
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void spawnbtn_Click(object sender, EventArgs e)
        {
            baby baby = new baby();
            baby.name = namebox.Text;
            MessageBox.Show("A baby named " + baby.name + " has been spawned at " + baby.dateTime.ToString());
        }
    }
}
