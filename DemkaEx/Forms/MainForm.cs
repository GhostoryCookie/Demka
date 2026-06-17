using DemkaEx.Forms;

namespace DemkaEx
{
    public partial class MainForm : Form
    {
        public bool IsAdmin;
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            tabControl.SelectedTab.Controls.OfType<DataGridView>().FirstOrDefault().EndEdit();

            try
            {
                context.SaveChanges();
                MessageBox.Show("Данные успешно обновлены/сохранены!");
            }
            catch (DbUpdateException)
            {
                MessageBox.Show("Данный логин занят! Попробуйте другой!");
            }
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            try
            {
                var dgv = tabControl.SelectedTab.Controls.OfType<DataGridView>().FirstOrDefault();

                foreach (DataGridViewRow row in dgv.SelectedRows)
                {
                    dgv.Rows.Remove(row);
                    context.SaveChanges();
                }

                MessageBox.Show("Данные успешно удалены!");
            }
            catch
            {
                MessageBox.Show("Ошибка при удалении!");
            }
        }

        private void btnAPI_Click(object sender, EventArgs e)
        {
            using (var API = new APIForm())
                API.ShowDialog();
        }
    }
}
