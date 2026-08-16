using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Drawing2D;
using System.Drawing;

namespace SWA
{
    public class Tasks
    {
        bool isEmpty = false;
        private static MemoryStream memStream = null;
        private static byte[] picData = null;


        public static byte[] GetBytesArrayFromImage(Image image)
        {

            memStream = new MemoryStream();

            try
            {
                image.Save(memStream, System.Drawing.Imaging.ImageFormat.Jpeg);
                picData = new byte[memStream.Length];
                picData = memStream.ToArray();
                return picData;
            }
            catch (Exception e)
            {
                MessageBox.Show("Image is not saved in memory stream. " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
           

        }

        
        public static Image GetImageFromBytes(byte[] data)
        {
            memStream = new MemoryStream(data);
            try
            {
                Image img = Image.FromStream(memStream);
                return img;
            }
            catch (Exception e)
            {
                MessageBox.Show("Could not read image data from stream. " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;                
        }

        public static void DisableButtons(Control.ControlCollection Controls)
        {
            foreach (Control c in Controls)
            {
                if (c is Button)
                {
                    c.Enabled = false;
                }
                else if (c.HasChildren)
                    DisableButtons(c.Controls);
            }
        }

        private static bool status = true;

        /// <summary>
        /// This method returns false if form contains any missing field.
        /// </summary>
        /// <param name="cs"></param>
        /// <returns></returns>
        public static bool ValidateForm(Control.ControlCollection cs)
        {
            status = true;
            foreach (Control c in cs)
            {
                if (c is TextBox)
                {
                    if (String.IsNullOrEmpty(((TextBox)c).Text))
                    {
                        MessageBox.Show("Text box field is empty..", "Text box field empty", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        status = false;
                        c.Focus();
                        return status;
                    }
                }
                else if (c is ComboBox)
                {
                    if (((ComboBox)c).SelectedIndex == -1)
                    {
                        MessageBox.Show("Combo box field is empty..", "Combo box field empty", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        status = false;
                        c.Focus();
                        return status;
                    }
                }
                //else if (c is RichTextBox)
                //{
                //    if (String.IsNullOrEmpty(((RichTextBox)c).Text))
                //    {
                //        MessageBox.Show("Rich text box field is empty..", "Rich text box field empty", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                //        status = false;
                //        c.Focus();
                //        return status;
                //    }
                //}
                else if (c is MaskedTextBox)
                {
                    if (String.IsNullOrEmpty(((MaskedTextBox)c).Text))
                    {
                        MessageBox.Show("Text box field is empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        status = false;
                        c.Focus();
                        return status;
                    }
                }
                else if (c.HasChildren)
                    ValidateForm(c.Controls);


            }
            return status;
        }
        public static void ClearAllForm(Control.ControlCollection cs)
        {
            ClearTxtBoxes(cs);
            ClearComboBoxes(cs);
            ClearRichBoxes(cs);
            ClearImages(cs);
            ClearMaskBoxes(cs);
        }

        private static void ClearMaskBoxes(Control.ControlCollection cs)
        {
            foreach (Control c in cs)
            {
                if (c is MaskedTextBox)
                {
                    ((MaskedTextBox)c).Clear();
                }
                else if (c.HasChildren)
                    ClearMaskBoxes(c.Controls);
            }
        }
        private static void ClearImages(Control.ControlCollection cs)
        {
            foreach (Control c in cs)
            {
                if (c is PictureBox)
                {
                    ((PictureBox)c).Image = null;
                }
                else if (c.HasChildren)
                    ClearImages(c.Controls);
            }
        }
        public static void ClearRichBoxes(Control.ControlCollection cs)
        {
            foreach (Control c in cs)
                if (c is RichTextBox)
                    ((RichTextBox)c).Clear();
                else if (c.HasChildren)
                    ClearRichBoxes(c.Controls);

        }
        public static void ClearComboBoxes(Control.ControlCollection cs)
        {
            foreach (Control c in cs)
                if (c is ComboBox)
                    ((ComboBox)c).SelectedIndex = -1;
                else if (c.HasChildren)
                    ClearComboBoxes(c.Controls);
        }

        public static void EnableButtons(Control.ControlCollection cs)
        {
            foreach (Control c in cs)
            {
                if (c is Button)
                {
                    ((Button)c).Enabled = true;
                }
                else if (c.HasChildren)
                    EnableButtons(c.Controls);
            }
        }
        public static void HideForm(Form form)
        {
            ClearAllForm(form.Controls);
            form.Hide();
        }
        public static void ClearTxtBoxes(Control.ControlCollection Controls)
        {
            foreach (Control c in Controls)
            {
                if (c is TextBox)
                    ((TextBox)c).Clear();
                else if (c.HasChildren)
                    ClearTxtBoxes(c.Controls);
            }
        }
        internal bool CheckTextBoxes(Control.ControlCollection Controls)
        {

            foreach (Control c in Controls)
            {
                if (c is TextBox)
                {
                    TextBox t = (TextBox)c;

                    if (string.IsNullOrEmpty(t.Text))
                    {
                        isEmpty = true;
                        t.Focus();
                        return isEmpty;
                    }
                }
                else if (c.HasChildren && !isEmpty)
                {
                    CheckTextBoxes(c.Controls);
                }
            }
            return isEmpty;
        }


    }
}
