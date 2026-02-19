using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Aplicação_wpf1
{
    /// <summary>
    /// Lógica interna para Cadastro.xaml
    /// </summary>
    public partial class Cadastro : Window
    {
        //Isso serve para criar uma lista de usuários que atualiza automaticamente na tela.
        private ObservableCollection<Usuario> listaUsuarios =
            new ObservableCollection<Usuario>();
        public Cadastro()
        {
            InitializeComponent();
            //Isso liga a lista de usuários ao DataGrid e atualiza os dados na tela automaticamente.
            gridUsuarios.ItemsSource = listaUsuarios;
        }

        private void BtnCadastrar_Click(object sender, RoutedEventArgs e)
        {
            //Validação senha
            if (txtSenha.Text != txtRepetirSenha.Text)
            {
                MessageBox.Show("As senhas não coincidem!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            //Validação de email @gmail.com
            if (!txtEmail.Text.ToLower().EndsWith("@gmail.com"))
            {
                MessageBox.Show("O email deve terminar com @gmail.com");
                return;
            }

            Usuario novoUsuario = new Usuario
            {
                Nome = txtNome.Text,
                Email = txtEmail.Text
            };

            listaUsuarios.Add(novoUsuario);

            MessageBox.Show("Usuário cadastrado com sucesso!");

            LimparCampos();
        }

        private void LimparCampos()
        {
            //isso serve para limpar as textboxes após o cadastro de um usuário
            txtNome.Clear();
            txtEmail.Clear();
            txtSenha.Clear();
            txtRepetirSenha.Clear();
        }
    }
}
