using bookshop.Models;
using bookshop.Properties;
using Microsoft.EntityFrameworkCore;

namespace bookshop
{
    public partial class FormProducts : Form
    {
        public User CurrentUser { get; private set; }
        public bool IsGuest { get; private set; }
        public FormProducts(User user, bool guest)
        {
            InitializeComponent();

            var colPhoto = new DataGridViewImageColumn();
            colPhoto.Name = "colPhoto";
            colPhoto.ImageLayout = DataGridViewImageCellLayout.Zoom;
            colPhoto.Width = 100;
            colPhoto.FillWeight = 15;
            dvgProducts.RowTemplate.Height = 100;

            var colInfo = new DataGridViewTextBoxColumn();
            colInfo.Name = "colInfo";
            colInfo.FillWeight = 85;
            colInfo.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dvgProducts.Columns.AddRange(
            [
                colPhoto, colInfo
            ]);
            CurrentUser = user;
            IsGuest = guest;

            lblUserName.Text = IsGuest ? "Гость" : CurrentUser.Fullname;

            LoadBooks();
        }

        private void LoadBooks()
        {
            try
            {
                using (var db = new BookshopContext())
                {

                    var books = db.Book
                        .Include(i => i.Author)
                        .Include(i => i.Genre)
                        .Include(i => i.PublishingHouse)
                        .Include(i => i.BookLoans)
                        .ToList();

                    dvgProducts.SuspendLayout();
                    dvgProducts.Rows.Clear();

                    foreach (var book in books)
                    {
                        int rowIndex = dvgProducts.Rows.Add();
                        var row = dvgProducts.Rows[rowIndex];

                        row.Cells["colPhoto"].Value = LoadBookImage(book.PhotoUrl);

                        row.Cells["colInfo"].Value = FormatBookInfo(book);
                        ApplyRowStyles(row, book);
                    }
                    dvgProducts.ResumeLayout();
                    dvgProducts.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyRowStyles(DataGridViewRow row, Book book)
        {
            if (book.Available <= 0)
            {
                row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FFCCCC");
                row.DefaultCellStyle.ForeColor = Color.Black;
                return;
            }
            if (book.Available <= 2)
            {
                row.DefaultCellStyle.BackColor =
                    ColorTranslator.FromHtml("#FFF3CD");
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
            bool hasOverdue = book.BookLoans.Any(l =>
                l.PlannedReturnDate == null &&
                l.DateOfIssue.AddDays(30) < DateOnly.FromDateTime(DateTime.Now)
            );


            if (hasOverdue)
            {
                row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#D4EDDA");
            }
        }

        private string FormatBookInfo(Book book)
        {
            return
                $"ISBN: {book.Isbn}" + Environment.NewLine +
                $"Название: {book.NameBook}" + Environment.NewLine +
                $"Автор: {book.Author.Author1}" + Environment.NewLine +
                $"Жанр: {book.Genre.Genre1}" + Environment.NewLine +
                $"Издательство: {book.PublishingHouse.NameHouse}" + Environment.NewLine +
                $"Год издания: {book.YearPublish}" + Environment.NewLine +
                $"Страниц: {book.Page}" + Environment.NewLine +
                $"Всего экземпляров: {book.TotalCopies}" + Environment.NewLine +
                $"Доступно экземпляров: {book.Available}" + Environment.NewLine +
                $"Аннотация: {book.Description}";
        }

        private Image LoadBookImage(string photoUrl)
        {
            if (!String.IsNullOrEmpty(photoUrl))
            {
                object obj = Resources.ResourceManager.GetObject(photoUrl);

                if (obj != null)
                {
                    return (Image)obj;
                }
            }

            return Resources.picture;
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
