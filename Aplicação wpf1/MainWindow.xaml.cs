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

namespace Aplicação_wpf1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int tentativas = 0;
        public MainWindow()
        {
            InitializeComponent();

        }

        private void Email_TextChanged(object sender, TextChangedEventArgs e)
        {


        }

        private void Txtb_Senha_TextChanged(object sender, TextChangedEventArgs e)
        {

        }


        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var senha = "12345";
            bool camposPreenchidos = !string.IsNullOrEmpty(TxtB_Email.Text) && !string.IsNullOrEmpty(Txtb_Senha.Text);
            if (camposPreenchidos)
            {

            }
            else
            {
                MessageBox.Show("Por favor, preencha todos os campos.");
            }

            if (TxtB_Email.Text.Contains("@gmail.com"))
            {

            }
            else
            {
                MessageBox.Show("Email inválido");
            }


            if (tentativas == 3)
            {
                MessageBox.Show("Número máximo de tentativas atingido.");
                return;
            }

            if (Txtb_Senha.Text != senha)
            {
                MessageBox.Show($"Senha inválida.");
                tentativas++;
                return;
            }

            MessageBox.Show("Login realizado com sucesso!");
            tentativas = 0;

            Window1 login = new Window1();
            login.Show();
            //Não da para usar esse (this.close), porque se a tela principal fechar a aplicaçao inteira nao roda.
            //this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Cadastro cadastro = new Cadastro();
            cadastro.Show();
        }
    }
}   