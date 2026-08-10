using Library.DAL.Data.Repositories;
using Library.DAL.Entities;
using Library.DAL.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace Library.Presentation
{
	public partial class Form1 : Form
	{
		private readonly LibraryRepository _repository;
		private int _selectedBookId = 0;
		private int _selectedMemberId = 0;

		public Form1()
		{
			InitializeComponent();
			_repository = new LibraryRepository();
			LoadCombos();
			RefreshBooksGrid();
			RefreshMembersGrid();
			RefreshActiveLoansGrid();
			ApplyModernStyleToGrid(dgvBooksAdmin);
			ApplyModernStyleToGrid(dgvMembersAdmin);
			ApplyModernStyleToGrid(dgvActiveLoans);
			ApplyModernStyleToGrid(dgvReports);
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			LoadCombos();
			RefreshBooksGrid();
			RefreshMembersGrid();
			RefreshActiveLoansGrid();
			ApplyModernStyleToGrid(dgvBooksAdmin);
			ApplyModernStyleToGrid(dgvMembersAdmin);
			ApplyModernStyleToGrid(dgvActiveLoans);
			ApplyModernStyleToGrid(dgvReports);
		}


		private void LoadCombos()
		{
			// 1. Authors
			cmbAuthors.DataSource = _repository.GetAllAuthorsWithBooks();
			cmbAuthors.DisplayMember = "FirstName";
			cmbAuthors.ValueMember = "Id";

			// 2. Categories
			cmbCategories.DataSource = _repository.GetAllCategories();
			cmbCategories.DisplayMember = "Title";
			cmbCategories.ValueMember = "Id";

			// 3. Member Status
			cmbMemberStatus.DataSource = Enum.GetValues(typeof(MemberStatus));


			var allMembersBorrow = _repository.GetAllMembers();
			cmbBorrowMember.DataSource = allMembersBorrow;
			cmbBorrowMember.DisplayMember = "Name";
			cmbBorrowMember.ValueMember = "Id";

			var allBooksBorrow = _repository.GetAllBooksOnly();
			cmbBorrowBook.DataSource = allBooksBorrow;
			cmbBorrowBook.DisplayMember = "Title";
			cmbBorrowBook.ValueMember = "Id";

			RefreshReturnMembersCombo();

			var allBooksReturn = _repository.GetAllBooksOnly();
			cmbReturnBook.DataSource = allBooksReturn;
			cmbReturnBook.DisplayMember = "Title";
			cmbReturnBook.ValueMember = "Id";


			cmbReportType.Items.Add("Overdue Loans (Late Returns)");
			cmbReportType.Items.Add("Most Popular Books");
			if (cmbReportType.Items.Count > 0)
				cmbReportType.SelectedIndex = 0;

			cmbBorrowCategory.DataSource = _repository.GetAllCategories();
			cmbBorrowCategory.DisplayMember = "Title";
			cmbBorrowCategory.ValueMember = "Id";
			cmbBorrowCategory.SelectedIndex = -1;

		}

		private void RefreshReturnMembersCombo()
		{
			var activeBorrowers = _repository.GetMembersWithActiveLoans();
			cmbReturnMember.DataSource = activeBorrowers;
			cmbReturnMember.DisplayMember = "Name";
			cmbReturnMember.ValueMember = "Id";
		}
		private void RefreshBooksGrid()
		{
			dgvBooksAdmin.DataSource = _repository.GetBooksForDisplay();

			dgvBooksAdmin.Columns["Id"].Visible = false;
			dgvBooksAdmin.Columns["AuthorId"].Visible = false;
			dgvBooksAdmin.Columns["CategoryId"].Visible = false;

			dgvBooksAdmin.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		}

		private void RefreshMembersGrid()
		{
			dgvMembersAdmin.DataSource = _repository.GetMembersForDisplay();
			dgvMembersAdmin.Columns["Id"].Visible = false;
			dgvMembersAdmin.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		}
		private void RefreshActiveLoansGrid()
		{
			dgvActiveLoans.DataSource = _repository.GetActiveLoansForDisplay();
			dgvActiveLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		}

		private void btnAddBook_Click(object sender, EventArgs e)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(textTitle.Text))
				{
					MessageBox.Show("Please enter the book title.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				var newBook = new Book
				{
					Title = textTitle.Text,
					Price = numPrice.Value,
					PublicationYear = (int)numYear.Value,
					TotalCopies = (int)numCopies.Value,
					AvailableCopies = (int)numCopies.Value,
					AuthorId = (int)cmbAuthors.SelectedValue,
					CategoryId = (int)cmbCategories.SelectedValue
				};

				_repository.AddBook(newBook);
				MessageBox.Show("Book added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

				RefreshBooksGrid();
				btnClear.PerformClick();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnUpdateBook_Click(object sender, EventArgs e)
		{
			try
			{
				if (_selectedBookId == 0)
				{
					MessageBox.Show("Please select a book from the table first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				var updatedBook = new Book
				{
					Id = _selectedBookId,
					Title = textTitle.Text,
					Price = numPrice.Value,
					PublicationYear = (int)numYear.Value,
					TotalCopies = (int)numCopies.Value,
					AuthorId = (int)cmbAuthors.SelectedValue,
					CategoryId = (int)cmbCategories.SelectedValue
				};

				_repository.UpdateBook(updatedBook);
				MessageBox.Show("Book updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

				RefreshBooksGrid();
				btnClear.PerformClick();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnDeleteBook_Click(object sender, EventArgs e)
		{
			try
			{
				if (_selectedBookId == 0)
				{
					MessageBox.Show("Please select a book from the table first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}


				var result = MessageBox.Show("Are you sure you want to delete this book?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

				if (result == DialogResult.Yes)
				{
					_repository.DeleteBook(_selectedBookId);
					MessageBox.Show("Book deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

					RefreshBooksGrid();
					btnClear.PerformClick();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Cannot delete this book. It might be linked to active loans.\n\nDetails: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnClear_Click(object sender, EventArgs e)
		{
			_selectedBookId = 0;
			textTitle.Clear();
			numPrice.Value = 0;
			numYear.Value = 1950;
			numCopies.Value = 0;

			if (cmbAuthors.Items.Count > 0) cmbAuthors.SelectedIndex = 0;
			if (cmbCategories.Items.Count > 0) cmbCategories.SelectedIndex = 0;
		}

		private void dgvBooksAdmin_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dgvBooksAdmin.Rows[e.RowIndex];

				_selectedBookId = Convert.ToInt32(row.Cells["Id"].Value);
				textTitle.Text = row.Cells["Title"].Value.ToString();
				numPrice.Value = Convert.ToDecimal(row.Cells["Price"].Value);
				numYear.Value = Convert.ToInt32(row.Cells["Year"].Value);
				numCopies.Value = Convert.ToInt32(row.Cells["Total"].Value);
				cmbAuthors.SelectedValue = row.Cells["AuthorId"].Value;
				cmbCategories.SelectedValue = row.Cells["CategoryId"].Value;
			}
		}

		private void btnClearMember_Click(object sender, EventArgs e)
		{
			_selectedMemberId = 0;
			txtName.Clear();
			txtEmail.Clear();
			txtPhone.Clear();
			txtAddress.Clear();
			dtpJoinDate.Value = DateTime.Now;
			if (cmbMemberStatus.Items.Count > 0) cmbMemberStatus.SelectedIndex = 0;
		}

		private void dgvMembersAdmin_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dgvMembersAdmin.Rows[e.RowIndex];

				_selectedMemberId = Convert.ToInt32(row.Cells["Id"].Value);
				txtName.Text = row.Cells["Name"].Value.ToString();
				txtEmail.Text = row.Cells["Email"].Value.ToString();
				txtPhone.Text = row.Cells["Phone"].Value.ToString();
				txtAddress.Text = row.Cells["Address"].Value.ToString();
				dtpJoinDate.Value = Convert.ToDateTime(row.Cells["JoinDate"].Value);
				cmbMemberStatus.SelectedItem = Enum.Parse(typeof(MemberStatus), row.Cells["Status"].Value.ToString());
			}
		}

		private void btnAddMember_Click(object sender, EventArgs e)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
				{
					MessageBox.Show("Please enter Name and Email.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || cmbMemberStatus.SelectedItem == null)
				{
					MessageBox.Show("Please enter Name, Email, and select a Status.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}
				var newMember = new Member
				{
					Name = txtName.Text,
					Email = txtEmail.Text,
					PhoneNumber = txtPhone.Text,
					Address = txtAddress.Text,
					MembershipDate = dtpJoinDate.Value,
					Status = (MemberStatus)cmbMemberStatus.SelectedItem
				};

				_repository.AddMember(newMember);
				MessageBox.Show("Member added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

				RefreshMembersGrid();
				btnClearMember.PerformClick();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnUpdateMember_Click(object sender, EventArgs e)
		{
			try
			{
				if (_selectedMemberId == 0)
				{
					MessageBox.Show("Please select a member first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				var updatedMember = new Member
				{
					Id = _selectedMemberId,
					Name = txtName.Text,
					Email = txtEmail.Text,
					PhoneNumber = txtPhone.Text,
					Address = txtAddress.Text,
					MembershipDate = dtpJoinDate.Value,
					Status = (MemberStatus)cmbMemberStatus.SelectedItem
				};

				_repository.UpdateMember(updatedMember);
				MessageBox.Show("Member updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

				RefreshMembersGrid();
				btnClearMember.PerformClick();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnDeleteMember_Click(object sender, EventArgs e)
		{
			try
			{
				if (_selectedMemberId == 0)
				{
					MessageBox.Show("Please select a member first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				var result = MessageBox.Show("Are you sure you want to delete this member?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

				if (result == DialogResult.Yes)
				{
					_repository.DeleteMember(_selectedMemberId);
					MessageBox.Show("Member deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

					RefreshMembersGrid();
					btnClearMember.PerformClick();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnRefreshLoans_Click(object sender, EventArgs e)
		{
			RefreshActiveLoansGrid();
		}

		private void btnBorrow_Click(object sender, EventArgs e)
		{
			try
			{
				int memberId = (int)cmbBorrowMember.SelectedValue;
				int bookId = (int)cmbBorrowBook.SelectedValue;
				int days = (int)numBorrowDays.Value;

				_repository.BorrowBook(memberId, bookId, days);

				MessageBox.Show("Book borrowed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
				RefreshActiveLoansGrid();
				RefreshReturnMembersCombo();
				RefreshBooksGrid();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnReturn_Click(object sender, EventArgs e)
		{
			try
			{
				int memberId = (int)cmbReturnMember.SelectedValue;
				int bookId = (int)cmbReturnBook.SelectedValue;
				DateTime returnDate = dtpReturnDate.Value;

				decimal fineAmount = _repository.ReturnBook(memberId, bookId, returnDate);
				if (fineAmount > 0)
				{
					string alertMessage = $"Book returned successfully.\n\n" +
										  $"⚠️ ATTENTION: The book was returned late!\n" +
										  $"A fine of {fineAmount} EGP has been issued.\n" +
										  $"Member Status: Suspended until the fine is paid.";

					MessageBox.Show(alertMessage, "Late Return Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
				else
				{
					MessageBox.Show("Book returned successfully! No fines applied.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}

				RefreshActiveLoansGrid();
				RefreshReturnMembersCombo();
				RefreshBooksGrid();
				RefreshMembersGrid();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void txtSearchBook_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(txtSearchBook.Text))
				{
					RefreshBooksGrid();
				}
				else
				{
					dgvBooksAdmin.DataSource = _repository.SearchBooks(txtSearchBook.Text);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}

		private void btnGenerateReport_Click(object sender, EventArgs e)
		{
			try
			{
				if (cmbReportType.SelectedIndex == 0)
				{
					dgvReports.DataSource = _repository.GetOverdueLoans();
				}
				else if (cmbReportType.SelectedIndex == 1)
				{
					dgvReports.DataSource = _repository.GetMostPopularBooks();
				}

				dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void cmbBorrowCategory_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{

				if (cmbBorrowCategory.SelectedValue is int categoryId)
				{
					var filteredBooks = _repository.GetBooksByCategoryId(categoryId);

					cmbBorrowBook.DataSource = filteredBooks;
					cmbBorrowBook.DisplayMember = "Title";
					cmbBorrowBook.ValueMember = "Id";

					if (filteredBooks.Count == 0)
					{
						cmbBorrowBook.Text = "No books available";
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		private void btnGoToBooks_Click(object sender, EventArgs e)
		{
			tabControl1.SelectedIndex = 1;
		}

		private void btnGoToMembers_Click(object sender, EventArgs e)
		{
			tabControl1.SelectedIndex = 2;
		}

		private void btnGoToLoans_Click(object sender, EventArgs e)
		{
			tabControl1.SelectedIndex = 3;
		}

		private void btnGoToReports_Click(object sender, EventArgs e)
		{
			tabControl1.SelectedIndex = 4;
		}

		private void btnBackToHome_Click(object sender, EventArgs e)
		{
			tabControl1.SelectedIndex = 0;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			tabControl1.SelectedIndex = 0;
		}

		private void button2_Click(object sender, EventArgs e)
		{
			tabControl1.SelectedIndex = 0;
		}

		private void button3_Click(object sender, EventArgs e)
		{
			tabControl1.SelectedIndex = 0;
		}

		private void ApplyModernStyleToGrid(DataGridView dgv)
		{
			dgv.BorderStyle = BorderStyle.None;
			dgv.BackgroundColor = Color.White;
			dgv.RowHeadersVisible = false;
			dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgv.AllowUserToResizeRows = false;
			dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

			dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
			dgv.GridColor = Color.FromArgb(224, 224, 224);

			dgv.EnableHeadersVisualStyles = false;
			dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

			dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 41, 55);
			dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
			dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
			dgv.ColumnHeadersHeight = 40;

			dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
			dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(203, 213, 225);
			dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
			dgv.RowTemplate.Height = 35;

			dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
		}

		private void btnPayFines_Click(object sender, EventArgs e)
		{
			try
			{

				if (_selectedMemberId == 0)
				{
					MessageBox.Show("Please select a suspended member from the list first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				var confirmResult = MessageBox.Show("Did you collect the fine amount from the member?",
											 "Confirm Payment",
											 MessageBoxButtons.YesNo,
											 MessageBoxIcon.Question);

				if (confirmResult == DialogResult.Yes)
				{
					_repository.PayMemberFines(_selectedMemberId);

					MessageBox.Show("Fines paid successfully. Member account is now ACTIVE.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

					RefreshMembersGrid();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		

		
	}
}
