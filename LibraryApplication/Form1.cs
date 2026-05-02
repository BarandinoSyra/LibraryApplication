using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryApplication
{
    public partial class Form1 : Form
    {
        private List<LibraryApp> books;
        public Form1()
        {
            InitializeComponent();
            books = new List<LibraryApp>();

            books.Add(new LibraryApp());
            RefreshList();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void RefreshList()
        {
            lstBooks.Items.Clear();
            foreach (var b in books)
            {
                lstBooks.Items.Add($"{b.Title} — {b.ISBN}");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtISBN.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYearPublished.Clear();
            txtCopiesAvailable.Clear();
            txtISBN.Focus();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                books.RemoveAt(lstBooks.SelectedIndex);
                RefreshList();
                txtDetails.Clear();
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex < 0) return;

            var book = books[lstBooks.SelectedIndex];
            book.ReturnCopy();

            txtDetails.Text = book.GetDetails();
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex < 0) return;

            var book = books[lstBooks.SelectedIndex];

            if (!book.BorrowCopy())
                MessageBox.Show("No copies available.");

            txtDetails.Text = book.GetDetails();
        }

        private void lstBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                txtDetails.Text = books[lstBooks.SelectedIndex].GetDetails();
            }
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            if (txtISBN.Text == "" || txtTitle.Text == "" || txtAuthor.Text == "")
            {
                MessageBox.Show("ISBN, Title, and Author are required.");
                return;
            }

            LibraryApp book;

            if (txtYearPublished.Text == "" && txtCopiesAvailable.Text == "")
            {
                book = new LibraryApp(txtISBN.Text, txtTitle.Text, txtAuthor.Text);
            }
            else
            {
                if (!int.TryParse(txtYearPublished.Text, out int year) ||
                    !int.TryParse(txtCopiesAvailable.Text, out int copies))
                {
                    MessageBox.Show("Invalid year or copies.");
                    return;
                }

                book = new LibraryApp(txtISBN.Text, txtTitle.Text, txtAuthor.Text, year, copies);
            }

            books.Add(book);
            RefreshList();
        }
    }
}
