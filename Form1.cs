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
    public partial class Form1 : Form
    {
        public static Users Enter_User;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Enter_User = null;
            Model1 model1 = new Model1();
            Enter_User = model1.Users.FirstOrDefault(x => x.Login == textBoxLogin.Text && x.Password == textBoxPassword.Text);
            if ( Enter_User != null )
            {
                switch ( Enter_User.RoleID )
                {
                    case 1:
FormManager formManager = new FormManager();
                        formManager.ShowDialog();
                        break;
                        case 2:
                        FormSeller formSeller = new FormSeller();
                        formSeller.ShowDialog();
                        break;
                        case 3:
                        FormDirector formDirector = new FormDirector();
                        formDirector.ShowDialog();
                        break;
                        default: throw new Exception("Роль не найдена"); 
                }
            }
        }
    }
}
