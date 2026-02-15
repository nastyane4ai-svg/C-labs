namespace BiblWorm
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
            tabBooks = new TabPage();
            btnAdd = new Button();
            chkReturned = new CheckBox();
            chkAvailable = new CheckBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            numPeriod = new NumericUpDown();
            numInventory = new NumericUpDown();
            numYear = new NumericUpDown();
            numPages = new NumericUpDown();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtPublisher = new TextBox();
            txtTitle = new TextBox();
            txtAuthor = new TextBox();
            tabMagazines = new TabPage();
            btnAddMag = new Button();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            t = new Label();
            chkMagSubs = new CheckBox();
            chkMagAvaliable = new CheckBox();
            numMagNumber = new NumericUpDown();
            numMagInventory = new NumericUpDown();
            numMagYear = new NumericUpDown();
            txtMagTitle = new TextBox();
            txtMagVolume = new TextBox();
            chkSort = new CheckBox();
            btnView = new Button();
            rtbList = new RichTextBox();
            tabControl1.SuspendLayout();
            tabBooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPeriod).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numInventory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPages).BeginInit();
            tabMagazines.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMagNumber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMagInventory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMagYear).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabBooks);
            tabControl1.Controls.Add(tabMagazines);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(251, 412);
            tabControl1.TabIndex = 0;
            // 
            // tabBooks
            // 
            tabBooks.Controls.Add(btnAdd);
            tabBooks.Controls.Add(chkReturned);
            tabBooks.Controls.Add(chkAvailable);
            tabBooks.Controls.Add(label7);
            tabBooks.Controls.Add(label6);
            tabBooks.Controls.Add(label5);
            tabBooks.Controls.Add(label4);
            tabBooks.Controls.Add(numPeriod);
            tabBooks.Controls.Add(numInventory);
            tabBooks.Controls.Add(numYear);
            tabBooks.Controls.Add(numPages);
            tabBooks.Controls.Add(label3);
            tabBooks.Controls.Add(label2);
            tabBooks.Controls.Add(label1);
            tabBooks.Controls.Add(txtPublisher);
            tabBooks.Controls.Add(txtTitle);
            tabBooks.Controls.Add(txtAuthor);
            tabBooks.Location = new Point(4, 24);
            tabBooks.Name = "tabBooks";
            tabBooks.Padding = new Padding(3);
            tabBooks.Size = new Size(243, 384);
            tabBooks.TabIndex = 0;
            tabBooks.Text = "Книги";
            tabBooks.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(14, 316);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(190, 44);
            btnAdd.TabIndex = 16;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // chkReturned
            // 
            chkReturned.AutoSize = true;
            chkReturned.Location = new Point(99, 265);
            chkReturned.Name = "chkReturned";
            chkReturned.Size = new Size(138, 19);
            chkReturned.TabIndex = 15;
            chkReturned.Text = "Возвращена в срок";
            chkReturned.UseVisualStyleBackColor = true;
            // 
            // chkAvailable
            // 
            chkAvailable.AutoSize = true;
            chkAvailable.Location = new Point(9, 265);
            chkAvailable.Name = "chkAvailable";
            chkAvailable.Size = new Size(78, 19);
            chkAvailable.TabIndex = 14;
            chkAvailable.Text = "Наличие";
            chkAvailable.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(9, 203);
            label7.Name = "label7";
            label7.Size = new Size(114, 15);
            label7.TabIndex = 13;
            label7.Text = "Срок пользования";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(8, 174);
            label6.Name = "label6";
            label6.Size = new Size(87, 15);
            label6.TabIndex = 12;
            label6.Text = "Инвентарный";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(9, 145);
            label5.Name = "label5";
            label5.Size = new Size(78, 15);
            label5.TabIndex = 11;
            label5.Text = "Год издания";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(8, 116);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 10;
            label4.Text = "Страниц";
            // 
            // numPeriod
            // 
            numPeriod.Location = new Point(129, 195);
            numPeriod.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            numPeriod.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPeriod.Name = "numPeriod";
            numPeriod.Size = new Size(108, 23);
            numPeriod.TabIndex = 9;
            numPeriod.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numInventory
            // 
            numInventory.Location = new Point(100, 166);
            numInventory.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numInventory.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numInventory.Name = "numInventory";
            numInventory.Size = new Size(137, 23);
            numInventory.TabIndex = 8;
            numInventory.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numYear
            // 
            numYear.Location = new Point(100, 137);
            numYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numYear.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numYear.Name = "numYear";
            numYear.Size = new Size(137, 23);
            numYear.TabIndex = 7;
            numYear.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // numPages
            // 
            numPages.Location = new Point(100, 108);
            numPages.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            numPages.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPages.Name = "numPages";
            numPages.Size = new Size(137, 23);
            numPages.TabIndex = 6;
            numPages.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 72);
            label3.Name = "label3";
            label3.Size = new Size(86, 15);
            label3.TabIndex = 5;
            label3.Text = "Издательство";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 43);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 4;
            label2.Text = "Название";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 14);
            label1.Name = "label1";
            label1.Size = new Size(41, 15);
            label1.TabIndex = 3;
            label1.Text = "Автор";
            // 
            // txtPublisher
            // 
            txtPublisher.Location = new Point(100, 64);
            txtPublisher.Name = "txtPublisher";
            txtPublisher.Size = new Size(137, 23);
            txtPublisher.TabIndex = 2;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(100, 35);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(137, 23);
            txtTitle.TabIndex = 1;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(100, 6);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(137, 23);
            txtAuthor.TabIndex = 0;
            // 
            // tabMagazines
            // 
            tabMagazines.Controls.Add(btnAddMag);
            tabMagazines.Controls.Add(label12);
            tabMagazines.Controls.Add(label11);
            tabMagazines.Controls.Add(label10);
            tabMagazines.Controls.Add(label9);
            tabMagazines.Controls.Add(t);
            tabMagazines.Controls.Add(chkMagSubs);
            tabMagazines.Controls.Add(chkMagAvaliable);
            tabMagazines.Controls.Add(numMagNumber);
            tabMagazines.Controls.Add(numMagInventory);
            tabMagazines.Controls.Add(numMagYear);
            tabMagazines.Controls.Add(txtMagTitle);
            tabMagazines.Controls.Add(txtMagVolume);
            tabMagazines.Location = new Point(4, 24);
            tabMagazines.Name = "tabMagazines";
            tabMagazines.Padding = new Padding(3);
            tabMagazines.Size = new Size(243, 384);
            tabMagazines.TabIndex = 1;
            tabMagazines.Text = "Журналы";
            tabMagazines.UseVisualStyleBackColor = true;
            // 
            // btnAddMag
            // 
            btnAddMag.Location = new Point(20, 312);
            btnAddMag.Name = "btnAddMag";
            btnAddMag.Size = new Size(185, 48);
            btnAddMag.TabIndex = 14;
            btnAddMag.Text = "Добавить";
            btnAddMag.UseVisualStyleBackColor = true;
            btnAddMag.Click += btnAddMag_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(6, 71);
            label12.Name = "label12";
            label12.Size = new Size(98, 15);
            label12.TabIndex = 12;
            label12.Text = "Номер выпуска";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(6, 176);
            label11.Name = "label11";
            label11.Size = new Size(127, 15);
            label11.TabIndex = 11;
            label11.Text = "Инвентарный номер";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 145);
            label10.Name = "label10";
            label10.Size = new Size(78, 15);
            label10.TabIndex = 10;
            label10.Text = "Год выпуска";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 109);
            label9.Name = "label9";
            label9.Size = new Size(115, 15);
            label9.TabIndex = 9;
            label9.Text = "Название журнала";
            // 
            // t
            // 
            t.AutoSize = true;
            t.Location = new Point(8, 33);
            t.Name = "t";
            t.Size = new Size(29, 15);
            t.TabIndex = 8;
            t.Text = "Том";
            // 
            // chkMagSubs
            // 
            chkMagSubs.AutoSize = true;
            chkMagSubs.Location = new Point(8, 269);
            chkMagSubs.Name = "chkMagSubs";
            chkMagSubs.Size = new Size(152, 19);
            chkMagSubs.TabIndex = 7;
            chkMagSubs.Text = "Подписка оформлена";
            chkMagSubs.UseVisualStyleBackColor = true;
            // 
            // chkMagAvaliable
            // 
            chkMagAvaliable.AutoSize = true;
            chkMagAvaliable.Location = new Point(8, 234);
            chkMagAvaliable.Name = "chkMagAvaliable";
            chkMagAvaliable.Size = new Size(88, 19);
            chkMagAvaliable.TabIndex = 6;
            chkMagAvaliable.Text = "В наличии";
            chkMagAvaliable.UseVisualStyleBackColor = true;
            // 
            // numMagNumber
            // 
            numMagNumber.Location = new Point(145, 63);
            numMagNumber.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numMagNumber.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMagNumber.Name = "numMagNumber";
            numMagNumber.Size = new Size(92, 23);
            numMagNumber.TabIndex = 4;
            numMagNumber.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numMagInventory
            // 
            numMagInventory.Location = new Point(148, 168);
            numMagInventory.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numMagInventory.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMagInventory.Name = "numMagInventory";
            numMagInventory.Size = new Size(92, 23);
            numMagInventory.TabIndex = 3;
            numMagInventory.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numMagYear
            // 
            numMagYear.Location = new Point(145, 137);
            numMagYear.Maximum = new decimal(new int[] { 3100, 0, 0, 0 });
            numMagYear.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numMagYear.Name = "numMagYear";
            numMagYear.Size = new Size(92, 23);
            numMagYear.TabIndex = 2;
            numMagYear.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // txtMagTitle
            // 
            txtMagTitle.Location = new Point(127, 101);
            txtMagTitle.Name = "txtMagTitle";
            txtMagTitle.Size = new Size(110, 23);
            txtMagTitle.TabIndex = 1;
            // 
            // txtMagVolume
            // 
            txtMagVolume.Location = new Point(104, 25);
            txtMagVolume.Name = "txtMagVolume";
            txtMagVolume.Size = new Size(133, 23);
            txtMagVolume.TabIndex = 0;
            // 
            // chkSort
            // 
            chkSort.AutoSize = true;
            chkSort.Location = new Point(450, 365);
            chkSort.Name = "chkSort";
            chkSort.Size = new Size(202, 19);
            chkSort.TabIndex = 1;
            chkSort.Text = "Сортировать по инвентарному";
            chkSort.UseVisualStyleBackColor = true;
            // 
            // btnView
            // 
            btnView.Location = new Point(283, 360);
            btnView.Name = "btnView";
            btnView.Size = new Size(111, 23);
            btnView.TabIndex = 2;
            btnView.Text = "Просмотреть";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // rtbList
            // 
            rtbList.Location = new Point(253, 24);
            rtbList.Name = "rtbList";
            rtbList.Size = new Size(389, 326);
            rtbList.TabIndex = 3;
            rtbList.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(654, 411);
            Controls.Add(rtbList);
            Controls.Add(btnView);
            Controls.Add(chkSort);
            Controls.Add(tabControl1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Библиотека";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabBooks.ResumeLayout(false);
            tabBooks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)numInventory).EndInit();
            ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPages).EndInit();
            tabMagazines.ResumeLayout(false);
            tabMagazines.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMagNumber).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMagInventory).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMagYear).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabBooks;
        private TabPage tabMagazines;
        private NumericUpDown numInventory;
        private NumericUpDown numYear;
        private NumericUpDown numPages;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtPublisher;
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private NumericUpDown numPeriod;
        private CheckBox chkReturned;
        private CheckBox chkAvailable;
        private CheckBox chkSort;
        private Button btnAdd;
        private Button btnView;
        private RichTextBox rtbList;
        private Label t;
        private CheckBox chkMagSubs;
        private CheckBox chkMagAvaliable;
        private NumericUpDown numMagNumber;
        private NumericUpDown numMagInventory;
        private NumericUpDown numMagYear;
        private TextBox txtMagTitle;
        private TextBox txtMagVolume;
        private Button btnAddMag;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
    }
}
