namespace BookNest.Forms;

//Класс формы "О приложении"
public partial class AboutForm : Form
{
    public AboutForm()
    {
        InitializeComponent();
        StartPosition = FormStartPosition.CenterScreen;
    }
    
    //Настройки формы при загрузке
    private void AboutForm_Load(object sender, EventArgs e)
    {
        this.BackColor = Color.PeachPuff;
        buttonClose.BackColor = Color.DarkSeaGreen;
    }

    //Обработчик нажатия кнопки "Закрыть"
    private void buttonClose_Click(object sender, EventArgs e)
    {
        Close();
    }
}