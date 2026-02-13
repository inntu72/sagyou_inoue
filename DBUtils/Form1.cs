namespace DBUtils
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.kanshI_masterTableAdapter1.Fill(this.dataSet11.KANSHI_MASTER);


            //this.dataGridView1.DataSource = DataSet1.;

        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }
    }
}
