namespace TdeDistancia2Pontos
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            double ax = Convert.ToDouble(entryX1.Text);
            double ay = Convert.ToDouble(entryX2.Text);
            double bx = Convert.ToDouble(entryY1.Text);
            double by = Convert.ToDouble(entryY2.Text);

            labelResultado.Text = "Resultado: " + Convert.ToString(Math.Sqrt(Math.Pow(bx - ax, 2) + Math.Pow(by - ay, 2)));
        }
    }
}
