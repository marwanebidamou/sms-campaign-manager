using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ns1;
namespace SMS
{
    class Formulaire
    {
        public void ViderForm(Panel p)
        {
            foreach (Control c in p.Controls)
            {
                if (c is TextBox || c is BunifuTextbox || c is BunifuMaterialTextbox)
                {
                    c.Text = "";
                }
                else if (c is ComboBox || c is BunifuDropdown)
                {
                    ((BunifuDropdown)c).selectedIndex = 0;
                }
                else if (c is DateTimePicker || c is BunifuDatepicker)
                {
                    ((BunifuDatepicker)c).Value = DateTime.Now.Date;
                }
                else if (c is Panel)
                {
                    ViderForm(((Panel)c));
                }
            }
        }
    }
}
