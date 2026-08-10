namespace Library.Presentation
{
	partial class Form1
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			tabControl1 = new TabControl();
			tabPage5 = new TabPage();
			panel1 = new Panel();
			btnGoToReports = new Button();
			btnGoToLoans = new Button();
			btnGoToMembers = new Button();
			btnGoToBooks = new Button();
			tabPage1 = new TabPage();
			panel2 = new Panel();
			label1 = new Label();
			textTitle = new TextBox();
			Price = new Label();
			numPrice = new NumericUpDown();
			numYear = new NumericUpDown();
			label2 = new Label();
			label3 = new Label();
			numCopies = new NumericUpDown();
			cmbCategories = new ComboBox();
			label5 = new Label();
			label4 = new Label();
			cmbAuthors = new ComboBox();
			btnBackToHome = new Button();
			label18 = new Label();
			txtSearchBook = new TextBox();
			btnClear = new Button();
			btnDeleteBook = new Button();
			btnUpdateBook = new Button();
			btnAddBook = new Button();
			dgvBooksAdmin = new DataGridView();
			tabPage2 = new TabPage();
			btnPayFines = new Button();
			panel3 = new Panel();
			txtName = new TextBox();
			label6 = new Label();
			txtEmail = new TextBox();
			label7 = new Label();
			txtPhone = new TextBox();
			label8 = new Label();
			cmbMemberStatus = new ComboBox();
			label11 = new Label();
			txtAddress = new TextBox();
			label9 = new Label();
			label10 = new Label();
			dtpJoinDate = new DateTimePicker();
			button1 = new Button();
			btnClearMember = new Button();
			btnDeleteMember = new Button();
			btnUpdateMember = new Button();
			btnAddMember = new Button();
			dgvMembersAdmin = new DataGridView();
			tabPage3 = new TabPage();
			button2 = new Button();
			btnRefreshLoans = new Button();
			dgvActiveLoans = new DataGridView();
			groupBox2 = new GroupBox();
			btnReturn = new Button();
			label17 = new Label();
			dtpReturnDate = new DateTimePicker();
			label16 = new Label();
			cmbReturnBook = new ComboBox();
			label15 = new Label();
			cmbReturnMember = new ComboBox();
			groupBox1 = new GroupBox();
			label19 = new Label();
			cmbBorrowCategory = new ComboBox();
			btnBorrow = new Button();
			label14 = new Label();
			numBorrowDays = new NumericUpDown();
			label13 = new Label();
			label12 = new Label();
			cmbBorrowBook = new ComboBox();
			cmbBorrowMember = new ComboBox();
			tabPage4 = new TabPage();
			panel4 = new Panel();
			label21 = new Label();
			label20 = new Label();
			cmbReportType = new ComboBox();
			btnGenerateReport = new Button();
			button3 = new Button();
			dgvReports = new DataGridView();
			tabControl1.SuspendLayout();
			tabPage5.SuspendLayout();
			panel1.SuspendLayout();
			tabPage1.SuspendLayout();
			panel2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
			((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
			((System.ComponentModel.ISupportInitialize)numCopies).BeginInit();
			((System.ComponentModel.ISupportInitialize)dgvBooksAdmin).BeginInit();
			tabPage2.SuspendLayout();
			panel3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvMembersAdmin).BeginInit();
			tabPage3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvActiveLoans).BeginInit();
			groupBox2.SuspendLayout();
			groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)numBorrowDays).BeginInit();
			tabPage4.SuspendLayout();
			panel4.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvReports).BeginInit();
			SuspendLayout();
			// 
			// tabControl1
			// 
			tabControl1.Appearance = TabAppearance.FlatButtons;
			tabControl1.Controls.Add(tabPage5);
			tabControl1.Controls.Add(tabPage1);
			tabControl1.Controls.Add(tabPage2);
			tabControl1.Controls.Add(tabPage3);
			tabControl1.Controls.Add(tabPage4);
			tabControl1.Dock = DockStyle.Fill;
			tabControl1.ItemSize = new Size(0, 1);
			tabControl1.Location = new Point(0, 0);
			tabControl1.Name = "tabControl1";
			tabControl1.SelectedIndex = 0;
			tabControl1.Size = new Size(1072, 661);
			tabControl1.SizeMode = TabSizeMode.Fixed;
			tabControl1.TabIndex = 0;
			// 
			// tabPage5
			// 
			tabPage5.BackgroundImage = Properties.Resources.Screenshot_2026_05_18_170912;
			tabPage5.BackgroundImageLayout = ImageLayout.Stretch;
			tabPage5.Controls.Add(panel1);
			tabPage5.Location = new Point(4, 5);
			tabPage5.Name = "tabPage5";
			tabPage5.Size = new Size(1064, 652);
			tabPage5.TabIndex = 4;
			tabPage5.Text = "Home";
			tabPage5.UseVisualStyleBackColor = true;
			// 
			// panel1
			// 
			panel1.BackColor = Color.FromArgb(23, 33, 43);
			panel1.Controls.Add(btnGoToReports);
			panel1.Controls.Add(btnGoToLoans);
			panel1.Controls.Add(btnGoToMembers);
			panel1.Controls.Add(btnGoToBooks);
			panel1.Dock = DockStyle.Left;
			panel1.Location = new Point(0, 0);
			panel1.Name = "panel1";
			panel1.Size = new Size(250, 652);
			panel1.TabIndex = 0;
			// 
			// btnGoToReports
			// 
			btnGoToReports.BackColor = Color.Cyan;
			btnGoToReports.FlatAppearance.BorderSize = 0;
			btnGoToReports.FlatStyle = FlatStyle.Flat;
			btnGoToReports.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnGoToReports.Location = new Point(18, 302);
			btnGoToReports.Name = "btnGoToReports";
			btnGoToReports.Size = new Size(217, 48);
			btnGoToReports.TabIndex = 3;
			btnGoToReports.Text = "Reports";
			btnGoToReports.UseVisualStyleBackColor = false;
			btnGoToReports.Click += btnGoToReports_Click;
			// 
			// btnGoToLoans
			// 
			btnGoToLoans.BackColor = Color.Cyan;
			btnGoToLoans.FlatAppearance.BorderSize = 0;
			btnGoToLoans.FlatStyle = FlatStyle.Flat;
			btnGoToLoans.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnGoToLoans.Location = new Point(18, 213);
			btnGoToLoans.Name = "btnGoToLoans";
			btnGoToLoans.Size = new Size(217, 48);
			btnGoToLoans.TabIndex = 2;
			btnGoToLoans.Text = "Loans & Returns";
			btnGoToLoans.UseVisualStyleBackColor = false;
			btnGoToLoans.Click += btnGoToLoans_Click;
			// 
			// btnGoToMembers
			// 
			btnGoToMembers.BackColor = Color.Cyan;
			btnGoToMembers.FlatAppearance.BorderSize = 0;
			btnGoToMembers.FlatStyle = FlatStyle.Flat;
			btnGoToMembers.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnGoToMembers.Location = new Point(18, 112);
			btnGoToMembers.Name = "btnGoToMembers";
			btnGoToMembers.Size = new Size(217, 48);
			btnGoToMembers.TabIndex = 1;
			btnGoToMembers.Text = "Manage Members";
			btnGoToMembers.UseVisualStyleBackColor = false;
			btnGoToMembers.Click += btnGoToMembers_Click;
			// 
			// btnGoToBooks
			// 
			btnGoToBooks.BackColor = Color.Cyan;
			btnGoToBooks.FlatAppearance.BorderSize = 0;
			btnGoToBooks.FlatStyle = FlatStyle.Flat;
			btnGoToBooks.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnGoToBooks.Location = new Point(18, 22);
			btnGoToBooks.Name = "btnGoToBooks";
			btnGoToBooks.Size = new Size(217, 48);
			btnGoToBooks.TabIndex = 0;
			btnGoToBooks.Text = "Manage Books";
			btnGoToBooks.UseVisualStyleBackColor = false;
			btnGoToBooks.Click += btnGoToBooks_Click;
			// 
			// tabPage1
			// 
			tabPage1.BackColor = Color.FromArgb(245, 247, 250);
			tabPage1.Controls.Add(panel2);
			tabPage1.Controls.Add(btnBackToHome);
			tabPage1.Controls.Add(label18);
			tabPage1.Controls.Add(txtSearchBook);
			tabPage1.Controls.Add(btnClear);
			tabPage1.Controls.Add(btnDeleteBook);
			tabPage1.Controls.Add(btnUpdateBook);
			tabPage1.Controls.Add(btnAddBook);
			tabPage1.Controls.Add(dgvBooksAdmin);
			tabPage1.Location = new Point(4, 5);
			tabPage1.Name = "tabPage1";
			tabPage1.Padding = new Padding(3);
			tabPage1.Size = new Size(1064, 652);
			tabPage1.TabIndex = 0;
			tabPage1.Text = "Books";
			// 
			// panel2
			// 
			panel2.Controls.Add(label1);
			panel2.Controls.Add(textTitle);
			panel2.Controls.Add(Price);
			panel2.Controls.Add(numPrice);
			panel2.Controls.Add(numYear);
			panel2.Controls.Add(label2);
			panel2.Controls.Add(label3);
			panel2.Controls.Add(numCopies);
			panel2.Controls.Add(cmbCategories);
			panel2.Controls.Add(label5);
			panel2.Controls.Add(label4);
			panel2.Controls.Add(cmbAuthors);
			panel2.Location = new Point(26, 30);
			panel2.Name = "panel2";
			panel2.Size = new Size(919, 217);
			panel2.TabIndex = 20;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(45, 31);
			label1.Name = "label1";
			label1.Size = new Size(49, 20);
			label1.TabIndex = 2;
			label1.Text = "Name";
			// 
			// textTitle
			// 
			textTitle.Location = new Point(115, 28);
			textTitle.Name = "textTitle";
			textTitle.Size = new Size(125, 27);
			textTitle.TabIndex = 1;
			// 
			// Price
			// 
			Price.AutoSize = true;
			Price.Location = new Point(45, 123);
			Price.Name = "Price";
			Price.Size = new Size(41, 20);
			Price.TabIndex = 4;
			Price.Text = "Price";
			// 
			// numPrice
			// 
			numPrice.Location = new Point(115, 121);
			numPrice.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
			numPrice.Name = "numPrice";
			numPrice.Size = new Size(150, 27);
			numPrice.TabIndex = 3;
			// 
			// numYear
			// 
			numYear.Location = new Point(420, 29);
			numYear.Maximum = new decimal(new int[] { 2030, 0, 0, 0 });
			numYear.Minimum = new decimal(new int[] { 1950, 0, 0, 0 });
			numYear.Name = "numYear";
			numYear.Size = new Size(150, 27);
			numYear.TabIndex = 5;
			numYear.Value = new decimal(new int[] { 1950, 0, 0, 0 });
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(304, 33);
			label2.Name = "label2";
			label2.Size = new Size(88, 20);
			label2.TabIndex = 6;
			label2.Text = "Publish Year";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(315, 123);
			label3.Name = "label3";
			label3.Size = new Size(54, 20);
			label3.TabIndex = 8;
			label3.Text = "Copies";
			// 
			// numCopies
			// 
			numCopies.Location = new Point(420, 119);
			numCopies.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
			numCopies.Name = "numCopies";
			numCopies.Size = new Size(150, 27);
			numCopies.TabIndex = 7;
			// 
			// cmbCategories
			// 
			cmbCategories.FormattingEnabled = true;
			cmbCategories.Location = new Point(746, 118);
			cmbCategories.Name = "cmbCategories";
			cmbCategories.Size = new Size(151, 28);
			cmbCategories.TabIndex = 11;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(650, 126);
			label5.Name = "label5";
			label5.Size = new Size(69, 20);
			label5.TabIndex = 12;
			label5.Text = "Category";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(650, 28);
			label4.Name = "label4";
			label4.Size = new Size(54, 20);
			label4.TabIndex = 10;
			label4.Text = "Author";
			// 
			// cmbAuthors
			// 
			cmbAuthors.FormattingEnabled = true;
			cmbAuthors.Location = new Point(735, 25);
			cmbAuthors.Name = "cmbAuthors";
			cmbAuthors.Size = new Size(151, 28);
			cmbAuthors.TabIndex = 9;
			// 
			// btnBackToHome
			// 
			btnBackToHome.FlatAppearance.BorderSize = 0;
			btnBackToHome.FlatStyle = FlatStyle.Flat;
			btnBackToHome.Location = new Point(951, 16);
			btnBackToHome.Name = "btnBackToHome";
			btnBackToHome.Size = new Size(94, 29);
			btnBackToHome.TabIndex = 19;
			btnBackToHome.Text = "🏠 Home";
			btnBackToHome.UseVisualStyleBackColor = true;
			btnBackToHome.Click += btnBackToHome_Click;
			// 
			// label18
			// 
			label18.AutoSize = true;
			label18.BackColor = Color.Yellow;
			label18.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label18.Location = new Point(17, 362);
			label18.Name = "label18";
			label18.Size = new Size(69, 25);
			label18.TabIndex = 18;
			label18.Text = "Search";
			// 
			// txtSearchBook
			// 
			txtSearchBook.Location = new Point(107, 362);
			txtSearchBook.Name = "txtSearchBook";
			txtSearchBook.Size = new Size(125, 27);
			txtSearchBook.TabIndex = 17;
			txtSearchBook.TextChanged += txtSearchBook_TextChanged;
			// 
			// btnClear
			// 
			btnClear.BackColor = Color.FromArgb(224, 224, 224);
			btnClear.Cursor = Cursors.Hand;
			btnClear.FlatAppearance.BorderSize = 0;
			btnClear.FlatStyle = FlatStyle.Flat;
			btnClear.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btnClear.Location = new Point(636, 269);
			btnClear.Name = "btnClear";
			btnClear.Size = new Size(94, 41);
			btnClear.TabIndex = 16;
			btnClear.Text = "Clear";
			btnClear.UseVisualStyleBackColor = false;
			btnClear.Click += btnClear_Click;
			// 
			// btnDeleteBook
			// 
			btnDeleteBook.BackColor = Color.FromArgb(220, 53, 69);
			btnDeleteBook.Cursor = Cursors.Hand;
			btnDeleteBook.FlatAppearance.BorderSize = 0;
			btnDeleteBook.FlatStyle = FlatStyle.Flat;
			btnDeleteBook.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btnDeleteBook.ForeColor = Color.White;
			btnDeleteBook.Location = new Point(496, 269);
			btnDeleteBook.Name = "btnDeleteBook";
			btnDeleteBook.Size = new Size(100, 41);
			btnDeleteBook.TabIndex = 15;
			btnDeleteBook.Text = "Delete";
			btnDeleteBook.UseVisualStyleBackColor = false;
			btnDeleteBook.Click += btnDeleteBook_Click;
			// 
			// btnUpdateBook
			// 
			btnUpdateBook.BackColor = Color.FromArgb(0, 123, 255);
			btnUpdateBook.Cursor = Cursors.Hand;
			btnUpdateBook.FlatAppearance.BorderSize = 0;
			btnUpdateBook.FlatStyle = FlatStyle.Flat;
			btnUpdateBook.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btnUpdateBook.ForeColor = Color.White;
			btnUpdateBook.Location = new Point(356, 269);
			btnUpdateBook.Name = "btnUpdateBook";
			btnUpdateBook.Size = new Size(101, 41);
			btnUpdateBook.TabIndex = 14;
			btnUpdateBook.Text = "Update";
			btnUpdateBook.UseVisualStyleBackColor = false;
			btnUpdateBook.Click += btnUpdateBook_Click;
			// 
			// btnAddBook
			// 
			btnAddBook.BackColor = Color.FromArgb(40, 167, 69);
			btnAddBook.Cursor = Cursors.Hand;
			btnAddBook.FlatAppearance.BorderSize = 0;
			btnAddBook.FlatStyle = FlatStyle.Flat;
			btnAddBook.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btnAddBook.ForeColor = Color.White;
			btnAddBook.Location = new Point(226, 269);
			btnAddBook.Name = "btnAddBook";
			btnAddBook.Size = new Size(94, 41);
			btnAddBook.TabIndex = 13;
			btnAddBook.Text = "Add";
			btnAddBook.UseVisualStyleBackColor = false;
			btnAddBook.Click += btnAddBook_Click;
			// 
			// dgvBooksAdmin
			// 
			dgvBooksAdmin.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvBooksAdmin.Location = new Point(3, 402);
			dgvBooksAdmin.Name = "dgvBooksAdmin";
			dgvBooksAdmin.RowHeadersWidth = 51;
			dgvBooksAdmin.Size = new Size(1058, 242);
			dgvBooksAdmin.TabIndex = 0;
			dgvBooksAdmin.CellClick += dgvBooksAdmin_CellClick;
			// 
			// tabPage2
			// 
			tabPage2.Controls.Add(btnPayFines);
			tabPage2.Controls.Add(panel3);
			tabPage2.Controls.Add(button1);
			tabPage2.Controls.Add(btnClearMember);
			tabPage2.Controls.Add(btnDeleteMember);
			tabPage2.Controls.Add(btnUpdateMember);
			tabPage2.Controls.Add(btnAddMember);
			tabPage2.Controls.Add(dgvMembersAdmin);
			tabPage2.Location = new Point(4, 5);
			tabPage2.Name = "tabPage2";
			tabPage2.Padding = new Padding(3);
			tabPage2.Size = new Size(1064, 652);
			tabPage2.TabIndex = 1;
			tabPage2.Text = "Members";
			tabPage2.UseVisualStyleBackColor = true;
			// 
			// btnPayFines
			// 
			btnPayFines.BackColor = Color.Brown;
			btnPayFines.FlatAppearance.BorderSize = 0;
			btnPayFines.FlatStyle = FlatStyle.Flat;
			btnPayFines.Font = new Font("Segoe UI", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
			btnPayFines.ForeColor = Color.White;
			btnPayFines.Location = new Point(933, 341);
			btnPayFines.Name = "btnPayFines";
			btnPayFines.Size = new Size(109, 41);
			btnPayFines.TabIndex = 22;
			btnPayFines.Text = "Pay Fines";
			btnPayFines.UseVisualStyleBackColor = false;
			btnPayFines.Click += btnPayFines_Click;
			// 
			// panel3
			// 
			panel3.Controls.Add(txtName);
			panel3.Controls.Add(label6);
			panel3.Controls.Add(txtEmail);
			panel3.Controls.Add(label7);
			panel3.Controls.Add(txtPhone);
			panel3.Controls.Add(label8);
			panel3.Controls.Add(cmbMemberStatus);
			panel3.Controls.Add(label11);
			panel3.Controls.Add(txtAddress);
			panel3.Controls.Add(label9);
			panel3.Controls.Add(label10);
			panel3.Controls.Add(dtpJoinDate);
			panel3.Location = new Point(8, 20);
			panel3.Name = "panel3";
			panel3.Size = new Size(938, 217);
			panel3.TabIndex = 21;
			// 
			// txtName
			// 
			txtName.Location = new Point(175, 22);
			txtName.Name = "txtName";
			txtName.Size = new Size(125, 27);
			txtName.TabIndex = 1;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(119, 25);
			label6.Name = "label6";
			label6.Size = new Size(49, 20);
			label6.TabIndex = 2;
			label6.Text = "Name";
			// 
			// txtEmail
			// 
			txtEmail.Location = new Point(671, 22);
			txtEmail.Name = "txtEmail";
			txtEmail.Size = new Size(125, 27);
			txtEmail.TabIndex = 3;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Location = new Point(619, 25);
			label7.Name = "label7";
			label7.Size = new Size(46, 20);
			label7.TabIndex = 4;
			label7.Text = "Email";
			// 
			// txtPhone
			// 
			txtPhone.Location = new Point(414, 22);
			txtPhone.Name = "txtPhone";
			txtPhone.Size = new Size(125, 27);
			txtPhone.TabIndex = 5;
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Location = new Point(358, 22);
			label8.Name = "label8";
			label8.Size = new Size(50, 20);
			label8.TabIndex = 6;
			label8.Text = "Phone";
			// 
			// cmbMemberStatus
			// 
			cmbMemberStatus.FormattingEnabled = true;
			cmbMemberStatus.Location = new Point(423, 169);
			cmbMemberStatus.Name = "cmbMemberStatus";
			cmbMemberStatus.Size = new Size(151, 28);
			cmbMemberStatus.TabIndex = 11;
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.Location = new Point(358, 172);
			label11.Name = "label11";
			label11.Size = new Size(49, 20);
			label11.TabIndex = 12;
			label11.Text = "Status";
			// 
			// txtAddress
			// 
			txtAddress.Location = new Point(199, 85);
			txtAddress.Name = "txtAddress";
			txtAddress.Size = new Size(125, 27);
			txtAddress.TabIndex = 7;
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Location = new Point(131, 85);
			label9.Name = "label9";
			label9.Size = new Size(62, 20);
			label9.TabIndex = 8;
			label9.Text = "Address";
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.Location = new Point(414, 92);
			label10.Name = "label10";
			label10.Size = new Size(128, 20);
			label10.TabIndex = 10;
			label10.Text = "Membership Date";
			// 
			// dtpJoinDate
			// 
			dtpJoinDate.Location = new Point(551, 92);
			dtpJoinDate.Name = "dtpJoinDate";
			dtpJoinDate.Size = new Size(250, 27);
			dtpJoinDate.TabIndex = 9;
			// 
			// button1
			// 
			button1.Location = new Point(962, 7);
			button1.Name = "button1";
			button1.Size = new Size(94, 29);
			button1.TabIndex = 20;
			button1.Text = "🏠 Home";
			button1.UseVisualStyleBackColor = true;
			button1.Click += button1_Click;
			// 
			// btnClearMember
			// 
			btnClearMember.BackColor = Color.FromArgb(224, 224, 224);
			btnClearMember.Cursor = Cursors.Hand;
			btnClearMember.FlatAppearance.BorderSize = 0;
			btnClearMember.FlatStyle = FlatStyle.Flat;
			btnClearMember.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
			btnClearMember.Location = new Point(691, 315);
			btnClearMember.Name = "btnClearMember";
			btnClearMember.Size = new Size(99, 41);
			btnClearMember.TabIndex = 16;
			btnClearMember.Text = "Clear";
			btnClearMember.UseVisualStyleBackColor = false;
			btnClearMember.Click += btnClearMember_Click;
			// 
			// btnDeleteMember
			// 
			btnDeleteMember.BackColor = Color.FromArgb(220, 53, 69);
			btnDeleteMember.Cursor = Cursors.Hand;
			btnDeleteMember.FlatAppearance.BorderSize = 0;
			btnDeleteMember.FlatStyle = FlatStyle.Flat;
			btnDeleteMember.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
			btnDeleteMember.ForeColor = Color.White;
			btnDeleteMember.Location = new Point(559, 315);
			btnDeleteMember.Name = "btnDeleteMember";
			btnDeleteMember.Size = new Size(100, 41);
			btnDeleteMember.TabIndex = 15;
			btnDeleteMember.Text = "Delete";
			btnDeleteMember.UseVisualStyleBackColor = false;
			btnDeleteMember.Click += btnDeleteMember_Click;
			// 
			// btnUpdateMember
			// 
			btnUpdateMember.BackColor = Color.FromArgb(0, 123, 255);
			btnUpdateMember.Cursor = Cursors.Hand;
			btnUpdateMember.FlatAppearance.BorderSize = 0;
			btnUpdateMember.FlatStyle = FlatStyle.Flat;
			btnUpdateMember.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
			btnUpdateMember.ForeColor = Color.White;
			btnUpdateMember.Location = new Point(422, 315);
			btnUpdateMember.Name = "btnUpdateMember";
			btnUpdateMember.Size = new Size(98, 41);
			btnUpdateMember.TabIndex = 14;
			btnUpdateMember.Text = "Update";
			btnUpdateMember.UseVisualStyleBackColor = false;
			btnUpdateMember.Click += btnUpdateMember_Click;
			// 
			// btnAddMember
			// 
			btnAddMember.BackColor = Color.FromArgb(40, 167, 69);
			btnAddMember.Cursor = Cursors.Hand;
			btnAddMember.FlatAppearance.BorderSize = 0;
			btnAddMember.FlatStyle = FlatStyle.Flat;
			btnAddMember.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
			btnAddMember.ForeColor = Color.White;
			btnAddMember.Location = new Point(267, 315);
			btnAddMember.Name = "btnAddMember";
			btnAddMember.Size = new Size(99, 41);
			btnAddMember.TabIndex = 13;
			btnAddMember.Text = "Add";
			btnAddMember.UseVisualStyleBackColor = false;
			btnAddMember.Click += btnAddMember_Click;
			// 
			// dgvMembersAdmin
			// 
			dgvMembersAdmin.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvMembersAdmin.Location = new Point(3, 388);
			dgvMembersAdmin.Name = "dgvMembersAdmin";
			dgvMembersAdmin.RowHeadersWidth = 51;
			dgvMembersAdmin.Size = new Size(1058, 264);
			dgvMembersAdmin.TabIndex = 0;
			dgvMembersAdmin.CellContentClick += dgvMembersAdmin_CellContentClick;
			// 
			// tabPage3
			// 
			tabPage3.BackColor = Color.Gainsboro;
			tabPage3.Controls.Add(button2);
			tabPage3.Controls.Add(btnRefreshLoans);
			tabPage3.Controls.Add(dgvActiveLoans);
			tabPage3.Controls.Add(groupBox2);
			tabPage3.Controls.Add(groupBox1);
			tabPage3.Location = new Point(4, 5);
			tabPage3.Name = "tabPage3";
			tabPage3.Padding = new Padding(3);
			tabPage3.Size = new Size(1064, 652);
			tabPage3.TabIndex = 2;
			tabPage3.Text = "Loans & Returns";
			// 
			// button2
			// 
			button2.Location = new Point(962, 7);
			button2.Name = "button2";
			button2.Size = new Size(94, 29);
			button2.TabIndex = 20;
			button2.Text = "🏠 Home";
			button2.UseVisualStyleBackColor = true;
			button2.Click += button2_Click;
			// 
			// btnRefreshLoans
			// 
			btnRefreshLoans.Location = new Point(893, 361);
			btnRefreshLoans.Name = "btnRefreshLoans";
			btnRefreshLoans.Size = new Size(163, 29);
			btnRefreshLoans.TabIndex = 3;
			btnRefreshLoans.Text = "Refresh Active Loans";
			btnRefreshLoans.UseVisualStyleBackColor = true;
			btnRefreshLoans.Click += btnRefreshLoans_Click;
			// 
			// dgvActiveLoans
			// 
			dgvActiveLoans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvActiveLoans.Location = new Point(3, 396);
			dgvActiveLoans.Name = "dgvActiveLoans";
			dgvActiveLoans.RowHeadersWidth = 51;
			dgvActiveLoans.Size = new Size(1061, 253);
			dgvActiveLoans.TabIndex = 2;
			// 
			// groupBox2
			// 
			groupBox2.BackColor = Color.White;
			groupBox2.Controls.Add(btnReturn);
			groupBox2.Controls.Add(label17);
			groupBox2.Controls.Add(dtpReturnDate);
			groupBox2.Controls.Add(label16);
			groupBox2.Controls.Add(cmbReturnBook);
			groupBox2.Controls.Add(label15);
			groupBox2.Controls.Add(cmbReturnMember);
			groupBox2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
			groupBox2.Location = new Point(547, 18);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(409, 321);
			groupBox2.TabIndex = 1;
			groupBox2.TabStop = false;
			groupBox2.Text = "Return a Book";
			// 
			// btnReturn
			// 
			btnReturn.BackColor = Color.FromArgb(253, 126, 20);
			btnReturn.FlatAppearance.BorderSize = 0;
			btnReturn.FlatStyle = FlatStyle.Flat;
			btnReturn.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnReturn.Location = new Point(146, 269);
			btnReturn.Name = "btnReturn";
			btnReturn.Size = new Size(151, 37);
			btnReturn.TabIndex = 6;
			btnReturn.Text = "Return Book";
			btnReturn.UseVisualStyleBackColor = false;
			btnReturn.Click += btnReturn_Click;
			// 
			// label17
			// 
			label17.AutoSize = true;
			label17.Font = new Font("Segoe UI", 9F);
			label17.Location = new Point(23, 192);
			label17.Name = "label17";
			label17.Size = new Size(88, 20);
			label17.TabIndex = 5;
			label17.Text = "Return Date";
			// 
			// dtpReturnDate
			// 
			dtpReturnDate.Font = new Font("Segoe UI", 9F);
			dtpReturnDate.Location = new Point(135, 192);
			dtpReturnDate.Name = "dtpReturnDate";
			dtpReturnDate.Size = new Size(250, 27);
			dtpReturnDate.TabIndex = 4;
			// 
			// label16
			// 
			label16.AutoSize = true;
			label16.Font = new Font("Segoe UI", 9F);
			label16.Location = new Point(84, 120);
			label16.Name = "label16";
			label16.Size = new Size(43, 20);
			label16.TabIndex = 3;
			label16.Text = "Book";
			// 
			// cmbReturnBook
			// 
			cmbReturnBook.Font = new Font("Segoe UI", 9F);
			cmbReturnBook.FormattingEnabled = true;
			cmbReturnBook.Location = new Point(170, 110);
			cmbReturnBook.Name = "cmbReturnBook";
			cmbReturnBook.Size = new Size(151, 28);
			cmbReturnBook.TabIndex = 2;
			// 
			// label15
			// 
			label15.AutoSize = true;
			label15.Font = new Font("Segoe UI", 9F);
			label15.Location = new Point(73, 41);
			label15.Name = "label15";
			label15.Size = new Size(65, 20);
			label15.TabIndex = 1;
			label15.Text = "Member";
			// 
			// cmbReturnMember
			// 
			cmbReturnMember.Font = new Font("Segoe UI", 9F);
			cmbReturnMember.FormattingEnabled = true;
			cmbReturnMember.Location = new Point(170, 36);
			cmbReturnMember.Name = "cmbReturnMember";
			cmbReturnMember.Size = new Size(151, 28);
			cmbReturnMember.TabIndex = 0;
			// 
			// groupBox1
			// 
			groupBox1.BackColor = Color.White;
			groupBox1.Controls.Add(label19);
			groupBox1.Controls.Add(cmbBorrowCategory);
			groupBox1.Controls.Add(btnBorrow);
			groupBox1.Controls.Add(label14);
			groupBox1.Controls.Add(numBorrowDays);
			groupBox1.Controls.Add(label13);
			groupBox1.Controls.Add(label12);
			groupBox1.Controls.Add(cmbBorrowBook);
			groupBox1.Controls.Add(cmbBorrowMember);
			groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
			groupBox1.Location = new Point(24, 18);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(466, 321);
			groupBox1.TabIndex = 0;
			groupBox1.TabStop = false;
			groupBox1.Text = "Borrow a Book";
			// 
			// label19
			// 
			label19.AutoSize = true;
			label19.Font = new Font("Segoe UI", 9F);
			label19.Location = new Point(74, 98);
			label19.Name = "label19";
			label19.Size = new Size(69, 20);
			label19.TabIndex = 8;
			label19.Text = "Category";
			// 
			// cmbBorrowCategory
			// 
			cmbBorrowCategory.Font = new Font("Segoe UI", 9F);
			cmbBorrowCategory.FormattingEnabled = true;
			cmbBorrowCategory.Location = new Point(188, 95);
			cmbBorrowCategory.Name = "cmbBorrowCategory";
			cmbBorrowCategory.Size = new Size(151, 28);
			cmbBorrowCategory.TabIndex = 7;
			cmbBorrowCategory.SelectedIndexChanged += cmbBorrowCategory_SelectedIndexChanged;
			// 
			// btnBorrow
			// 
			btnBorrow.BackColor = Color.FromArgb(0, 123, 255);
			btnBorrow.FlatAppearance.BorderSize = 0;
			btnBorrow.FlatStyle = FlatStyle.Flat;
			btnBorrow.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnBorrow.ForeColor = Color.White;
			btnBorrow.Location = new Point(138, 269);
			btnBorrow.Name = "btnBorrow";
			btnBorrow.Size = new Size(138, 37);
			btnBorrow.TabIndex = 6;
			btnBorrow.Text = "Borrow Book";
			btnBorrow.UseVisualStyleBackColor = false;
			btnBorrow.Click += btnBorrow_Click;
			// 
			// label14
			// 
			label14.AutoSize = true;
			label14.Font = new Font("Segoe UI", 9F);
			label14.Location = new Point(74, 206);
			label14.Name = "label14";
			label14.Size = new Size(93, 20);
			label14.TabIndex = 5;
			label14.Text = "Borrow Days";
			// 
			// numBorrowDays
			// 
			numBorrowDays.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			numBorrowDays.Location = new Point(188, 206);
			numBorrowDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
			numBorrowDays.Name = "numBorrowDays";
			numBorrowDays.Size = new Size(150, 27);
			numBorrowDays.TabIndex = 4;
			numBorrowDays.Value = new decimal(new int[] { 1, 0, 0, 0 });
			// 
			// label13
			// 
			label13.AutoSize = true;
			label13.Font = new Font("Segoe UI", 9F);
			label13.Location = new Point(74, 152);
			label13.Name = "label13";
			label13.Size = new Size(43, 20);
			label13.TabIndex = 3;
			label13.Text = "Book";
			// 
			// label12
			// 
			label12.AutoSize = true;
			label12.Font = new Font("Segoe UI", 9F);
			label12.Location = new Point(74, 41);
			label12.Name = "label12";
			label12.Size = new Size(65, 20);
			label12.TabIndex = 2;
			label12.Text = "Member";
			// 
			// cmbBorrowBook
			// 
			cmbBorrowBook.Font = new Font("Segoe UI", 9F);
			cmbBorrowBook.FormattingEnabled = true;
			cmbBorrowBook.Location = new Point(188, 149);
			cmbBorrowBook.Name = "cmbBorrowBook";
			cmbBorrowBook.Size = new Size(151, 28);
			cmbBorrowBook.TabIndex = 1;
			// 
			// cmbBorrowMember
			// 
			cmbBorrowMember.Font = new Font("Segoe UI", 9F);
			cmbBorrowMember.FormattingEnabled = true;
			cmbBorrowMember.Location = new Point(188, 41);
			cmbBorrowMember.Name = "cmbBorrowMember";
			cmbBorrowMember.Size = new Size(151, 28);
			cmbBorrowMember.TabIndex = 0;
			// 
			// tabPage4
			// 
			tabPage4.BackColor = Color.Gainsboro;
			tabPage4.Controls.Add(panel4);
			tabPage4.Controls.Add(button3);
			tabPage4.Controls.Add(dgvReports);
			tabPage4.Location = new Point(4, 5);
			tabPage4.Name = "tabPage4";
			tabPage4.Padding = new Padding(3);
			tabPage4.Size = new Size(1064, 652);
			tabPage4.TabIndex = 3;
			tabPage4.Text = "Reports";
			// 
			// panel4
			// 
			panel4.BackColor = Color.White;
			panel4.Controls.Add(label21);
			panel4.Controls.Add(label20);
			panel4.Controls.Add(cmbReportType);
			panel4.Controls.Add(btnGenerateReport);
			panel4.ForeColor = Color.FromArgb(31, 41, 55);
			panel4.Location = new Point(30, 6);
			panel4.Name = "panel4";
			panel4.Size = new Size(928, 185);
			panel4.TabIndex = 21;
			// 
			// label21
			// 
			label21.AutoSize = true;
			label21.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label21.Location = new Point(327, 95);
			label21.Name = "label21";
			label21.Size = new Size(108, 23);
			label21.TabIndex = 3;
			label21.Text = "Report Type";
			// 
			// label20
			// 
			label20.AutoSize = true;
			label20.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label20.Location = new Point(3, 11);
			label20.Name = "label20";
			label20.Size = new Size(404, 38);
			label20.TabIndex = 2;
			label20.Text = "System Reports and Analytics";
			// 
			// cmbReportType
			// 
			cmbReportType.FormattingEnabled = true;
			cmbReportType.Location = new Point(441, 95);
			cmbReportType.Name = "cmbReportType";
			cmbReportType.Size = new Size(164, 28);
			cmbReportType.TabIndex = 0;
			// 
			// btnGenerateReport
			// 
			btnGenerateReport.BackColor = Color.FromArgb(79, 70, 229);
			btnGenerateReport.Cursor = Cursors.Hand;
			btnGenerateReport.FlatAppearance.BorderSize = 0;
			btnGenerateReport.FlatStyle = FlatStyle.Flat;
			btnGenerateReport.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnGenerateReport.ForeColor = Color.White;
			btnGenerateReport.Location = new Point(736, 136);
			btnGenerateReport.Name = "btnGenerateReport";
			btnGenerateReport.Size = new Size(167, 33);
			btnGenerateReport.TabIndex = 1;
			btnGenerateReport.Text = "Generate Report";
			btnGenerateReport.UseVisualStyleBackColor = false;
			btnGenerateReport.Click += btnGenerateReport_Click;
			// 
			// button3
			// 
			button3.Location = new Point(964, 7);
			button3.Name = "button3";
			button3.Size = new Size(94, 29);
			button3.TabIndex = 20;
			button3.Text = "🏠 Home";
			button3.UseVisualStyleBackColor = true;
			button3.Click += button3_Click;
			// 
			// dgvReports
			// 
			dgvReports.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvReports.Location = new Point(3, 353);
			dgvReports.Name = "dgvReports";
			dgvReports.RowHeadersWidth = 51;
			dgvReports.Size = new Size(1058, 299);
			dgvReports.TabIndex = 2;
			dgvReports.CellContentClick += dataGridView1_CellContentClick;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1072, 661);
			Controls.Add(tabControl1);
			Name = "Form1";
			Text = "Library";
			tabControl1.ResumeLayout(false);
			tabPage5.ResumeLayout(false);
			panel1.ResumeLayout(false);
			tabPage1.ResumeLayout(false);
			tabPage1.PerformLayout();
			panel2.ResumeLayout(false);
			panel2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
			((System.ComponentModel.ISupportInitialize)numYear).EndInit();
			((System.ComponentModel.ISupportInitialize)numCopies).EndInit();
			((System.ComponentModel.ISupportInitialize)dgvBooksAdmin).EndInit();
			tabPage2.ResumeLayout(false);
			panel3.ResumeLayout(false);
			panel3.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dgvMembersAdmin).EndInit();
			tabPage3.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dgvActiveLoans).EndInit();
			groupBox2.ResumeLayout(false);
			groupBox2.PerformLayout();
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)numBorrowDays).EndInit();
			tabPage4.ResumeLayout(false);
			panel4.ResumeLayout(false);
			panel4.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dgvReports).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private TabControl tabControl1;
		private TabPage tabPage1;
		private DataGridView dgvBooksAdmin;
		private TabPage tabPage2;
		private TabPage tabPage3;
		private Label label1;
		private TextBox textTitle;
		private NumericUpDown numPrice;
		private Label Price;
		private NumericUpDown numYear;
		private Label label4;
		private ComboBox cmbAuthors;
		private Label label3;
		private NumericUpDown numCopies;
		private Label label2;
		private Label label5;
		private ComboBox cmbCategories;
		private Button btnClear;
		private Button btnDeleteBook;
		private Button btnUpdateBook;
		private Button btnAddBook;
		private TextBox txtPhone;
		private Label label7;
		private TextBox txtEmail;
		private Label label6;
		private TextBox txtName;
		private DataGridView dgvMembersAdmin;
		private Label label10;
		private DateTimePicker dtpJoinDate;
		private Label label9;
		private TextBox txtAddress;
		private Label label8;
		private Button btnClearMember;
		private Button btnDeleteMember;
		private Button btnUpdateMember;
		private Button btnAddMember;
		private Label label11;
		private ComboBox cmbMemberStatus;
		private GroupBox groupBox1;
		private Label label13;
		private Label label12;
		private ComboBox cmbBorrowBook;
		private ComboBox cmbBorrowMember;
		private Button btnBorrow;
		private Label label14;
		private NumericUpDown numBorrowDays;
		private GroupBox groupBox2;
		private Button btnReturn;
		private Label label17;
		private DateTimePicker dtpReturnDate;
		private Label label16;
		private ComboBox cmbReturnBook;
		private Label label15;
		private ComboBox cmbReturnMember;
		private Button btnRefreshLoans;
		private DataGridView dgvActiveLoans;
		private Label label18;
		private TextBox txtSearchBook;
		private TabPage tabPage4;
		private DataGridView dgvReports;
		private Button btnGenerateReport;
		private ComboBox cmbReportType;
		private Label label19;
		private ComboBox cmbBorrowCategory;
		private TabPage tabPage5;
		private Panel panel1;
		private Button btnGoToReports;
		private Button btnGoToLoans;
		private Button btnGoToMembers;
		private Button btnGoToBooks;
		private Button btnBackToHome;
		private Button button1;
		private Button button2;
		private Button button3;
		private Panel panel2;
		private Panel panel3;
		private Panel panel4;
		private Label label21;
		private Label label20;
		private Button btnPayFines;
	}
}
