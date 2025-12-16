namespace PROJECT
{
    public partial class Form1 : Form
    {
        form1Class1 fc1 = new form1Class1();
        public Form1()
        {
            InitializeComponent();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            
            fc1.signupbutt();
            this.Hide();
            //Form3 form3 = new Form3();
            //form3.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            fc1.signinbutt();
            this.Hide();
            //Form2 form2 = new Form2();
            //form2.Show();
        }
    }
}
