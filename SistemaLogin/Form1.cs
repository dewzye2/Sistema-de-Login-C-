namespace SistemaLogin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FormLogin f = new FormLogin();
            //f.ShowDialog();

            while (CadastroUsuarios.UsuarioLogado == null)
            {
                Visible = false;
                f.ShowDialog();

                if (FormLogin.Cancelar)
                {
                    Application.Exit();
                    return;
                } 
            }

            MessageBox.Show("Usuário logado com sucesso!");
            label_BoasVindas.Text = "Bem vindo, \n" + CadastroUsuarios.UsuarioLogado.Nome + ".";
            Visible = true;
        }
    }
}