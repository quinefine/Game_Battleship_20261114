using System;
using System.Collections.Generic;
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

namespace Game_Battleship
{
    /// <summary>
    /// Interaction logic for ScoreboardWindow.xaml
    /// </summary>
    public partial class ScoreboardWindow : Window
    {
        public ScoreboardWindow()
        {
            InitializeComponent();
        }

        //TODO Add "Delete" and "Stats" buttons.
        //Delete will remove a player from the scoreboard.
        //Stats will give a more comprehensive look into the player's stats

        private void btnCloseScoreboard_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
