namespace MecanicaSistema_PNP
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogar_Click(object sender, EventArgs e)
        {
            //verificação para ver se os campos combianam para autentificação
            if (txt_login.Text == "Jair" && txt_senha.Text == "22")
            {
                //instanciar a outra tela a ser aberta
                telainicial menu = new telainicial();

                //oucultar a tela de login
                this.Hide();

                //abrir a tela inicial, o Menu
                menu.ShowDialog();
            }
        }
    }
}
