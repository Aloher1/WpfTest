using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void ChangeColor_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender == null) return;
            if (MainInkCanvas.EditingMode != InkCanvasEditingMode.Ink) 
                MainInkCanvas.EditingMode = InkCanvasEditingMode.Ink;

            switch ((sender as Border).Name)
            {
                case "Red":
                    MainInkCanvas.DefaultDrawingAttributes.Color = Colors.Red;
                    break;
                case "Green":
                    MainInkCanvas.DefaultDrawingAttributes.Color = Colors.Green;
                    break;
                case "Blue":
                    MainInkCanvas.DefaultDrawingAttributes.Color = Colors.Blue;
                    break;
                case "Black":
                    MainInkCanvas.DefaultDrawingAttributes.Color = Colors.Black;
                    break;
            }
        }
        private void DrawButton_Click(object sender, RoutedEventArgs e)
        {
            MainInkCanvas.EditingMode = InkCanvasEditingMode.Ink;
        }

        private void EraseButton_Click(object sender, RoutedEventArgs e)
        {
            MainInkCanvas.EditingMode = InkCanvasEditingMode.EraseByPoint;
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            MainInkCanvas.Strokes.Clear();
        }
    }
}