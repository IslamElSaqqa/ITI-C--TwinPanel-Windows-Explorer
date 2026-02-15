using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace lab10
{
    public partial class Form1 : Form
    {
        // Virtual Root (This PC) 
        private const string ROOT = "This PC";
        private int focused = 1;

        public Form1()
        {
            InitializeComponent();

            // icon drawing spacing
            listBox1.ItemHeight = 20;
            listBox2.ItemHeight = 20;

            LoadRoot(listBox1, textBox1);
            LoadRoot(listBox2, textBox2);
        }

        // Load "This PC" => root
        private void LoadRoot(ListBox list, TextBox box)
        {
            list.Items.Clear();
            box.Text = ROOT;

            foreach (var drive in DriveInfo.GetDrives())
            {
                list.Items.Add(drive.Name); // C:\ D:\
            }
        }

        // Load Directory 
        private void LoadDirectory(string path, ListBox list, TextBox box)
        {
            if (!Directory.Exists(path)) return;

            list.Items.Clear();
            box.Text = path;

            list.Items.Add(".");   // go to This PC
            list.Items.Add("..");  // go back

            foreach (var d in Directory.GetDirectories(path))
                list.Items.Add(d);

            foreach (var f in Directory.GetFiles(path))
                list.Items.Add(f);
        }

        // Navigation 
        private void Navigate(ListBox list, TextBox box)
        {
            if (list.SelectedItem == null) return;

            string selected = list.SelectedItem.ToString()!;

            if (selected == ".")
            {
                LoadRoot(list, box);
                return;
            }

            if (selected == "..")
            {
                try
                {
                    var parent = Directory.GetParent(box.Text);
                    if (parent == null)
                        LoadRoot(list, box);
                    else
                        LoadDirectory(parent.FullName, list, box);
                }
                catch { LoadRoot(list, box); }

                return;
            }

            if (Directory.Exists(selected))
                LoadDirectory(selected, list, box);
            else if (File.Exists(selected))
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(selected) { UseShellExecute = true });
        }

        // Move
        private void MoveItem(ListBox src, TextBox destBox, ListBox destList)
        {
            if (src.SelectedItem == null) return;

            string source = src.SelectedItem.ToString()!;
            string destDir = destBox.Text;

            // Prevent moving into "This PC" => Root
            if (destDir == ROOT)
            {
                MessageBox.Show("Please open a real folder first.");
                return;
            }

            if (!Directory.Exists(destDir))
                return;

            string target = Path.Combine(destDir, Path.GetFileName(source));

            try
            {
                if (File.Exists(source))
                    File.Move(source, target, true);
                else if (Directory.Exists(source))
                    Directory.Move(source, target);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("You don't have permission to modify this location.",
                                "Access Denied",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
            catch (IOException ex)
            {
                MessageBox.Show(ex.Message);
            }


            // Refresh both panes
            LoadDirectory(destDir, destList, destBox);
            LoadDirectory(Path.GetDirectoryName(source)!, src, (src == listBox1 ? textBox1 : textBox2));
        }

        // Copy 
        private void CopyItem(ListBox src, string destDir, ListBox destList, TextBox destBox)
        {
            if (src.SelectedItem == null) return;

            if (destDir == ROOT)
            {
                MessageBox.Show("Please open a destination folder first.");
                return;
            }

            string source = src.SelectedItem.ToString()!;

            if (!Directory.Exists(destDir)) return;

            string target = Path.Combine(destDir, Path.GetFileName(source));

            try
            {
                if (File.Exists(source))
                    File.Copy(source, target, true);
                else if (Directory.Exists(source))
                    CopyDirectory(source, target);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            LoadDirectory(destDir, destList, destBox);
        }

        private void CopyDirectory(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);

            foreach (var file in Directory.GetFiles(sourceDir))
            {
                string target = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, target, true);
            }

            foreach (var dir in Directory.GetDirectories(sourceDir))
            {
                string target = Path.Combine(destDir, Path.GetFileName(dir));
                CopyDirectory(dir, target);
            }
        }



        // Designer Events

        private void focused_f(object sender, EventArgs e)
        {
            focused = (sender == listBox1) ? 1 : 2;
        }

        private void listBox1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Navigate(listBox1, textBox1);
        }

        private void listBox2_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Navigate(listBox2, textBox2);
        }

        // Move to Right
        private void button1_Click(object sender, EventArgs e)
        {
            MoveItem(listBox1, textBox2, listBox2);
        }

        // Move to Left
        private void button2_Click(object sender, EventArgs e)
        {
            MoveItem(listBox2, textBox1, listBox1);
        }

        // Copy Button 
        private void copy(object sender, EventArgs e)
        {
            if (focused == 1)
                CopyItem(listBox1, textBox2.Text, listBox2, textBox2);
            else
                CopyItem(listBox2, textBox1.Text, listBox1, textBox1);
        }

        // Delete
        private void button4_Click(object sender, EventArgs e)
        {
            ListBox lb = focused == 1 ? listBox1 : listBox2;
            if (lb.SelectedItem == null) return;

            string item = lb.SelectedItem.ToString()!;

            if (File.Exists(item))
                File.Delete(item);
            else if (Directory.Exists(item))
                Directory.Delete(item, true);

            lb.Items.Remove(item);
        }

        //  New
        private void buttonNew_Click(object sender, EventArgs e)
        {
            string basePath = focused == 1 ? textBox1.Text : textBox2.Text;
            if (!Directory.Exists(basePath)) return;

            var result = MessageBox.Show("Yes = Folder\nNo = File", "Create New",
                MessageBoxButtons.YesNoCancel);

            if (result == DialogResult.Cancel) return;

            string name = Microsoft.VisualBasic.Interaction.InputBox("Enter Name:");
            if (string.IsNullOrWhiteSpace(name)) return;

            string full = Path.Combine(basePath, name);

            if (result == DialogResult.Yes)
                Directory.CreateDirectory(full);
            else
                File.Create(full).Close();
        }

        // Go for Left side
        private void buttonGoLeft_Click(object sender, EventArgs e)
        {
            if (Directory.Exists(textBox1.Text))
                LoadDirectory(textBox1.Text, listBox1, textBox1);
        }

        // Go for Right side
        private void buttonGoRight_Click(object sender, EventArgs e)
        {
            if (Directory.Exists(textBox2.Text))
                LoadDirectory(textBox2.Text, listBox2, textBox2);
        }

        // ===== Windows Explorer Icons =====

        [StructLayout(LayoutKind.Sequential)]
        public struct SHFILEINFO
        {
            public IntPtr hIcon;
            public IntPtr iIcon;
            public uint dwAttributes;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szDisplayName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
            public string szTypeName;
        }

        [DllImport("shell32.dll")]
        public static extern IntPtr SHGetFileInfo(string pszPath, uint dwFileAttributes,
            ref SHFILEINFO psfi, uint cbSizeFileInfo, uint uFlags);

        [DllImport("user32.dll")]
        public static extern bool DestroyIcon(IntPtr hIcon);

        const uint SHGFI_ICON = 0x100;
        const uint SHGFI_SMALLICON = 0x1;
        const uint FILE_ATTRIBUTE_DIRECTORY = 0x10;

        private Icon GetFileIcon(string path)
        {
            SHFILEINFO shinfo = new SHFILEINFO();

            SHGetFileInfo(path, FILE_ATTRIBUTE_DIRECTORY, ref shinfo,
                (uint)Marshal.SizeOf(shinfo), SHGFI_ICON | SHGFI_SMALLICON);

            if (shinfo.hIcon == IntPtr.Zero)
                return SystemIcons.Application;

            Icon icon = (Icon)Icon.FromHandle(shinfo.hIcon).Clone();
            DestroyIcon(shinfo.hIcon);
            return icon;
        }

        private void listBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            ListBox lb = (ListBox)sender;
            string item = lb.Items[e.Index].ToString()!;

            e.DrawBackground();

            Icon icon = GetFileIcon(item);
            e.Graphics.DrawIcon(icon, e.Bounds.Left + 2, e.Bounds.Top + 2);

            string text = Path.GetFileName(item);
            if (string.IsNullOrEmpty(text)) text = item;

            e.Graphics.DrawString(text, e.Font!, Brushes.Black,
                e.Bounds.Left + 24, e.Bounds.Top + 2);

            e.DrawFocusRectangle();
        }
        // Unused Events
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void listBox2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
    }
}