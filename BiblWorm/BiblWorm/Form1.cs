using MyClass;
using System.Linq.Expressions;
using System.Text;
using System.Windows.Forms;
namespace BiblWorm
{
    public partial class Form1 : Form
    {

        List<Item> its = new List<Item>();
        List<Magazine> mags = new List<Magazine>();

        public Form1()
        {
            InitializeComponent();
        }

        public string Author
        {
            get { return txtAuthor.Text; }
            set { txtAuthor.Text = value; }
        }
        public string Title
        {
            get { return txtTitle.Text; }
            set { txtTitle.Text = value; }
        }
        public string PublishHouse
        {
            get { return txtPublisher.Text; }
            set { txtPublisher.Text = value; }
        }
        public int Page
        {
            get { return (int)numPages.Value; }
            set { numPages.Value = value; }
        }
        public int Year
        {
            get { return (int)numYear.Value; }
            set { numYear.Value = value; }
        }
        public int InvNumber
        {
            get { return (int)numInventory.Value; }
            set { numInventory.Value = value; }
        }
        public bool Existence
        {
            get { return chkAvailable.Checked; }
            set { chkAvailable.Checked = value; }
        }
        public bool SortInvNumber
        {
            get { return chkSort.Checked; }
            set { chkSort.Checked = value; }
        }
        public bool ReturnTime
        {
            get { return chkReturned.Checked; }
            set { chkReturned.Checked = value; }
        }
        public int PeriodUse
        {
            get { return (int)numPeriod.Value; }
            set { numPeriod.Value = value; }
        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {


            Book b = new Book(Author, Title, PublishHouse, Page, Year, InvNumber, Existence);
            if (ReturnTime)
                b.ReturnSrok();
            b.PriceBook(PeriodUse);
            its.Add(b);
            Author = Title = PublishHouse = "";
            Page = InvNumber = PeriodUse = 0;
            Year = 2026;
            Existence = ReturnTime = false;
        }        

         
        public string Volume
        {
            get { return txtMagVolume.Text; }
            set { txtMagVolume.Text = value; }
        }
        public int MagNumber
        {
            get { return (int)numMagNumber.Value; }
            set { numMagNumber.Value = value; }
        }
        public string MagTitle
        {
            get { return txtMagTitle.Text; }
            set { txtMagTitle.Text = value; }
        }        
        public int MagYear
        {
            get { return (int)numMagYear.Value; }
            set { numMagYear.Value = value; }
        }
        public long MagInvNumber
        {
            get { return (long)numMagInventory.Value; }
            set { numMagInventory.Value = value; }
        }
        
        public bool MagExistence
        {
            get { return chkMagAvaliable.Checked; }
            set { chkMagAvaliable.Checked = value; }
        }

        public bool MagIfSubs
        {
            get { return chkMagSubs.Checked; }
            set { chkMagSubs.Checked = value; }
        }

        private void btnAddMag_Click(object sender, EventArgs e)
        {
            Magazine m = new Magazine(Volume, MagNumber, MagTitle, MagYear, MagInvNumber, MagExistence);
            
            m.IfSubs = MagIfSubs;

            mags.Add(m);
            Volume = MagTitle = "";
            MagNumber = 0;
            MagInvNumber = 0;
            MagYear = 2026;
            MagExistence = MagIfSubs = false;
        }
            
        

        private void btnView_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();

            if (tabControl1.SelectedTab == tabBooks)
            {
                if (chkSort.Checked)
                {
                    its.Sort();
                }

                if (its.Count > 0)
                {
                    sb.AppendLine(" ниги");
                    foreach (Item item in its)
                    {
                        sb.AppendLine("\n" + item.ToString());
                    }
                }
            }
            else if (tabControl1.SelectedTab == tabMagazines)
            {
                if (chkSort.Checked)
                {
                    mags.Sort();
                }

                if (mags.Count > 0)
                {
                    sb.AppendLine("∆урналы");
                    foreach (Magazine mag in mags)
                    {
                        sb.AppendLine("\n" + mag.ToString());
                    }
                }
            }

                rtbList.Text = sb.ToString();
        }
    }
}
