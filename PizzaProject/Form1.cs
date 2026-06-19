using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class frmOrder : Form
    {
        public frmOrder()
        {
            InitializeComponent();
        }
        float CalcSizePrice()
        {
            if (rdbSizeSmall.Checked)
            {
                return Convert.ToSingle(rdbSizeSmall.Tag);
            }
            else if (rdbSizeMeduim.Checked)
            {
                return Convert.ToSingle(rdbSizeMeduim.Tag);
            }
            else
            {
                return Convert.ToSingle(rdbSizeLarge.Tag);
            }

        }
        float CalcToppingPrice()
        {
            float TotalToppingPrice = 0;

            if (chkExtraCheese.Checked) 
            {
                TotalToppingPrice += Convert.ToSingle(chkExtraCheese.Tag);
            }
            if (chkMushrooms.Checked)
            {
                TotalToppingPrice += Convert.ToSingle(chkMushrooms.Tag);
            }
            if (chkTomatos.Checked)
            {
                TotalToppingPrice += Convert.ToSingle(chkTomatos.Tag);
            }
            if (chkOnion.Checked)
            {
                TotalToppingPrice += Convert.ToSingle(chkOnion.Tag);
            }
            if (chkOlives.Checked)
            {
                TotalToppingPrice += Convert.ToSingle(chkOlives.Tag);
            }
            if (chkGreenPeppers.Checked)
            {
                TotalToppingPrice += Convert.ToSingle(chkGreenPeppers.Tag);
            }

            return TotalToppingPrice;


        }
        public float CalcCrustPrice()
        {
            if (rdbCrustThin.Checked)
            {
                return Convert.ToSingle(rdbCrustThin.Tag);
            }
            else
            {
                return Convert.ToSingle(rdbCrustThink.Tag);
            }
        }
        public float CalcTotalPrice()
        {
            return CalcSizePrice() + CalcToppingPrice() + CalcCrustPrice();
        }

        public void UpdateTotalPrice()
        {
            lblTotalPrice.Text = Convert.ToString(CalcTotalPrice())+"$";
        }
        void UpdateSize()
        {
            UpdateTotalPrice();

            if (rdbSizeSmall.Checked)
            {
                lblSizeChoise.Text = "Small";
                return;
            }
            if (rdbSizeMeduim.Checked)
            {
                lblSizeChoise.Text = "Meduim";
                return;
            }
            if (rdbSizeLarge.Checked)
            {
                lblSizeChoise.Text = "Large";
                return;
            }


        }
        void UpdateToppings()
        {
            UpdateTotalPrice();

            string sToppings = "";

            if (chkExtraCheese.Checked)
            {
                sToppings = "Extra Chesse";
            }
            if (chkMushrooms.Checked)
            {
                sToppings += ", Mushrooms";
            }
            if (chkTomatos.Checked)
            {
                sToppings += ", Tomatos";
            }
            if (chkOnion.Checked)
            {
                sToppings += ", Onion";
            }
            if (chkOlives.Checked)
            {
                sToppings += ", Olives";
            }
            if (chkGreenPeppers.Checked)
            {
                sToppings += ", GreenPeppers";
            }

            if (sToppings.StartsWith(","))
            {
                sToppings = sToppings.Substring(1,sToppings.Length-1).Trim();
            }

            if (sToppings == "none" || sToppings == "")
            {
                sToppings = "none";
            }

            lblToppingsChoise.Text = sToppings;


        }
        void UpdateCrust()
        {
            UpdateTotalPrice();

            if (rdbCrustThin.Checked)
            {
                lblCrustTypeChoise.Text = "Thin";
            }
            else
            {
                lblCrustTypeChoise.Text = "Think";
            }
        }
        void UpdatePlace()
        {
            UpdateTotalPrice();

            if (rdbEatHere.Checked)
            {
                lblWhereToEatChoise.Text = "At Resturant";
            }
            else
            {
                lblWhereToEatChoise.Text = "Take Away";
            }

        }
        void UpdateOrderSummary()
        {
            UpdateTotalPrice();
            UpdateSize();
            UpdateToppings();
            UpdateCrust();
            UpdatePlace();
        }
        void ResetForm()
        {
            pnlSize.Enabled = true;
            pnlToppings.Enabled = true;
            pnlCrustType.Enabled = true;
            pnlWhereToEat.Enabled = true;

            rdbSizeMeduim.Checked = true;

            chkExtraCheese.Checked = false;
            chkMushrooms.Checked = false;
            chkTomatos.Checked = false;
            chkOlives.Checked = false;
            chkOnion.Checked = false;
            chkGreenPeppers.Checked = false;

            rdbCrustThin.Checked = true;

            rdbEatHere.Checked = true;

            btnOrder.Enabled = true;

        }

        

        private void btnOrder_Click(object sender, EventArgs e)
        {
            btnOrder.BackColor = Color.LightGreen;

            if (MessageBox.Show("Are you sure?","Confirm",MessageBoxButtons.OKCancel,MessageBoxIcon.Question)==DialogResult.OK)
            {
                pnlSize.Enabled = false;
                pnlCrustType.Enabled = false;
                pnlToppings.Enabled = false;
                pnlWhereToEat.Enabled = false;
                btnOrder.Enabled=false;
            }

        }

        private void rdbSizeSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rdbSizeMeduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rdbSizeLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void chkExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkTomatos_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void rdbCrustThin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rdbCrustThink_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rdbEatHere_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePlace();
        }

        private void rdbTakeAway_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePlace();
        }

        private void lblToppingsChoise_Click(object sender, EventArgs e)
        {

        }

        private void frmOrder_Load(object sender, EventArgs e)
        {
            ResetForm();
            
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void lblWhereToEatChoise_Click(object sender, EventArgs e)
        {

        }

        private void btnOrder_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void btnReset_MouseEnter(object sender, EventArgs e)
        {
            btnReset.BackColor= Color.Red;
        }

        private void btnOrder_MouseUp(object sender, MouseEventArgs e)
        {
            
        }

        private void btnOrder_MouseMove(object sender, MouseEventArgs e)
        {
           
        }
    }
}
