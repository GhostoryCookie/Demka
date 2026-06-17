using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemkaEx.Forms
{
    public partial class CaptchaForm : Form
    {
        int attempts = 3;
        List<string> tags = new List<string>() { "1", "2", "3", "4" };
        public CaptchaForm()
        {
            InitializeComponent();

            picture1.AllowDrop = true;
            picture2.AllowDrop = true;
            picture3.AllowDrop = true;
            picture4.AllowDrop = true;

        }

        private void RandEl()
        {
            var boxes = new[] { pictureBox1, pictureBox2, pictureBox3, pictureBox4 };
            var data = boxes.Select(b => (b.Image, b.Tag)).ToArray();
            Random.Shared.Shuffle(data);
            for (int i = 0; i < boxes.Length; i++)
                (boxes[i].Image, boxes[i].Tag) = data[i];
        }

        private void picture_MouseDown(object sender, MouseEventArgs e)
        {
            ((PictureBox)sender).DoDragDrop(sender, DragDropEffects.Move);
        }

        private void picture_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(PictureBox)))
                e.Effect = DragDropEffects.Move;
        }

        private void picture_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(typeof(PictureBox)) is PictureBox source && sender is PictureBox target)
            {
                (target.Image, source.Image) = (source.Image, target.Image);
                (target.Tag, source.Tag) = (source.Tag, target.Tag);
            }
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            var el = tableLayoutPanelPictures.Controls.Cast<PictureBox>()
                .OrderBy(x => tableLayoutPanelPictures.GetRow(x))
                .ThenBy(x => tableLayoutPanelPictures.GetColumn(x))
                .ToList();

            int right_img = 0;

            try
            {
                if (user.IsBlocked)
                    throw new Exception("Вы заблокированы! Обратитесь к администратору!");

                for (int i = 0; i < el.Count; i++)
                    if (el[i].Tag.ToString() == tags[i])
                        ++right_img;

                if (right_img != 4)
                {
                    if (user.IsAdmin)
                        throw new Exception("Капча собрана неверно!");

                    --attempts;

                    if (attempts <= 0)
                    {
                        user.IsBlocked = true;
                        context.SaveChanges();
                        throw new Exception("Вы заблокированы! Обратитесь к администратору!");
                    }

                    throw new Exception($"Капча собрана неверно! Осталось попыток: {attempts}");
                }
                else
                {
                    MessageBox.Show("Капча пройдена!");
                    DialogResult = DialogResult.OK;
                }
            }
            catch (NullReferenceException)
            {
                MessageBox.Show("Заполните капчу!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
