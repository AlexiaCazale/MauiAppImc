namespace AppIMC
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                double peso = Convert.ToDouble(txt_peso.Text);
                double altura = Convert.ToDouble(txt_altura.Text);
                double imc = peso / (altura * altura);
                string res = $"Sei IMC é {imc:F2}";
                DisplayAlert("Resultado: ", res, "OK");
            }
            catch(Exception ex)
            {
                DisplayAlert("OPS!: ", ex.Message, "OK");
            }

        }
    }

}
