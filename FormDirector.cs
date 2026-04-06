using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LR2_akimov_1.ModelEF;

namespace LR2_akimov_1
{
    public partial class FormDirector : Form
    {
        public FormDirector()
        {
            InitializeComponent();
        }

        private void FormDirector_Load(object sender, EventArgs e)
        {
            Model1 model = new Model1();
            labelNames.Text = Form1.Enter_User.First_Name + " " + Form1.Enter_User.Second_Name;
            labelRole.Text = model.Roles.First(x => x.ID == Form1.Enter_User.RoleID).Name;
            pictureBox1.Image = Image.FromFile(@"Photo\" + Form1.Enter_User.Pictures);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void FormParent_Load(object sender, EventArgs e)
        {
            Model1 model = new Model1();
            labelNames.Text = Form1.Enter_User.First_Name + " " + Form1.Enter_User.Second_Name;
            labelRole.Text = model.Roles.First(x => x.ID == Form1.Enter_User.RoleID).Name;
            pictureBox1.Image = Image.FromFile(@"Photo\" + Form1.Enter_User.Pictures);
        }
    }
}
