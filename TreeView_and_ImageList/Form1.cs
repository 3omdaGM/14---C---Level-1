using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TreeView_and_ImageList
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        void selectAllChilds(TreeNode node , bool IsChecked)
        {
            foreach (TreeNode item in node.Nodes )
            {
                item.Checked = IsChecked;
                if (item.Nodes.Count > 0)
                {
                    selectAllChilds(item, IsChecked);
                }
            }

        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void treeView1_AfterCheck(object sender, TreeViewEventArgs e)
        {
            selectAllChilds(e.Node, e.Node.Checked);
            
        }

        private void treeView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            MessageBox.Show($"you choosed {treeView1.SelectedNode.Text}");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            treeView1.Nodes.Add("Node","Ahmed",1,0);

        }
    }
}
