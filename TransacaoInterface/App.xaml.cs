using System.Configuration;
using System.Data;
using System.Windows;
using TransacaoInterface.Data;

namespace TransacaoInterface
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        protected override void OnStartup(StartupEventArgs e)
        {

            base.OnStartup(e);
            using (var db = new Data.AppDbContext())
            {
                db.Database.EnsureCreated();
            }

        }

    }

}
