using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lưuNộiDungVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            r1.Clear();
            r1.Font = new Font("Tahoma", 14);
            r1.ForeColor = Color.Black;
            r1.BackColor = Color.White;
            cb1.Text = "Tahoma";
            cb2.Text = "14";
            r1.Focus();

        }

        private void cb1_Click(object sender, EventArgs e)
        {

        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;
            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                r1.ForeColor = fontDlg.Color;
                r1.Font = fontDlg.Font;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cb1.Text = "Tahoma";
            cb2.Text = "14";
            foreach (FontFamily font in new InstalledFontCollection().Families)
            {
                cb1.Items.Add(font.Name);
            }
            List<int> listSize = new List<int> { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (var s in listSize)
            {
                cb2.Items.Add(s);
            }
            r1.Font = new Font("Tahoma", 14);
        }

        private void taoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf|All Files (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (ofd.FileName.EndsWith(".rtf"))
                {

                    r1.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                }
                else
                {

                    r1.Text = System.IO.File.ReadAllText(ofd.FileName, System.Text.Encoding.UTF8);
                }
            }
        }
        private void r1_TextChanged(object sender, EventArgs e)
        {

        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            if (r1.SelectionFont != null)
            {
                FontStyle newFontStyle;
                if (r1.SelectionFont.Underline)
                {
                    newFontStyle = r1.SelectionFont.Style & ~FontStyle.Underline; // Loại bỏ gạch dưới
                }
                else
                {
                    newFontStyle = r1.SelectionFont.Style | FontStyle.Underline; // Thêm gạch dưới
                }
                r1.SelectionFont = new Font(r1.SelectionFont.FontFamily, r1.SelectionFont.Size, newFontStyle);
            }
            r1.Focus();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Rich Text Files (*.rtf)|*.rtf|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (sfd.FileName.EndsWith(".rtf"))
                {
                    r1.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                }
                else
                {
                    r1.SaveFile(sfd.FileName, RichTextBoxStreamType.PlainText);
                }
                MessageBox.Show("Lưu tập tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Rich Text Files (*.rtf)|*.rtf|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (sfd.FileName.EndsWith(".rtf"))
                {
                    r1.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                }
                else
                {
                    r1.SaveFile(sfd.FileName, RichTextBoxStreamType.PlainText);
                }
                MessageBox.Show("Lưu tập tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            //Khi chọn, tùy thuộc vào trạng thái của nút để xử lý nội dung của vùng văn bản đang được chọn có được in đậm hay không. 
            if (r1.SelectionFont != null)
            {
                FontStyle newFontStyle;
                if (r1.SelectionFont.Bold)
                {
                    newFontStyle = r1.SelectionFont.Style & ~FontStyle.Bold; // Loại bỏ in đậm
                }
                else
                {
                    newFontStyle = r1.SelectionFont.Style | FontStyle.Bold; // Thêm in đậm
                }
                r1.SelectionFont = new Font(r1.SelectionFont.FontFamily, r1.SelectionFont.Size, newFontStyle);
            }
        }


        private void cb2_Click(object sender, EventArgs e)
        {
            

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            r1.Clear();
            r1.Font = new Font("Tahoma", 14);
            r1.ForeColor = Color.Black;
            r1.BackColor = Color.White;
            cb1.Text = "Tahoma";
            cb2.Text = "14";
            r1.Focus();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            //Khi chọn, tùy thuộc vào trạng thái của nút để xử lý nội dung của vùng văn bản đang được chọn có được in nghiêng hay không.
            if (r1.SelectionFont != null)
            {
                FontStyle newFontStyle;
                if (r1.SelectionFont.Italic)
                {
                    newFontStyle = r1.SelectionFont.Style & ~FontStyle.Italic; // Loại bỏ in nghiêng
                }
                else
                {
                    newFontStyle = r1.SelectionFont.Style | FontStyle.Italic; // Thêm in nghiêng
                }
                r1.SelectionFont = new Font(r1.SelectionFont.FontFamily, r1.SelectionFont.Size, newFontStyle);
            }
            r1.Focus();
        }
    }
    
}
