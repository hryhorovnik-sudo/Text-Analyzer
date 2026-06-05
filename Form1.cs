using System.IO;

namespace TextAnalyzer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        void ApplyDarkTheme()
        {
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.ForeColor = System.Drawing.Color.White;

            rtbMain.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            rtbMain.ForeColor = System.Drawing.Color.White;

            txtSearch.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            txtSearch.ForeColor = System.Drawing.Color.White;

            txtReplaceFind.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            txtReplaceFind.ForeColor = System.Drawing.Color.White;

            txtReplaceWith.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            txtReplaceWith.ForeColor = System.Drawing.Color.White;

            foreach (Control c in this.Controls)
            {
                if (c is Button btn)
                {
                    btn.BackColor = System.Drawing.Color.FromArgb(63, 63, 70);
                    btn.ForeColor = System.Drawing.Color.White;
                }
            }
        }

        void ApplyLightTheme()
        {
            this.BackColor = System.Drawing.Color.White;
            this.ForeColor = System.Drawing.Color.Black;

            rtbMain.BackColor = System.Drawing.Color.White;
            rtbMain.ForeColor = System.Drawing.Color.Black;

            txtSearch.BackColor = System.Drawing.Color.White;
            txtSearch.ForeColor = System.Drawing.Color.Black;

            txtReplaceFind.BackColor = System.Drawing.Color.White;
            txtReplaceFind.ForeColor = System.Drawing.Color.Black;

            txtReplaceWith.BackColor = System.Drawing.Color.White;
            txtReplaceWith.ForeColor = System.Drawing.Color.Black;

            foreach (Control c in this.Controls)
            {
                if (c is Button btn)
                {
                    btn.BackColor = System.Drawing.Color.LightGray;
                    btn.ForeColor = System.Drawing.Color.Black;
                }
            }
        }
        int searchIndex = 0;
        bool isDarkTheme = false;
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Text files (*.txt)|*.txt";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                rtbMain.Text = File.ReadAllText(openFileDialog.FileName);
            }
        }

        //  private void btnAnalyze_Click(object sender, EventArgs e)
        //  {
        //      string text = rtbMain.Text;

        //      int characters = text.Length;

        //      int words = text.Split(new char[] { ' ', '\n', '\r', '\t' },
        //      StringSplitOptions.RemoveEmptyEntries).Length;

        //      int lines = rtbMain.Lines.Length;

        //      lblResult.Text =
        //"Кількість символів: " + characters +
        //"\nКількість слів: " + words +
        //"\nКількість рядків: " + lines;
        //  }

        private void btnClear_Click(object sender, EventArgs e)
        {
            rtbMain.Clear();
            lblResult.Text = "";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Text files (*.txt)|*.txt";
            sfd.Title = "Зберегти файл";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, rtbMain.Text);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string word = txtSearch.Text;

            if (string.IsNullOrWhiteSpace(word))
            {
                MessageBox.Show("Введи слово для пошуку!");
                return;
            }

            // сброс выделения
            rtbMain.SelectAll();
            rtbMain.SelectionBackColor = rtbMain.BackColor;

            int index = 0;
            int count = 0;

            while ((index = rtbMain.Text.IndexOf(word, index, StringComparison.OrdinalIgnoreCase)) != -1)
            {
                rtbMain.Select(index, word.Length);
                rtbMain.SelectionBackColor = System.Drawing.Color.Yellow;

                index += word.Length;
                count++;
            }

            MessageBox.Show("ЗНайдено: " + count + " раз(а)");

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxMain_TextChanged(object sender, EventArgs e)
        {
            string text = rtbMain.Text;

            int characters = text.Length;

            int words = text.Split(new char[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries).Length;

            int lines = rtbMain.Lines.Length;

            lblStats.Text =
                $"Символи: {characters} | Слова: {words} | Строки: {lines}";


        }
        //string autoSavePath = "";
        //private void Form1_Load(object sender, EventArgs e)
        //{
        //    SaveFileDialog sfd = new SaveFileDialog();
        //    sfd.Filter = "Text files (*.txt)|*.txt";
        //    sfd.Title = "Будь ласка, виберіть файл для автозбереження";

        //    if (sfd.ShowDialog() == DialogResult.OK)
        //    {
        //        autoSavePath = sfd.FileName;
        //    }
        //}

        //private void autoSaveTimer_Tick(object sender, EventArgs e)
        //{
        //    if (string.IsNullOrEmpty(autoSavePath))
        //        return;

        //    File.WriteAllText(autoSavePath, rtbMain.Text);
        //}

        private void btnTheme_Click(object sender, EventArgs e)
        {
            isDarkTheme = !isDarkTheme;

            if (isDarkTheme)
            {
                ApplyDarkTheme();
                btnThemeToggle.Text = "Світла тема";
            }
            else
            {
                ApplyLightTheme();
                btnThemeToggle.Text = "Темна тема";
            }
        }

        private void btnFindNext_Click(object sender, EventArgs e)
        {
            string word = txtSearch.Text;
            string text = rtbMain.Text;

            if (string.IsNullOrWhiteSpace(word))
            {
                MessageBox.Show("Введіть слово для пошуку!");
                return;
            }

            int index = text.IndexOf(word, searchIndex, StringComparison.OrdinalIgnoreCase);

            if (index != -1)
            {
                rtbMain.Focus();
                rtbMain.Select(index, word.Length);

                searchIndex = index + word.Length;
            }
            else
            {
                MessageBox.Show("Більше нічого не знайдено.");
                searchIndex = 0;
            }
        }

        private void btnReplace_Click(object sender, EventArgs e)
        {
            string find = txtReplaceFind.Text;
            string replace = txtReplaceWith.Text;

            if (string.IsNullOrWhiteSpace(find))
            {
                MessageBox.Show("Введи слово для зміни!");
                return;
            }

            rtbMain.Text = rtbMain.Text.Replace(find, replace);

            MessageBox.Show("Зміна зроблена!");
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Текстовий редактор та аналізатор тексту\nВсі функції можна дізнатися в записці \nВерсія 1.0",
                "Про програму"
            );
        }
    }
}
