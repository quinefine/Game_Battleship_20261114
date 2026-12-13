using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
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
    /// Interaction logic for BoardGame.xaml
    /// </summary>
    public partial class BoardGame : Window
    {
        public BoardGame(Player playerOne, Player playerTwo)
        {
            InitializeComponent();
            game.PlayerOne = playerOne;
            game.PlayerTwo = playerTwo;

            game.PlayerOne.CurrentShip = game.PlayerOne.Ships[0];
            game.PlayerTwo.CurrentShip = game.PlayerTwo.Ships[0];

        }
        // Creates a new game object

        Game game = new Game("Player 1 placing");

        // Creates the counter to allow players to place the ships in a fixed linear order

        public int CurrentShip = 0;

        // Creates the labels that hold the win counts

        private Label playerOneWinCountLabel;
        private Label playerTwoWinCountLabel;

        private Button actionButton;
        private Button rotateButton;

        private void BoardGameWindow_Loaded(object sender, RoutedEventArgs e)
        {

            // set up rows and columns

            createGrid();

            // Creates the labels above the boards that will manage the scoring

            createWinCountLabels();

            updateWinLabels();

            // Creates the 4 boards required to play battleship

            CreateBoard("playerOneOcean", "Player 1 Ocean", 3, 1, game.PlayerOne.OceanBoard);
            CreateBoard("playerTwoOcean", "Player 2 Ocean", 3, 13, game.PlayerTwo.OceanBoard);

            CreateBoard("playerOneTarget", "Player 1 Target", 19, 1, game.PlayerOne.TargetBoard);
            CreateBoard("playerTwoTarget", "Player 2 Target", 19, 13, game.PlayerTwo.TargetBoard);

            changePlayerTwoVisibility();

            // Make concede button, set text, location and tie click event to method

            createActionButton();
            createConcedeButton();

            // Creates the buttons that allows the players to select their ships

            CreatePlaceShipButtons(14, 3, game.PlayerOne);
            CreatePlaceShipButtons(14, 15, game.PlayerTwo);
            changePlaceShipButtonsVisibility();

            // Creates the button that allows the players to rotate their ships

            CreateRotateShipButton();

            checkPlayerOne();
        }

        private async void checkPlayerOne()
        {
            // Places PLAYER ONE ships first in order from largest to smallest randomly
            if (game.PlayerOne is CPUPlayer)
            {
                game.PlayerOne.PlaceShip();
                await Task.Delay(TimeSpan.FromSeconds(.1)); // removing this delay makes the RNG for boat placement for 2 CPU games the same
                btnAction_Click(actionButton, new RoutedEventArgs());
            }
        }

        private void checkPlayerTwo()
        {
            // Places PLAYER TWO ships first in order from largest to smallest randomly
            if (game.PlayerTwo is CPUPlayer)
            {
                game.PlayerTwo.PlaceShip();
                btnAction_Click(actionButton, new RoutedEventArgs());
                actionButton.IsEnabled = true;
            }
        }

        #region create board

        private void createGrid()
        {
            for (int i = 0; i < 30; i++)
            {
                MyGrid.RowDefinitions.Add(new RowDefinition());
            }

            for (int i = 0; i < 24; i++)
            {
                MyGrid.ColumnDefinitions.Add(new ColumnDefinition());
            }
        }

        private void createWinCountLabels()
        {
            playerOneWinCountLabel = new Label();
            playerTwoWinCountLabel = new Label();

            playerOneWinCountLabel.HorizontalAlignment = HorizontalAlignment.Center;
            playerTwoWinCountLabel.HorizontalAlignment = HorizontalAlignment.Center;

            Grid.SetRow(playerOneWinCountLabel, 0);
            Grid.SetColumn(playerOneWinCountLabel, 0);
            Grid.SetColumnSpan(playerOneWinCountLabel, 10);

            Grid.SetRow(playerTwoWinCountLabel, 0);
            Grid.SetColumn(playerTwoWinCountLabel, 11);
            Grid.SetColumnSpan(playerTwoWinCountLabel, 10);

            MyGrid.Children.Add(playerOneWinCountLabel);
            MyGrid.Children.Add(playerTwoWinCountLabel);
        }

        private void createConcedeButton()
        {
            Button concede = new Button();
            concede.Content = "Concede";

            Grid.SetRow(concede, 28);
            Grid.SetColumn(concede, 10);
            Grid.SetColumnSpan(concede, 3);

            concede.HorizontalAlignment = HorizontalAlignment.Center;
            MyGrid.Children.Add(concede);
            concede.Click += btnConcede_Click;
        }

        private void createActionButton()
        {
            Button action = new Button();
            action.Content = "done placing ships";

            Grid.SetRow(action, 14);
            Grid.SetColumn(action, 10);
            Grid.SetColumnSpan(action, 4);

            action.HorizontalAlignment = HorizontalAlignment.Center;
            MyGrid.Children.Add(action);
            action.IsEnabled = false;
            action.Click += btnAction_Click;
            actionButton = action;
        }

        public void CreateBoard(string boardName, string boardTitle, int rowStart, int colStart, Board currentBoard)
        {

            // Creates appropriate label above each board

            Label title = new Label();

            title.Content = boardTitle;
            title.HorizontalContentAlignment = HorizontalAlignment.Center;

            //when rowStart is passed as a 0, it doesn't show the labels, when rowStart is passed as 1 then subtracted by 1, they show up

            Grid.SetRow(title, rowStart - 2);
            Grid.SetColumn(title, colStart);
            Grid.SetColumnSpan(title, 10);

            MyGrid.Children.Add(title);

            currentBoard.setTitle(title);

            // Generates the row letter coordinates (A-J)

            for (int r = 0; r < 10; r++)
            {
                Label rowLetter = new Label();

                rowLetter.Content = new Tile().numberToAlphabet(r + 1);

                rowLetter.HorizontalContentAlignment = HorizontalAlignment.Center;
                rowLetter.VerticalAlignment = VerticalAlignment.Center;

                Grid.SetRow(rowLetter, rowStart + r);
                Grid.SetColumn(rowLetter, colStart - 1);

                MyGrid.Children.Add(rowLetter);

                currentBoard.addLabel(rowLetter, false, r);

            }

            // Generates the column number coordinates (1-10)

            for (int c = 0; c < 10; c++)
            {
                Label colNumber = new Label();

                colNumber.Content = (c + 1).ToString();

                colNumber.HorizontalContentAlignment = HorizontalAlignment.Center;
                colNumber.VerticalAlignment = VerticalAlignment.Center;

                Grid.SetRow(colNumber, rowStart - 1);
                Grid.SetColumn(colNumber, colStart + c);

                MyGrid.Children.Add(colNumber);

                currentBoard.addLabel(colNumber, true, c);
            }

            // Generates a board for the user/users playing

            for (int r = 0; r < 10; r++)
            {
                for (int c = 0; c < 10; c++)
                {

                    Tile tile = new Tile();

                    // Positions the tile within the grid starting in the top left corner

                    Grid.SetRow(tile, rowStart + r);
                    Grid.SetColumn(tile, colStart + c);

                    // Stores the ship coordinates

                    tile.YLocation = tile.numberToAlphabet(r + 1);
                    tile.XLocation = (c + 1).ToString();
                    tile.Location = boardName;
                    tile.Background = Brushes.Aqua;

                    //put tile into array (to get it in the future)

                    currentBoard.addTile(tile);

                    // Names the tile
                    tile.Click += tile_Click;
                    tile.MouseEnter += tile_Mouse_Enter;
                    tile.MouseLeave += tile_Mouse_Leave;

                    MyGrid.Children.Add(tile);

                }
            }
        }

        public void CreatePlaceShipButtons(int rowStart, int colStartLeft, Player player)
        {

            for (int i = 0; i < 5; i++)
            {

                Button button = new Button();

                int buttonRow = rowStart;
                int positionInRow = colStartLeft + (i * 2);

                if (i >= 3)
                {
                    buttonRow = rowStart + 1;
                    positionInRow = colStartLeft + 1 + (i - 3) * 2;
                }

                // Positions the tile within the grid 

                Grid.SetRow(button, buttonRow);
                Grid.SetColumn(button, positionInRow);
                Grid.SetColumnSpan(button, 2);

                button.Margin = new Thickness(4);

                switch (i)
                {
                    case 0: button.Click += setDestroyer_Click; button.Content = "Destroyer (2)"; break;
                    case 1: button.Click += setSubmarine_Click; button.Content = "Submarine (3)"; break;
                    case 2: button.Click += setCruiser_Click; button.Content = "Cruiser (3)"; break;
                    case 3: button.Click += setBattleShip_Click; button.Content = "Battleship (4)"; Grid.SetRow(button, rowStart + 1); Grid.SetColumn(button, colStartLeft + i * 2 - 6); break;
                    case 4: button.Click += setCarrier_Click; button.Content = "Carrier (5)"; Grid.SetRow(button, rowStart + 1); Grid.SetColumn(button, colStartLeft + i * 2 - 6); break;
                }

                button.Visibility = Visibility.Collapsed;

                MyGrid.Children.Add(button);
                player.PlaceShipButtons.Add(button);
            }
        }

        public void CreateRotateShipButton()
        {
            Button rotate = new Button();
            Image rotateImage = new Image();

            rotateImage.Source = new BitmapImage(new Uri("pack://application:,,,/Sprites/Rotate_Button.png"));
            rotate.Content = rotateImage;

            Grid.SetRow(rotate, 16);
            Grid.SetColumn(rotate, 11);
            Grid.SetColumnSpan(rotate, 2);

            rotate.HorizontalAlignment = HorizontalAlignment.Center;
            MyGrid.Children.Add(rotate);
            rotate.Click += btnRotate_Click;
            //rotateButton = rotate; // to be added if button needs to be called
        }
        #endregion

        private void updateWinLabels()
        {
            if (game.PlayerOne is HumanPlayer)
            {
                playerOneWinCountLabel.Content = $"{game.PlayerOne.Name} \t Wins: {game.Scoreboard.RecordedWinCount(game.PlayerOne.Name)}";
            }
            if (game.PlayerTwo is HumanPlayer)
            {
                playerTwoWinCountLabel.Content = $"{game.PlayerTwo.Name} \t Wins: {game.Scoreboard.RecordedWinCount(game.PlayerTwo.Name)}";
            }

        }

        private bool CheckPlacePhaseEnd(Player player)
        {
            bool done = false;
            int placed = 0;
            foreach (Ship s in player.Ships)
            {
                if (s.IsPlaced == true)
                {
                    placed++;
                }
            }
            if (placed == 5)
            {
                done = true;
            }
            return done;
        }

        #region click events

        private async void tile_Click(object sender, RoutedEventArgs e)
        {
            Tile clickedTile = (Tile)sender;
            // Converts displayed coordinates to array indexes
            int row = clickedTile.AlphabetToNumber(clickedTile.YLocation) - 1;
            int column = int.Parse(clickedTile.XLocation) - 1;

            Ship ship;

            Board currentBoard;

            // Select the player and their next ship from the clicked ocean board

            if (clickedTile.Location == "playerOneOcean" && game.PlayerOne is HumanPlayer && game.getGameState() == "Player 1 placing")
            {

                ship = game.PlayerOne.CurrentShip;
                ship.Orientation = game.PlayerOne.CurrentOrientation;

                if (game.PlayerOne.PlaceShip(game.PlayerOne.OceanBoard, ship, row, column))
                {
                    if (CheckPlacePhaseEnd(game.PlayerOne))
                    {
                        actionButton.IsEnabled = true;
                        rotateButton.IsEnabled = true;
                        //TODO BUG: An error message got thrown here when I was playing as 2 HumanPlayers at the end of the place ship phase
                    }
                }

            }

            else if (clickedTile.Location == "playerTwoOcean" && game.PlayerTwo is HumanPlayer && game.getGameState() == "Player 2 placing")
            {
                ship = game.PlayerTwo.CurrentShip;
                ship.Orientation = game.PlayerTwo.CurrentOrientation;

                if (game.PlayerTwo.PlaceShip(game.PlayerTwo.OceanBoard, ship, row, column))
                {
                    if (CheckPlacePhaseEnd(game.PlayerTwo))
                    {
                        actionButton.IsEnabled = true;
                        rotateButton.IsEnabled = true;
                    }
                }

            }

            else if (clickedTile.Location == "playerOneTarget" && game.getGameState() == "Player 1 attacking")
            {

                Ship targetedShip = game.PlayerOne.AttackTile(game.PlayerTwo, row, column);

                if (targetedShip == null)
                {
                    clickedTile.Background = Brushes.White;
                    clickedTile.Foreground = new SolidColorBrush(Color.FromRgb(0, 0, 0));
                    clickedTile.Content = "Miss";
                }

                else
                {
                    clickedTile.Background = Brushes.Red;
                    clickedTile.Foreground = new SolidColorBrush(Color.FromRgb(0, 0, 0));
                    clickedTile.Content = targetedShip.Name;

                    targetedShip.UpdateDamage();
                    game.PlayerTwo.OceanBoard.getTile(row, column).Background = Brushes.Red;
                    game.PlayerTwo.OceanBoard.getTile(row, column).Foreground = new SolidColorBrush(Color.FromRgb(0, 0, 0));
                    int sunkShips = 0;
                    foreach (Ship s in game.PlayerTwo.Ships)
                    {
                        if (s.IsSunk)
                        {
                            sunkShips++;
                        }
                    }

                    if (sunkShips == 5)
                    {
                        game.EndGame(game.PlayerOne, game.PlayerTwo);
                        this.game.Scoreboard.UpdateScoreboard(game.PlayerOne, game.PlayerTwo);
                        updateWinLabels();
                    }
                    else
                    {
                        game.SwitchTurn();
                    }
                }

                if (game.getGameState() != "GameOver")
                {
                    game.setGameState("Inbetween 1");
                    await Task.Delay(TimeSpan.FromSeconds(1.3));
                    actionButton.IsEnabled = true;
                    actionButton.Content = "Show Board";
                    changePlayerOneVisibility();
                }

                clickedTile.Click -= tile_Click;

            }

            else if (clickedTile.Location == "playerTwoTarget" && game.getGameState() == "Player 2 attacking")
            {

                Ship targetedShip = game.PlayerTwo.AttackTile(game.PlayerOne, row, column);

                if (targetedShip == null)
                {
                    clickedTile.Background = Brushes.White;
                    clickedTile.Foreground = new SolidColorBrush(Color.FromRgb(0, 0, 0));
                    clickedTile.Content = "Miss";
                }
                else
                {
                    clickedTile.Background = Brushes.Red;
                    clickedTile.Foreground = new SolidColorBrush(Color.FromRgb(0, 0, 0));
                    clickedTile.Content = targetedShip.Name;
                    targetedShip.UpdateDamage();

                    game.PlayerOne.OceanBoard.getTile(row, column).Background = Brushes.Red;
                    game.PlayerOne.OceanBoard.getTile(row, column).Foreground = new SolidColorBrush(Color.FromRgb(0, 0, 0));
                    int sunkShips = 0;
                    foreach (Ship s in game.PlayerOne.Ships)
                    {
                        if (s.IsSunk)
                        {
                            sunkShips++;
                        }
                    }

                    if (sunkShips == 5)
                    {
                        game.EndGame(game.PlayerTwo, game.PlayerOne);
                        this.game.Scoreboard.UpdateScoreboard(game.PlayerTwo, game.PlayerOne);
                        updateWinLabels();
                    }
                    else
                    {
                        game.SwitchTurn();
                    }
                }

                if (game.getGameState() != "GameOver")
                {
                    game.setGameState("Inbetween 2");
                    await Task.Delay(TimeSpan.FromSeconds(1.3));
                    actionButton.IsEnabled = true;
                    actionButton.Content = "Show Board";
                    changePlayerTwoVisibility();
                }

                clickedTile.Click -= tile_Click;

            }
        }

        private void tile_Mouse_Enter(object sender, MouseEventArgs e)
        {
            Tile hoveredTile = (Tile)sender;
            int size = 100; //100 should never actually be used, placeholder value
            bool flaggyMcFlaggerton = false;
            char orientation = 'V';
            int row = hoveredTile.AlphabetToNumber(hoveredTile.YLocation);
            int col = int.Parse(hoveredTile.XLocation);
            bool isValidSpot = true;
            Board currentBoard = null;

            //todo come back after implementation of choosing ships to place
            if (hoveredTile.Location == "playerOneOcean" && game.getGameState() == "Player 1 placing")
            {
                size = game.PlayerOne.CurrentShip.Size;
                orientation = game.PlayerOne.CurrentOrientation;
                currentBoard = game.PlayerOne.OceanBoard;
                flaggyMcFlaggerton = true;
            }
            else if (hoveredTile.Location == "playerTwoOcean" && game.getGameState() == "Player 2 placing")
            {
                size = game.PlayerTwo.CurrentShip.Size;
                orientation = game.PlayerTwo.CurrentOrientation;
                currentBoard = game.PlayerTwo.OceanBoard;
                flaggyMcFlaggerton = true;
            }
            if (flaggyMcFlaggerton)
            {
                if (orientation == 'H')
                {
                    // Makes sure the ship is placed within the board radius
                    if (col + (size - 1) > 10)
                    {
                        isValidSpot = false;
                    }

                    // Checks if the space is already taken up by a ship
                    for (int i = 0; i < size; i++)
                    {
                        if (isValidSpot)
                        {
                            if (currentBoard.GetCoordinateValue(row - 1, col + i - 1) != 0 && currentBoard.GetCoordinateValue(row - 1, col + i - 1) != CurrentShip + 1)
                            {
                                isValidSpot = false;
                            }
                        }
                    }

                    // If ship spot is valid place ship

                    if (isValidSpot)
                    {
                        for (int i = 0; i < size; i++)
                        {
                            currentBoard.getTile(row - 1, col + i - 1).Background = new SolidColorBrush(Color.FromRgb(190, 230, 253));
                        }
                    }
                }
                else
                {
                    // Makes sure the ship is placed within the board radius

                    if (orientation == 'V')
                    {
                        if (row + (size - 1) > 10)
                        {
                            isValidSpot = false;
                        }

                        // Checks if the space is already taken up by a ship
                        for (int i = 0; i < size; i++)
                        {
                            if (isValidSpot)
                            {
                                if (currentBoard.GetCoordinateValue(row + i - 1, col - 1) != 0 && 
                                    currentBoard.GetCoordinateValue(row + i - 1, col - 1) != CurrentShip + 1)
                                {
                                    isValidSpot = false;
                                }
                            }
                        }

                        //if ship spot is valid place ship
                        if (isValidSpot)
                        {
                            for (int i = 0; i < size; i++)
                            {
                                currentBoard.getTile(row + i - 1, col - 1).Background = new SolidColorBrush(Color.FromRgb(190, 230, 253));
                            }
                        }
                    }
                }
            }
        }

        private void tile_Mouse_Leave(object sender, MouseEventArgs e)
        {
            Tile hoveredTile = (Tile)sender;
            //int size = 100; //100 should never actually be used, placeholder value
            bool flaggyMcFlaggerton = false;
            //char orientation = 'V';
            //int row = hoveredTile.AlphabetToNumber(hoveredTile.YLocation);
            //int col = int.Parse(hoveredTile.XLocation);
            //bool isValidSpot = true;
            Board currentBoard = null;

            //todo come back after implementation of choosing ships to place
            if (hoveredTile.Location == "playerOneOcean" && game.getGameState() == "Player 1 placing")
            {
                //    size = game.PlayerOne.CurrentShip.Size;
                //    orientation = game.PlayerOne.CurrentOrientation;
                currentBoard = game.PlayerOne.OceanBoard;
                flaggyMcFlaggerton = true;
            }
            else if (hoveredTile.Location == "playerTwoOcean" && game.getGameState() == "Player 2 placing")
            {
                //    size = game.PlayerTwo.CurrentShip.Size;
                //    orientation = game.PlayerTwo.CurrentOrientation;
                currentBoard = game.PlayerTwo.OceanBoard;
                flaggyMcFlaggerton = true;
            }
            //if (flaggyMcFlaggerton)
            //{
            //    if (orientation == 'H')
            //    {
            //        // Makes sure the ship is placed within the board radius
            //        if (col + (size - 1) > 10)
            //        {
            //            isValidSpot = false;
            //        }

            //        // Checks if the space is already taken up by a ship
            //        for (int i = 0; i < size; i++)
            //        {
            //            if (isValidSpot)
            //            {
            //                if (currentBoard.GetCoordinateValue(row - 1, col + i - 1) != 0)
            //                {
            //                    isValidSpot = false;
            //                }
            //            }
            //        }

            //        // If ship spot is valid place ship

            //        if (isValidSpot)
            //        {
            //            for (int i = 0; i < size; i++)
            //            {
            //                currentBoard.getTile(row - 1, col + i - 1).Background = Brushes.Aqua;
            //            }
            //        }
            //    }
            //    else
            //    {
            //        // Makes sure the ship is placed within the board radius

            //        if (orientation == 'V')
            //        {
            //            if (row + (size - 1) > 10)
            //            {
            //                isValidSpot = false;
            //            }

            //            // Checks if the space is already taken up by a ship
            //            for (int i = 0; i < size; i++)
            //            {
            //                if (isValidSpot)
            //                {
            //                    if (currentBoard.GetCoordinateValue(row + i - 1, col - 1) != 0)
            //                    {
            //                        isValidSpot = false;
            //                    }
            //                }
            //            }

            //            //if ship spot is valid place ship
            //            if (isValidSpot)
            //            {
            //                for (int i = 0; i < size; i++)
            //                {
            //                    currentBoard.getTile(row + i - 1, col - 1).Background = Brushes.Aqua;
            //                }
            //            }
            //        }
            //    }
            //}
            if (flaggyMcFlaggerton)
            {
                foreach (Tile t in currentBoard.Tiles)
                {
                    t.Background = Brushes.Aqua;
                }
            }
        }

        private void btnConcede_Click(object sender, RoutedEventArgs e)
        {
            //concede closes the game
            //ToDo: Prompt user with yes no to quit
            //this.Close();

            //DEV TOOLS

            //show all boards

            //if (game.PlayerOne.OceanBoard.getTile(1, 1).Visibility == Visibility.Collapsed)
            //{
            //    changePlayerOneVisibility();
            //}
            if (game.PlayerTwo.OceanBoard.getTile(1, 1).Visibility == Visibility.Collapsed)
            {
                changePlayerTwoVisibility();
            }

            //end game and update labels

            //game.EndGame(game.PlayerOne, game.PlayerTwo);
            //this.game.Scoreboard.UpdateScoreboard(game.PlayerOne, game.PlayerTwo);
            //updateWinLabels();
        }

        private async void btnAction_Click(object sender, RoutedEventArgs e)
        {

            switch (game.getGameState())
            {
                case "Player 1 placing":
                    game.setGameState("Player 2 placing");
                    actionButton.Content = "Start game";
                    changePlayerOneVisibility();
                    changePlayerTwoVisibility();
                    checkPlayerTwo();
                    break;
                case "Player 2 placing":
                    game.setGameState("Player 1 attacking");
                    actionButton.Content = "Show board";
                    changePlayerTwoVisibility();
                    await Task.Delay(TimeSpan.FromSeconds(1.3));
                    changePlayerOneVisibility();
                    CPUCheck();
                    break;
                //case "Player 1 attacking":
                //    game.setGameState("Inbetween 1");
                //    actionButton.Content = "Show board";
                //    break;
                case "Inbetween 1":
                    game.setGameState("Player 2 attacking");
                    actionButton.Content = "Show board";
                    changePlayerTwoVisibility();
                    CPUCheck();
                    break;
                //case "Player 2 attacking":
                //    game.setGameState("Inbetween 2");
                //    actionButton.Content = "Show board";
                //    break;
                case "Inbetween 2":
                    game.setGameState("Player 1 attacking");
                    actionButton.Content = "Show board";
                    changePlayerOneVisibility();
                    CPUCheck();
                    break;
            }
            actionButton.IsEnabled = false;
            changePlaceShipButtonsVisibility();
        }

        private void btnRotate_Click(object sender, RoutedEventArgs e)
        {
            if (game.getGameState() == "Player 1 placing")
            {
                if (game.PlayerOne.CurrentOrientation == 'V')
                {
                    game.PlayerOne.CurrentOrientation = 'H';
                }
                else
                {
                    game.PlayerOne.CurrentOrientation = 'V';
                }
            }

            if (game.getGameState() == "Player 2 placing")
            {
                if (game.PlayerTwo.CurrentOrientation == 'V')
                {
                    game.PlayerTwo.CurrentOrientation = 'H';
                }
                else
                {
                    game.PlayerTwo.CurrentOrientation = 'V';
                }
            }
        }

        #endregion

        #region setShipButtons

        private void setDestroyer_Click(object sender, RoutedEventArgs e)
        {
            if (game.getGameState() == "Player 1 placing")
            {
                game.PlayerOne.CurrentShip = game.PlayerOne.Ships[0];
            }
            else if (game.getGameState() == "Player 2 placing")
            {
                game.PlayerTwo.CurrentShip = game.PlayerTwo.Ships[0];
            }
        }

        private void setSubmarine_Click(object sender, RoutedEventArgs e)
        {
            if (game.getGameState() == "Player 1 placing")
            {
                game.PlayerOne.CurrentShip = game.PlayerOne.Ships[1];
            }
            else if (game.getGameState() == "Player 2 placing")
            {
                game.PlayerTwo.CurrentShip = game.PlayerTwo.Ships[1];
            }
        }

        private void setCruiser_Click(object sender, RoutedEventArgs e)
        {
            if (game.getGameState() == "Player 1 placing")
            {
                game.PlayerOne.CurrentShip = game.PlayerOne.Ships[2];
            }
            else if (game.getGameState() == "Player 2 placing")
            {
                game.PlayerTwo.CurrentShip = game.PlayerTwo.Ships[2];
            }
        }

        private void setBattleShip_Click(object sender, RoutedEventArgs e)
        {
            if (game.getGameState() == "Player 1 placing")
            {
                game.PlayerOne.CurrentShip = game.PlayerOne.Ships[3];
            }
            else if (game.getGameState() == "Player 2 placing")
            {
                game.PlayerTwo.CurrentShip = game.PlayerTwo.Ships[3];
            }
        }

        private void setCarrier_Click(object sender, RoutedEventArgs e)
        {
            if (game.getGameState() == "Player 1 placing")
            {
                game.PlayerOne.CurrentShip = game.PlayerOne.Ships[4];
            }
            else if (game.getGameState() == "Player 2 placing")
            {
                game.PlayerTwo.CurrentShip = game.PlayerTwo.Ships[4];
            }
        }

        #endregion

        #region changeVisibility
        private void changePlayerOneVisibility()
        {
            if (game.PlayerOne is HumanPlayer || game.PlayerTwo is HumanPlayer)
            {
                game.PlayerOne.OceanBoard.changeVisibilty();
                game.PlayerOne.TargetBoard.changeVisibilty();
            }
        }

        private void changePlayerTwoVisibility()
        {
            if (game.PlayerOne is HumanPlayer || game.PlayerTwo is HumanPlayer)
            {
                game.PlayerTwo.OceanBoard.changeVisibilty();
                game.PlayerTwo.TargetBoard.changeVisibilty();
            }
        }

        private void changePlaceShipButtonsVisibility()
        {

            bool showingPlayerOneButtons = game.getGameState() == "Player 1 placing"
                && game.PlayerOne is HumanPlayer;

            bool showingPlayerTwoButtons = game.getGameState() == "Player 2 placing"
                && game.PlayerTwo is HumanPlayer;

            if (CheckPlacePhaseEnd(game.PlayerOne) == true)
            {
                showingPlayerOneButtons = false;
            }

            else if (CheckPlacePhaseEnd(game.PlayerTwo) == true)
            {
                showingPlayerTwoButtons = false;
            }

            foreach (Button button in game.PlayerOne.PlaceShipButtons)
            {

                if (showingPlayerOneButtons)
                {
                    button.Visibility = Visibility.Visible;
                }

                else
                {
                    button.Visibility = Visibility.Collapsed;
                }

            }

            foreach (Button button in game.PlayerTwo.PlaceShipButtons)
            {

                if (showingPlayerTwoButtons)
                {
                    button.Visibility = Visibility.Visible;
                }

                else
                {
                    button.Visibility = Visibility.Collapsed;
                }

            }
        }

        #endregion

        public async void CPUCheck()
        {
            if(game.PlayerOne is CPUPlayer && game.getGameState() == "Player 1 attacking")
            {
                ToggleTargetBoard(game.PlayerOne.TargetBoard);
                //await Task.Delay(TimeSpan.FromSeconds(.7));
                ToggleTargetBoard(game.PlayerOne.TargetBoard);
                game.PlayerOne.CalculateAttack(game.PlayerTwo);
                tile_Click(game.PlayerOne.TargetBoard.getTile(game.PlayerOne.LastAttackCol, game.PlayerOne.LastAttackRow), new RoutedEventArgs());
                await Task.Delay(TimeSpan.FromSeconds(.2));
                btnAction_Click(actionButton, new RoutedEventArgs());
            }
            else if(game.PlayerTwo is CPUPlayer && game.getGameState() == "Player 2 attacking")
            {
                ToggleTargetBoard(game.PlayerTwo.TargetBoard);
                //await Task.Delay(TimeSpan.FromSeconds(.7));
                ToggleTargetBoard(game.PlayerTwo.TargetBoard);
                game.PlayerTwo.CalculateAttack(game.PlayerOne);
                tile_Click(game.PlayerTwo.TargetBoard.getTile(game.PlayerTwo.LastAttackCol, game.PlayerTwo.LastAttackRow), new RoutedEventArgs());
                await Task.Delay(TimeSpan.FromSeconds(.2));
                btnAction_Click(actionButton, new RoutedEventArgs());
            }
        }

        public async void ToggleTargetBoard(Board targetboard)
        {
            foreach (Tile tile in targetboard.Tiles)
            {
                tile.IsEnabled = !tile.IsEnabled;
            }
        }
    }
}
