using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Piza
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
        }
        
        float GetSelectSizePrice()
        {
            if (rb_Small.Checked)
            {
                return Convert.ToSingle(rb_Small.Tag);
            }
            else if(rb_Medum.Checked)
            {
                return Convert.ToSingle(rb_Medum.Tag);
            }
            else
            {
                return Convert.ToSingle(rb_Larg.Tag);
            }
        }
        float CalculateToppingPrice()
        {
            float ToppingPrice = 0;
            if (cb_ExtraChees.Checked)
            {
                ToppingPrice += Convert.ToSingle(cb_ExtraChees.Tag);
            }
            if (cb_CreenPeppers.Checked)
            {
                ToppingPrice += Convert.ToSingle(cb_CreenPeppers.Tag);
            }
            if (cb_Mushroms.Checked)
            {
                ToppingPrice += Convert.ToSingle(cb_Mushroms.Tag);
            }
            if (cb_Olives.Checked)
            {
                ToppingPrice += Convert.ToSingle(cb_Olives.Tag);
            }
            if (cb_Onion.Checked)
            {
                ToppingPrice += Convert.ToSingle(cb_Onion.Tag);
            }
            if (cb_Tomatoes.Checked)
            {
                ToppingPrice += Convert.ToSingle(cb_Tomatoes.Tag);
            }
            return ToppingPrice;
        }
        float GetSelectCrutPrice()
        {
            if (rb_ThinCruct.Checked)
            {
                return Convert.ToSingle(rb_ThinCruct.Tag);
            }
            else
            {
                return Convert.ToSingle(rb_ThinkCrust.Tag);
            }
        }
        float CalculateTotalPrice()
        {
            return GetSelectSizePrice() + CalculateToppingPrice() + GetSelectCrutPrice();
        }
        void UpdateTotalPrice()
        {
            Lb_TotalPrice.Text="$"+CalculateTotalPrice().ToString();
        }
        void UpdateSize()
        {
            UpdateTotalPrice();
            if (rb_Small.Checked)
            {
                lb_Size.Text = "Small";
            }
            if (rb_Medum.Checked)
            {
                lb_Size.Text = "Medium";
            }
            if (rb_Larg.Checked)
            {
                lb_Size.Text = "Large";
            }
        }
        void UpdateTopping()
        {
            UpdateTotalPrice();
            string Topping = "";
            if (cb_CreenPeppers.Checked)
            {
                Topping += "Creen Peppers\n ";
            }
            if (cb_ExtraChees.Checked)
            {
                Topping += "Extra Chees\n";
            }
            if (cb_Mushroms.Checked)
            {
                Topping += "Mashrum \n";
            }
            if (cb_Olives.Checked)
            {
                Topping += "Olives\n";
            }
            if (cb_Onion.Checked)
            {
                Topping += "Onion\n ";
            }
            if (cb_Tomatoes.Checked)
            {
                Topping += "Tomatous\n";
            }
            lb_Toppigs.Text= Topping;   
        }

        private void rb_Small_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rb_Medum_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();   
        }

        private void rb_Larg_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void cb_ExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();
        }

        private void cb_Mushroms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();    
        }

        private void cb_Tomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();    
        }

        private void cb_Onion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();    
        }

        private void cb_Olives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();    
        }

        private void cb_CreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();    
        }
        void UpdateCrustType()
        {
            UpdateTotalPrice();
            if (rb_ThinCruct.Checked)
            {
                lb_CrustType.Text = "Thin Crust";
            }
            else
            {
                lb_CrustType.Text = "Think Crust";
            }
        }

        private void rb_ThinCruct_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }

        private void rb_ThinkCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }
        void UpdateWhereToEate()
        {
            if (rb_EatIn.Checked)
            {
                lb_WhereToEat.Text = "Eat In";
            }
            if (rb_TikeOut.Checked)
            {
                lb_WhereToEat.Text = "Teke Out";
            }
        }

        private void rb_EatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEate();
        }

        private void rb_TikeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEate();
        }

        private void bt_OrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Conferm",MessageBoxButtons.OKCancel,MessageBoxIcon.Question)==DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success");
                bt_OrderPizza.Enabled = false;
                gb_Size.Enabled = false;
                gb_CrusType.Enabled = false;
                gbToppings.Enabled = false;
            }
            else
            {
                MessageBox.Show("Order Canceled!!!");
            }
        }

        private void bt_ReseteForm_Click(object sender, EventArgs e)
        {
            bt_OrderPizza.Enabled = true;
            gb_Size.Enabled = true;
            gb_CrusType.Enabled = true;
            gbToppings.Enabled = true;
        }
    }
    
    }
