namespace HolaMundo
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            Color[] colores = { Colors.Red, Colors.Blue, Colors.Green, Colors.Yellow, Colors.Orange, Colors.Purple };
            CounterBtn.BackgroundColor = colores[count % colores.Length];

            if (count == 1)
                CounterBtn.Text = "1 pulsación";
            else
                CounterBtn.Text = $"{count} pulsaciones";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }
}
