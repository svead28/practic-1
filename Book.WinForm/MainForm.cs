using System;
using System.Linq;
using System.Windows.Forms;
using BookModel;
using BookLogic;

namespace Book.WinForm
{
    public partial class MainForm : Form
    {
        private BookLogic.BookLogic _logic;
        public MainForm()
        {
            InitializeComponent();
            _logic = new BookLogic.BookLogic(new InMemoryBookRepository());
            RefreshGrid();
        }
        private void RefreshGrid()
        {
            dgvBooks.DataSource = _logic.GetAllBooks()
                .Select(b => new { b.Id, b.Title, b.Author, b.Year })
                .ToList();
        }

        private void ClearInputs()
        {
            txtTitle.Text = "";
            txtAuthor.Text = "";
            txtYear.Text = "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int year;
            int.TryParse(txtYear.Text, out year);

            BookModel.Book newBook = new BookModel.Book
            {
                Title = txtTitle.Text,
                Author = txtAuthor.Text,
                Year = year
            };

            _logic.AddBook(newBook);
            RefreshGrid();
            ClearInputs();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null) return;

            int id = (int)dgvBooks.CurrentRow.Cells["Id"].Value;
            int year;
            int.TryParse(txtYear.Text, out year);

            BookModel.Book updatedBook = new BookModel.Book
            {
                Id = id,
                Title = txtTitle.Text,
                Author = txtAuthor.Text,
                Year = year
            };

            _logic.UpdateBook(updatedBook);
            RefreshGrid();
            ClearInputs();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null) return;

            int id = (int)dgvBooks.CurrentRow.Cells["Id"].Value;
            _logic.RemoveBook(id);
            RefreshGrid();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string author = txtAuthor.Text;
            dgvBooks.DataSource = _logic.GetBooksByAuthor(author)
                .Select(b => new { b.Id, b.Title, b.Author, b.Year })
                .ToList();
        }

        private void btnGroupByYear_Click(object sender, EventArgs e)
        {
            dgvBooks.DataSource = _logic.GetBooksGroupedByYear().ToList();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }
    }
}
