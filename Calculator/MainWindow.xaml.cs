using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Calculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string LeftBlock = "";
        public string SignBlock = "";
        public string RightBlock = "";

        int IntLeft = 0;
        int IntRight = 0;

        decimal TotalBlock = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        // 各オブジェクト？ButtonやTextBlockなどのname(id)は大文字開始じゃないといけなさそう

        // プロパティウィンドウの雷マーク押したらイベントが設定できる画面になり、ダブルクリックで生成しました。

        private void Number_Click(object sender, RoutedEventArgs e)
        {
            if (SignBlock == "")
            {
                //Display.Text = (string)Number_Two.Content;
                //Console.WriteLine(sender);
                Debug.WriteLine(sender);
                //Display.Text = (string)sender.ToString;
                if (sender is not Button button)
                {
                    return;
                }

                var text = button.Content;

                LeftBlock += text;
                LeftDisplay.Text = (string)LeftBlock;
                //Debug.WriteLine(Left);

            }
            else
            {
                Debug.WriteLine(sender);
                if (sender is not Button button)
                {
                    return;
                }

                var text = button.Content;

                RightBlock += text;
                RightDisplay.Text = (string)RightBlock;
            }

        }

        /// <summary>
        /// 符号の関数
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Sign_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button)
            {
                return;
            }

            var text = button.Content;

            if (LeftBlock != "")
            {
                Sign.Text = (string)text;

                //switch (text)
                //{
                //    case ("+"):
                //        SignBlock = (string)"+";
                //        break;
                //    case ("-"):
                //        SignBlock = (string)"-";
                //        break;
                //    case ("÷"):
                //        SignBlock = (string)"/";
                //        break;
                //    case ("×"):
                //        SignBlock = (string)"*";
                //        break;
                //}
                SignBlock = (string)text;

            }
                Debug.WriteLine("plus確認");
        }


        private void Equal_Click(object sender, RoutedEventArgs e)
        {
            if (LeftBlock != "" && SignBlock != "" && RightBlock != "")
            {
                int.TryParse(LeftBlock, out IntLeft);
                int.TryParse(RightBlock, out IntRight);

                Debug.WriteLine(LeftBlock);
                Debug.WriteLine(RightBlock);
                Debug.WriteLine(SignBlock);

                Debug.WriteLine(IntLeft);
                Debug.WriteLine(IntRight);

                switch (SignBlock)
                {
                    case ("+"):
                        TotalBlock = IntLeft + IntRight;
                        Total.Text = TotalBlock.ToString();
                        break;
                    case ("-"):
                        TotalBlock = IntLeft - IntRight;
                        Total.Text = TotalBlock.ToString();
                        break;
                    case ("÷"):
                        TotalBlock = (decimal)IntLeft / (decimal)IntRight;
                        Debug.WriteLine("ここわからん" + TotalBlock);
                        //Total.Text = TotalBlock.ToString();
                        Total.Text = TotalBlock.ToString();
                        break;
                    case ("×"):
                        TotalBlock = IntLeft * IntRight;
                        Total.Text = TotalBlock.ToString();
                        break;
                }
            }
        }


        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine("dev確認");
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            if (LeftBlock != "" && SignBlock == "")
            {
                Debug.WriteLine("発火check");
                LeftBlock = "";
                LeftDisplay.Text = (string)"";
            } 
            else if (LeftBlock != "" && SignBlock != "" && RightBlock != ""){
                RightBlock = "";
                RightDisplay.Text = (string)"";
            }
        }

        private void AllClear_Click(object sender, RoutedEventArgs e)
        {
            LeftBlock = "";
            LeftDisplay.Text = (string)"";
            RightBlock = "";
            RightDisplay.Text = (string)"";

            SignBlock = "";
            Sign.Text = (string)"";

            TotalBlock = 0;
            Total.Text = (string)"";
        }
    }
}