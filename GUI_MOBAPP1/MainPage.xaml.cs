
using System.Diagnostics;

namespace GUI_MOBAPP1
{
    public partial class MainPage : ContentPage
    {
     

        public MainPage()
        {
            InitializeComponent();
        }

        private void sldr_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            var red = sldred.Value;
            var green = sldGreen.Value;
            var blue = sldBlue.Value;

            Color color = Color.FromRgb(red, green, blue);

            Debug.WriteLine(color);
            //call the method pass in the color
            SetColor(color);
        }


        // a method that takes in a color
        private void SetColor(Color color)
        {
            var r = color.Red;
            var g = color.Green;
            var b = color.Blue;
            Console.WriteLine(color);
            // change bg,btn-color,lblhexCode
            randomColorBtn.BackgroundColor = color;
            container.BackgroundColor = color;
            lblHex.Text = color.ToHex();
            rstclr.BackgroundColor = color;


            // calculate brightness
            double brightness = (0.299 * r + 0.587 * g + 0.114 * b);

            bool isDark = brightness < 0.5;
            var dynamicColor = Colors.Black;

            if (isDark)
            {
                dynamicColor = Colors.White;
            }


            lblHex.TextColor = dynamicColor;
            lblHexDynamic.TextColor = dynamicColor;
            randomColorBtn.TextColor = dynamicColor;
            sldred.Value = color.Red;
            sldGreen.Value = color.Green;
            sldBlue.Value = color.Blue;


        }

        private void randomColorBtn_Clicked(object sender, EventArgs e)
        {
            //maxValue 255
            var random = new Random();
            var max = 256;
            var r = random.Next(0,max);
            var g = random.Next(0,max);
            var b = random.Next(0,max);

            var color = Color.FromRgb(r,g,b);

            SetColor(color);

            
            sldred.Value = color.Red;
            sldGreen.Value = color.Green;
            sldBlue.Value = color.Blue;
        }

        private void ConvertHex(object sender, EventArgs e)
        {
           
        }

        private void hexInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            // check kung empty
            string hexColor = hexInput.Text?.Trim();

            if (string.IsNullOrWhiteSpace(hexColor))
            {
                lblHex.Text = "ENTER A CODE";
                return;
            }

            // remove # we will add it manually
            hexColor = hexColor.TrimStart('#');


            Color color;

            try
            {
                color = Color.FromHex("#" + hexColor);
            }
            catch
            {
                lblHex.Text = "Invalid hexCode";
                return;
            }

            lblHex.Text = "Hexcode: #" + hexColor;
            /*
            sldred.Value = color.Red;
            sldGreen.Value = color.Green;
            sldBlue.Value = color.Blue;
            */

            SetColor(color);




            





        }
    }
}
