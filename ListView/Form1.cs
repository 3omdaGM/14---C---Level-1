using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListView
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtId.Text) || rdbMale.Checked==false && rdbFemale.Checked == false)
            {
                MessageBox.Show("Please fill the whole details","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
                

            ListViewItem item = new ListViewItem(txtId.Text.Trim());
            if (rdbMale.Checked)
            {
                item.ImageIndex = 0;
            }
            else
            {
                item.ImageIndex = 1;
            }

            item.SubItems.Add(txtName.Text.Trim());
            listView1.Items.Add(item);

            txtId.Clear();
            txtName.Clear();
            txtId.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <= 10; i++) 
            {
                ListViewItem item = new ListViewItem(i.ToString());
                if (i % 2 == 0)
                {
                    item.ImageIndex=0;
                }
                else
                {
                    item.ImageIndex = 1;
                }
                item.SubItems.Add($"Person {i}");
                listView1.Items.Add(item);

            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (listView1.Items.Count > 0)
            {
                listView1.Items.Remove(listView1.SelectedItems[0]);
            }

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.Details;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.LargeIcon;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.SmallIcon;
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.List;
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.Tile;
        }

        private void txtId_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text.Trim())) 
            {
                e.Cancel = true;
                txtId.Focus();
                errorProvider1.SetError(txtId, "Id should be filled"); 
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtId, "");

            }
            
        }
    }
}
