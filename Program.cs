using System;
using System.Windows.Forms;
using YDS_Haritasi.Data;
using YDS_Haritasi.Forms;

namespace YDS_Haritasi;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        try
        {
            DatabaseHelper.VeritabaniOlustur();
            Application.Run(new LoginForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.ToString(), "Hata Detayı");
        }
    }
}
