using System.Windows.Forms;
using System.Drawing;

namespace Transparency
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ListViewItem listViewItem1 = new ListViewItem("Wow!");
            ListViewItem listViewItem2 = new ListViewItem("Foo");
            ListViewItem listViewItem3 = new ListViewItem("Bar");
            ListViewItem listViewItem4 = new ListViewItem("Wow!");
            ListViewItem listViewItem5 = new ListViewItem("Foo");
            ListViewItem listViewItem6 = new ListViewItem("Bar");
            ListViewItem listViewItem7 = new ListViewItem("Wow!");
            ListViewItem listViewItem8 = new ListViewItem("Foo");
            ListViewItem listViewItem9 = new ListViewItem("Bar");
            glassPanel1 = new GlassPanel();
            glassPanel2 = new GlassPanel();
            glassPanel3 = new GlassPanel();
            glassLabel1 = new GlassLabel();
            glassPanel4 = new GlassPanel();
            glassPanel5 = new GlassPanel();
            glassPanel6 = new GlassPanel();
            glassPanel7 = new GlassPanel();
            glassPanel8 = new GlassPanel();
            glassLabel2 = new GlassLabel();
            glassLabel3 = new GlassLabel();
            glassListView1 = new GlassListView();
            glassListView2 = new GlassListView();
            glassListView3 = new GlassListView();
            columnHeader1 = new ColumnHeader();
            glassPanel9 = new GlassPanel();
            glassPanel10 = new GlassPanel();
            glassLayeredPanel3 = new GlassLayeredPanel();
            glassLayeredPanel4 = new GlassLayeredPanel();
            glassLabel4 = new GlassLabel();
            glassLabel5 = new GlassLabel();
            glassLabel6 = new GlassLabel();
            SuspendLayout();
            // 
            // glassPanel1
            // 
            glassPanel1.BackColor = Color.Red;
            glassPanel1.Location = new Point(12, 126);
            glassPanel1.Name = "glassPanel1";
            glassPanel1.Opacity = 255;
            glassPanel1.Size = new Size(116, 108);
            glassPanel1.TabIndex = 2;
            glassPanel1.Text = "glassPanel1";
            // 
            // glassPanel2
            // 
            glassPanel2.BackColor = Color.SpringGreen;
            glassPanel2.Location = new Point(134, 126);
            glassPanel2.Name = "glassPanel2";
            glassPanel2.Opacity = 128;
            glassPanel2.Size = new Size(116, 108);
            glassPanel2.TabIndex = 2;
            glassPanel2.Text = "glassPanel1";
            // 
            // glassPanel3
            // 
            glassPanel3.BackColor = Color.Orange;
            glassPanel3.Location = new Point(256, 126);
            glassPanel3.Name = "glassPanel3";
            glassPanel3.Opacity = 50;
            glassPanel3.Size = new Size(116, 108);
            glassPanel3.TabIndex = 3;
            glassPanel3.Text = "glassPanel3";
            // 
            // glassLabel1
            // 
            glassLabel1.BackColor = Color.Transparent;
            glassLabel1.GlowSize = 0;
            glassLabel1.Location = new Point(12, 240);
            glassLabel1.Name = "glassLabel1";
            glassLabel1.Opacity = 255;
            glassLabel1.Size = new Size(75, 23);
            glassLabel1.TabIndex = 4;
            glassLabel1.Text = "Black text";
            glassLabel1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // glassPanel4
            // 
            glassPanel4.BackColor = Color.DarkBlue;
            glassPanel4.Location = new Point(378, 126);
            glassPanel4.Name = "glassPanel4";
            glassPanel4.Opacity = 10;
            glassPanel4.Size = new Size(116, 108);
            glassPanel4.TabIndex = 5;
            glassPanel4.Text = "glassPanel4";
            // 
            // glassPanel5
            // 
            glassPanel5.BackColor = Color.Black;
            glassPanel5.Location = new Point(12, 12);
            glassPanel5.Name = "glassPanel5";
            glassPanel5.Opacity = 255;
            glassPanel5.Size = new Size(116, 108);
            glassPanel5.TabIndex = 2;
            glassPanel5.Text = "glassPanel1";
            // 
            // glassPanel6
            // 
            glassPanel6.BackColor = Color.Black;
            glassPanel6.Location = new Point(134, 12);
            glassPanel6.Name = "glassPanel6";
            glassPanel6.Opacity = 128;
            glassPanel6.Size = new Size(116, 108);
            glassPanel6.TabIndex = 2;
            glassPanel6.Text = "glassPanel1";
            // 
            // glassPanel7
            // 
            glassPanel7.BackColor = Color.Black;
            glassPanel7.Location = new Point(256, 12);
            glassPanel7.Name = "glassPanel7";
            glassPanel7.Opacity = 50;
            glassPanel7.Size = new Size(116, 108);
            glassPanel7.TabIndex = 3;
            glassPanel7.Text = "glassPanel3";
            // 
            // glassPanel8
            // 
            glassPanel8.BackColor = Color.Black;
            glassPanel8.Location = new Point(378, 12);
            glassPanel8.Name = "glassPanel8";
            glassPanel8.Opacity = 10;
            glassPanel8.Size = new Size(116, 108);
            glassPanel8.TabIndex = 5;
            glassPanel8.Text = "glassPanel4";
            // 
            // glassLabel2
            // 
            glassLabel2.BackColor = Color.IndianRed;
            glassLabel2.GlowSize = 0;
            glassLabel2.Location = new Point(93, 240);
            glassLabel2.Name = "glassLabel2";
            glassLabel2.Opacity = 255;
            glassLabel2.Size = new Size(130, 23);
            glassLabel2.TabIndex = 4;
            glassLabel2.Text = "Text with background";
            glassLabel2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // glassLabel3
            // 
            glassLabel3.BackColor = Color.Transparent;
            glassLabel3.GlowSize = 10;
            glassLabel3.Location = new Point(229, 240);
            glassLabel3.Name = "glassLabel3";
            glassLabel3.Opacity = 255;
            glassLabel3.Size = new Size(80, 23);
            glassLabel3.TabIndex = 4;
            glassLabel3.Text = "Glowing text";
            glassLabel3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // glassListView1
            // 
            glassListView1.BackColor = Color.White;
            glassListView1.Items.AddRange(new ListViewItem[] { listViewItem1, listViewItem2, listViewItem3 });
            glassListView1.Location = new Point(500, 126);
            glassListView1.Name = "glassListView1";
            glassListView1.Opacity = 100;
            glassListView1.OwnerDraw = true;
            glassListView1.Size = new Size(121, 108);
            glassListView1.TabIndex = 6;
            glassListView1.UseCompatibleStateImageBehavior = false;
            // 
            // glassListView2
            // 
            glassListView2.BackColor = Color.White;
            glassListView2.Items.AddRange(new ListViewItem[] { listViewItem4, listViewItem5, listViewItem6 });
            glassListView2.Location = new Point(500, 12);
            glassListView2.Name = "glassListView2";
            glassListView2.Opacity = 100;
            glassListView2.OwnerDraw = true;
            glassListView2.Size = new Size(121, 108);
            glassListView2.TabIndex = 6;
            glassListView2.UseCompatibleStateImageBehavior = false;
            glassListView2.View = View.List;
            // 
            // glassListView3
            // 
            glassListView3.BackColor = Color.White;
            glassListView3.Columns.AddRange(new ColumnHeader[] { columnHeader1 });
            glassListView3.Items.AddRange(new ListViewItem[] { listViewItem7, listViewItem8, listViewItem9 });
            glassListView3.Location = new Point(500, 240);
            glassListView3.Name = "glassListView3";
            glassListView3.Opacity = 100;
            glassListView3.OwnerDraw = true;
            glassListView3.Size = new Size(121, 108);
            glassListView3.TabIndex = 6;
            glassListView3.UseCompatibleStateImageBehavior = false;
            glassListView3.View = View.Details;
            // 
            // glassPanel9
            // 
            glassPanel9.BackColor = Color.Red;
            glassPanel9.Location = new Point(12, 356);
            glassPanel9.Name = "glassPanel9";
            glassPanel9.Opacity = 255;
            glassPanel9.Size = new Size(116, 108);
            glassPanel9.TabIndex = 2;
            glassPanel9.Text = "glassPanel1";
            // 
            // glassPanel10
            // 
            glassPanel10.BackColor = Color.Orange;
            glassPanel10.Location = new Point(82, 309);
            glassPanel10.Name = "glassPanel10";
            glassPanel10.Opacity = 50;
            glassPanel10.Size = new Size(116, 108);
            glassPanel10.TabIndex = 3;
            glassPanel10.Text = "glassPanel3";
            // 
            // glassLayeredPanel3
            // 
            glassLayeredPanel3.BackColor = Color.Red;
            glassLayeredPanel3.Location = new Point(281, 299);
            glassLayeredPanel3.Name = "glassLayeredPanel3";
            glassLayeredPanel3.Opacity = 128;
            glassLayeredPanel3.Size = new Size(124, 118);
            glassLayeredPanel3.TabIndex = 7;
            glassLayeredPanel3.Text = "glassLayeredPanel1";
            // 
            // glassLayeredPanel4
            // 
            glassLayeredPanel4.BackColor = Color.IndianRed;
            glassLayeredPanel4.Location = new Point(326, 269);
            glassLayeredPanel4.Name = "glassLayeredPanel4";
            glassLayeredPanel4.Opacity = 128;
            glassLayeredPanel4.Size = new Size(124, 118);
            glassLayeredPanel4.TabIndex = 8;
            glassLayeredPanel4.Text = "glassLayeredPanel1";
            // 
            // glassLabel4
            // 
            glassLabel4.BackColor = Color.Transparent;
            glassLabel4.ForeColor = Color.White;
            glassLabel4.GlowSize = 0;
            glassLabel4.Location = new Point(183, 269);
            glassLabel4.Name = "glassLabel4";
            glassLabel4.Opacity = 255;
            glassLabel4.Size = new Size(75, 23);
            glassLabel4.TabIndex = 4;
            glassLabel4.Text = "White text";
            glassLabel4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // glassLabel5
            // 
            glassLabel5.BackColor = Color.Transparent;
            glassLabel5.GlowSize = 10;
            glassLabel5.Location = new Point(21, 280);
            glassLabel5.Name = "glassLabel5";
            glassLabel5.Opacity = 0;
            glassLabel5.Size = new Size(156, 23);
            glassLabel5.TabIndex = 4;
            glassLabel5.Text = "Overlapping GlassPanels";
            glassLabel5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // glassLabel6
            // 
            glassLabel6.BackColor = Color.Transparent;
            glassLabel6.GlowSize = 10;
            glassLabel6.Location = new Point(281, 423);
            glassLabel6.Name = "glassLabel6";
            glassLabel6.Opacity = 255;
            glassLabel6.Size = new Size(193, 23);
            glassLabel6.TabIndex = 4;
            glassLabel6.Text = "Overlapping LayeredGlassPanels";
            glassLabel6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(800, 476);
            Controls.Add(glassLayeredPanel4);
            Controls.Add(glassLayeredPanel3);
            Controls.Add(glassListView2);
            Controls.Add(glassListView3);
            Controls.Add(glassListView1);
            Controls.Add(glassPanel8);
            Controls.Add(glassPanel4);
            Controls.Add(glassPanel7);
            Controls.Add(glassLabel2);
            Controls.Add(glassLabel6);
            Controls.Add(glassLabel5);
            Controls.Add(glassLabel3);
            Controls.Add(glassLabel4);
            Controls.Add(glassLabel1);
            Controls.Add(glassPanel6);
            Controls.Add(glassPanel10);
            Controls.Add(glassPanel3);
            Controls.Add(glassPanel5);
            Controls.Add(glassPanel2);
            Controls.Add(glassPanel9);
            Controls.Add(glassPanel1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion
        private GlassPanel glassPanel1;
        private GlassPanel glassPanel2;
        private GlassPanel glassPanel3;
        private GlassLabel glassLabel1;
        private GlassPanel glassPanel4;
        private GlassPanel glassPanel5;
        private GlassPanel glassPanel6;
        private GlassPanel glassPanel7;
        private GlassPanel glassPanel8;
        private GlassLabel glassLabel2;
        private GlassLabel glassLabel3;
        private GlassListView glassListView1;
        private GlassListView glassListView2;
        private GlassListView glassListView3;
        private ColumnHeader columnHeader1;
        private GlassPanel glassPanel9;
        private GlassPanel glassPanel10;
        private GlassLayeredPanel glassLayeredPanel3;
        private GlassLayeredPanel glassLayeredPanel4;
        private GlassLabel glassLabel4;
        private GlassLabel glassLabel5;
        private GlassLabel glassLabel6;
    }
}
