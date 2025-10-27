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
        
        private void DrawButton_Click(object sender, RoutedEventArgs e)
        {
            inkCanvas.EditingMode = InkCanvasEditingMode.Ink;
            inkCanvas.Cursor = Cursors.Pen;
        }

        private void EraseButton_Click(object sender, RoutedEventArgs e)
        {
            inkCanvas.EditingMode = InkCanvasEditingMode.EraseByPoint;
            inkCanvas.Cursor = Cursors.Hand;
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            inkCanvas.Strokes.Clear();            
        }

        private void inkCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            Point mousePostion = e.GetPosition(inkCanvas);
            StatusPosition.Text = $"Position: {(int)mousePostion.X}, {(int)mousePostion.Y}";
        }
        private void SliderColor_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            Color color = Color.FromRgb((byte)SliderRed.Value, (byte)SliderGreen.Value, (byte)SliderBlue.Value);
            RectCurrentColor.Fill = new SolidColorBrush(color);
            inkCanvas.DefaultDrawingAttributes.Color = color;
        }

        private void SliderThickness_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (inkCanvas == null)
                return;
            inkCanvas.DefaultDrawingAttributes.Width = e.NewValue;
            inkCanvas.DefaultDrawingAttributes.Height = e.NewValue;
            ThicknessTextBlock.Text = $"Ширина: {(int)e.NewValue}";
        }
    }
}