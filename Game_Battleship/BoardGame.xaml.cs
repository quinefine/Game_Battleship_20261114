﻿using System;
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

        private Button actionButton;
        private Button rotateButton;

        // Combat log counters, used for the accuracy readout

        private int shotsFired;
        private int shotsHit;


        private void BoardGameWindow_Loaded(object sender, RoutedEventArgs e)
        {

            txtStatusBanner.Text = $"{game.PlayerOne.Name}: Place Ships";

            updateWinLabels();

            // Mount the 4 boards into the grids that already exist in the xaml

            CreateBoard("playerOneOcean", P1OceanGrid, game.PlayerOne.OceanBoard);
            CreateBoard("playerTwoOcean", P2OceanGrid, game.PlayerTwo.OceanBoard);

            CreateBoard("playerOneTarget", P1TargetGrid, game.PlayerOne.TargetBoard);
            CreateBoard("playerTwoTarget", P2TargetGrid, game.PlayerTwo.TargetBoard);

            // In kiosk mode, check to open all boards instead of just opening a single players

            if (game.IsKioskMode())
            {
                ShowAllBoards();
            }
            else
            {
                changePlayerTwoVisibility();

                if (game.PlayerOne is CPUPlayer)
                {
                    changePlayerOneVisibility();
                }
            }

            // The xaml owns the buttons now

            actionButton = btnPrimaryTurn;
            rotateButton = btnRotateShip;

            // Synchronization for the concede button text

            if (game.IsKioskMode())
            {
                actionButton.Content = "Kiosk Mode";
            }
            UpdateConcedeButton();

            txtFooterStats.Text = $"Mode: {ModeName()}";
            UpdateShipPreview();

            checkPlayerOne();
        }

        private async void checkPlayerOne()
        {
            if (game.PlayerOne is CPUPlayer)
            {
                game.PlayerOne.PlaceShip();
                PaintOceanTiles(game.PlayerOne.OceanBoard);

                await Task.Delay(TimeSpan.FromSeconds(.1));

                btnAction_Click(actionButton, new RoutedEventArgs());
            }
        }

        private void checkPlayerTwo()
        {
            if (game.PlayerTwo is CPUPlayer)
            {
                game.PlayerTwo.PlaceShip();
                PaintOceanTiles(game.PlayerTwo.OceanBoard);

                btnAction_Click(actionButton, new RoutedEventArgs());
            }
        }

        #region create board

        public void CreateBoard(string boardName, Grid container, Board currentBoard)
        {
            // 11 x 11: index 0 holds the coordinate strip, 1..10 hold the tiles

            for (int i = 0; i < 11; i++)
            {
                container.RowDefinitions.Add(new RowDefinition { Height = i == 0 ? GridLength.Auto : new GridLength(26) });
                container.ColumnDefinitions.Add(new ColumnDefinition { Width = i == 0 ? GridLength.Auto : new GridLength(26) });
            }

            currentBoard.setTitle(new Label());

            // Generates the row letter coordinates (A-J)

            for (int r = 0; r < 10; r++)
            {
                Label rowLetter = new Label();

                rowLetter.Content = new Tile().numberToAlphabet(r + 1);

                rowLetter.HorizontalContentAlignment = HorizontalAlignment.Center;
                rowLetter.VerticalAlignment = VerticalAlignment.Center;
                rowLetter.Padding = new Thickness(0);
                rowLetter.FontSize = 10;
                rowLetter.Foreground = ThemeBrush("MutedBrush");

                Grid.SetRow(rowLetter, r + 1);
                Grid.SetColumn(rowLetter, 0);

                container.Children.Add(rowLetter);

                currentBoard.addLabel(rowLetter, false, r);
            }

            // Generates the column number coordinates (1-10)

            for (int c = 0; c < 10; c++)
            {
                Label colNumber = new Label();

                colNumber.Content = (c + 1).ToString();

                colNumber.HorizontalContentAlignment = HorizontalAlignment.Center;
                colNumber.VerticalAlignment = VerticalAlignment.Center;
                colNumber.Padding = new Thickness(0);
                colNumber.FontSize = 10;
                colNumber.Foreground = ThemeBrush("MutedBrush");

                Grid.SetRow(colNumber, 0);
                Grid.SetColumn(colNumber, c + 1);

                container.Children.Add(colNumber);

                currentBoard.addLabel(colNumber, true, c);
            }

            // Generates a board for the user/users playing

            for (int r = 0; r < 10; r++)
            {
                for (int c = 0; c < 10; c++)
                {
                    Tile tile = new Tile();

                    tile.Width = 26;
                    tile.Height = 26;
                    tile.Padding = new Thickness(0);
                    tile.FontSize = 10;
                    tile.Style = (Style)Application.Current.Resources["TileStyle"];

                    // Positions the tile within the grid starting in the top left corner

                    Grid.SetRow(tile, r + 1);
                    Grid.SetColumn(tile, c + 1);

                    // Stores the ship coordinates

                    tile.YLocation = tile.numberToAlphabet(r + 1);
                    tile.XLocation = (c + 1).ToString();
                    tile.Location = boardName;
                    tile.Background = boardName.Contains("Target") ? ThemeBrush("RadarTileBrush") : ThemeBrush("OceanTileBrush");

                    // Put tile into array (to get it in the future)

                    currentBoard.addTile(tile);

                    // Names the tile

                    tile.Click += tile_Click;
                    tile.MouseEnter += tile_Mouse_Enter;
                    tile.MouseLeave += tile_Mouse_Leave;

                    container.Children.Add(tile);
                }
            }
        }

        #endregion

        // Redirects win count display from the old dynamiclabel controls straight to p1 header and p2 header using scoreboard.RecordedWinCount

        private void updateWinLabels()
        {
            txtP1Header.Text = $"{game.PlayerOne.Name}   Wins: {game.Scoreboard.RecordedWinCount(game.PlayerOne.Name)}";
            txtP2Header.Text = $"{game.PlayerTwo.Name}   Wins: {game.Scoreboard.RecordedWinCount(game.PlayerTwo.Name)}";
        }



        #region click events

        /*
        Keeps the core structure untouched while adding the PaintOceanTiles after the ship placement.
        This swaps the hard coded to the themebrushes MissTileBrush HitTileBrush and TextBrush.
        This also logs both misses and hits to the lstCombatLog.
        */

        private async void tile_Click(object sender, RoutedEventArgs e)
        {
            Tile clickedTile = (Tile)sender;

            // Converts displayed coordinates to array indexes

            int row = clickedTile.AlphabetToNumber(clickedTile.YLocation) - 1;
            int column = int.Parse(clickedTile.XLocation) - 1;

            Ship ship;

            // Select the player and their next ship from the clicked ocean board

            if (clickedTile.Location == "playerOneOcean" && game.PlayerOne is HumanPlayer && game.getGameState() == "Player 1 placing")
            {

                ship = game.PlayerOne.CurrentShip;
                ship.Orientation = game.PlayerOne.CurrentOrientation;

                if (game.PlayerOne.PlaceShip(game.PlayerOne.OceanBoard, ship, row, column))
                {
                    PaintOceanTiles(game.PlayerOne.OceanBoard);

                    if (game.PlayerOne.CheckPlacePhaseEnd())
                    {
                        actionButton.IsEnabled = true;
                        rotateButton.IsEnabled = true;
                    }
                }

            }

            else if (clickedTile.Location == "playerTwoOcean" && game.PlayerTwo is HumanPlayer && game.getGameState() == "Player 2 placing")
            {
                ship = game.PlayerTwo.CurrentShip;
                ship.Orientation = game.PlayerTwo.CurrentOrientation;

                if (game.PlayerTwo.PlaceShip(game.PlayerTwo.OceanBoard, ship, row, column))
                {
                    PaintOceanTiles(game.PlayerTwo.OceanBoard);

                    if (game.PlayerTwo.CheckPlacePhaseEnd())
                    {
                        actionButton.IsEnabled = true;
                        rotateButton.IsEnabled = true;
                    }
                }

            }
            // Player one attack
            else if (clickedTile.Location == "playerOneTarget" && game.getGameState() == "Player 1 attacking")
            {
                Ship targetedShip = game.PlayerOne.AttackTile(game.PlayerTwo, row, column);
                shotsFired++;

                if (targetedShip == null)
                {
                    clickedTile.Background = ThemeBrush("MissTileBrush");
                    clickedTile.Foreground = ThemeBrush("TextBrush");
                    clickedTile.Content = "Miss";

                    // Add painting of miss on other player's board

                    Tile defenderTile = game.PlayerTwo.OceanBoard.getTile(row, column);

                    defenderTile.Foreground = ThemeBrush("TextBrush");
                    defenderTile.Content = "Miss";

                    Log($"{game.PlayerOne.Name} fires {clickedTile.YLocation}{clickedTile.XLocation} - miss");
                }

                else
                {
                    shotsHit++;
                    clickedTile.Background = ThemeBrush("HitTileBrush");
                    clickedTile.Foreground = ThemeBrush("TextBrush");

                    clickedTile.Content = targetedShip.Name;

                    targetedShip.UpdateDamage();

                    game.PlayerTwo.OceanBoard.getTile(row, column).Background = ThemeBrush("HitTileBrush");
                    game.PlayerTwo.OceanBoard.getTile(row, column).Foreground = ThemeBrush("TextBrush");

                    Log($"{game.PlayerOne.Name} fires {clickedTile.YLocation}{clickedTile.XLocation} - HIT ({targetedShip.GetShipLabel()})");

                    if (targetedShip.IsSunk)
                    {
                        Log($"{game.PlayerOne.Name} sank {game.PlayerTwo.Name}'s {targetedShip.GetShipLabel()}!");
                    }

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

                        updateWinLabels();

                        // When the fifth ship sinks, game shows all boards 

                        ShowAllBoards();

                        // Lockout action button

                        actionButton.IsEnabled = false;

                        // Update concede to quit

                        UpdateConcedeButton();

                    }
                }

                //updated gamestate that includes prevention for show board for cpu 
                if (game.getGameState() != "GameOver")
                {
                        game.SwitchTurn();
                        await Task.Delay(TimeSpan.FromSeconds(1.3));

                        // Brought in helper here skips hiding human board skips all the human vs human stuff

                        if (game.IsHumanVsCpu())
                        {
                            if (game.PlayerOne is HumanPlayer && game.getGameState() != "GameOver")
                            {
                                btnAction_Click(actionButton, new RoutedEventArgs());
                            }
                        }

                        // Preserves the normal human vs human logic

                        else if (!game.IsKioskMode())
                        {
                            actionButton.IsEnabled = true;
                            actionButton.Content = "Show Board";
                            changePlayerOneVisibility();
                        }
                }

                    clickedTile.Click -= tile_Click;

            }

            // Logic for player 2 attack 

            else if (clickedTile.Location == "playerTwoTarget" && game.getGameState() == "Player 2 attacking")
            {
                Ship targetedShip = game.PlayerTwo.AttackTile(game.PlayerOne, row, column);
                shotsFired++;

                if (targetedShip == null)
                {
                    clickedTile.Background = ThemeBrush("MissTileBrush");
                    clickedTile.Foreground = ThemeBrush("TextBrush");
                    clickedTile.Content = "Miss";

                    // Add painting of miss on other players board

                    Tile defenderTile = game.PlayerOne.OceanBoard.getTile(row, column);
                    defenderTile.Foreground = ThemeBrush("TextBrush");
                    defenderTile.Content = "Miss";

                    Log($"{game.PlayerTwo.Name} fires {clickedTile.YLocation}{clickedTile.XLocation} - miss");
                }

                else
                {
                    shotsHit++;
                    clickedTile.Background = ThemeBrush("HitTileBrush");
                    clickedTile.Foreground = ThemeBrush("TextBrush");
                    clickedTile.Content = targetedShip.Name;
                    targetedShip.UpdateDamage();

                    game.PlayerOne.OceanBoard.getTile(row, column).Background = ThemeBrush("HitTileBrush");
                    game.PlayerOne.OceanBoard.getTile(row, column).Foreground = ThemeBrush("TextBrush");
                    Log($"{game.PlayerTwo.Name} fires {clickedTile.YLocation}{clickedTile.XLocation} - HIT ({targetedShip.GetShipLabel()})");

                    if (targetedShip.IsSunk)
                    {
                        Log($"{game.PlayerTwo.Name} sank {game.PlayerOne.Name}'s {targetedShip.GetShipLabel()}!");
                    }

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

                        updateWinLabels();
                        ShowAllBoards();

                        actionButton.IsEnabled = false;

                        UpdateConcedeButton();
                    }
                }

                // Same new helper additions 

                if (game.getGameState() != "GameOver")
                {
                    game.SwitchTurn();

                    await Task.Delay(TimeSpan.FromSeconds(1.3));

                    if (game.IsHumanVsCpu())
                    {
                        if (game.PlayerTwo is HumanPlayer && game.getGameState() != "GameOver")
                        {
                            btnAction_Click(actionButton, new RoutedEventArgs());
                        }
                    }

                    else if (!game.IsKioskMode())
                    {
                        actionButton.IsEnabled = true;
                        actionButton.Content = "Show Board";
                        changePlayerTwoVisibility();
                    }
                }

                clickedTile.Click -= tile_Click;

            }
        }

        private void tile_Mouse_Enter(object sender, MouseEventArgs e)
        {
            Tile hoveredTile = (Tile)sender;

            Player placer = game.PlacingPlayer();

            if (placer == null || placer.CurrentShip == null)
            {
                return;
            }

            if ((placer == game.PlayerOne && hoveredTile.Location != "playerOneOcean") || (placer == game.PlayerTwo && hoveredTile.Location != "playerTwoOcean"))
            {
                return;
            }

            int row = hoveredTile.AlphabetToNumber(hoveredTile.YLocation) - 1;
            int col = int.Parse(hoveredTile.XLocation) - 1;
            char orientation = placer.CurrentOrientation;

            Ship ship = placer.CurrentShip;
            Board board = placer.OceanBoard;

            if (board.CanPreviewShip(row, col, ship.Size, orientation, ship.Id))
            {
                for (int i = 0; i < ship.Size; i++)
                {
                    int r = orientation == 'V' ? row + i : row;
                    int c = orientation == 'H' ? col + i : col;

                    board.getTile(r, c).Background = ThemeBrush("HoverTileBrush");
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

            if (flaggyMcFlaggerton)
            {
                PaintOceanTiles(currentBoard);
            }
        }

        private void btnConcede_Click(object sender, RoutedEventArgs e)
        {
            string state = game.getGameState();

            // Quit during ship placement with Yes/No confirmation

            if (state == "Player 1 placing" || state == "Player 2 placing")
            {
                // If quitting then it closes and doesnt update anything 

                if (MessageBox.Show("Quit ship placement and close this game?", "Quit Game", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    this.Close();
                }
                return;
            }

            // Close the window once the game is already over
            if (state == "GameOver")
            {
                this.Close();
                return;
            }

            // Concede during battle without closing the window

            if (MessageBox.Show("Are you sure you want to concede?", "Concede", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            game.ConcedeGame();

            updateWinLabels();
            ShowAllBoards();

            actionButton.IsEnabled = false;

            UpdateConcedeButton();
        }

        private async void btnAction_Click(object sender, RoutedEventArgs e)
        {

            actionButton.IsEnabled = false;

            switch (game.getGameState())
            {
                case "Player 1 placing":
                    game.setGameState("Player 2 placing");

                    actionButton.Content = "Start Game";
                    txtStatusBanner.Text = $"{game.PlayerTwo.Name}: Place Ships";

                    UpdateShipPreview();
                    changePlayerOneVisibility();
                    changePlayerTwoVisibility();
                    checkPlayerTwo();
                    break;

                case "Player 2 placing":
                    game.setGameState("Player 1 attacking");

                    actionButton.Content = game.IsKioskMode() ? "Kiosk Mode" : "Show Board";
                    txtStatusBanner.Text = $"{game.PlayerOne.Name}: Attack";

                    TargetLockBadge.Visibility = Visibility.Collapsed;
                    ShipPlacementPanel.Visibility = Visibility.Collapsed;
                    CombatLogPanel.Visibility = Visibility.Visible;

                    if (!(game.PlayerOne is CPUPlayer && game.PlayerTwo is HumanPlayer))
                    {
                        changePlayerTwoVisibility();
                        await Task.Delay(TimeSpan.FromSeconds(1.3));
                        changePlayerOneVisibility();
                    }

                    UpdateConcedeButton();
                    CPUCheck();
                    break;

                case "Inbetween 1":
                    game.SwitchTurn();
                    actionButton.Content = game.IsKioskMode() ? "Kiosk Mode" : "Show Board";
                    txtStatusBanner.Text = $"{game.PlayerTwo.Name} : Attack";

                    if (!game.IsHumanVsCpu())
                    {
                        changePlayerTwoVisibility();
                    }

                    CPUCheck();
                    break;

                case "Inbetween 2":
                    game.SwitchTurn();
                    actionButton.Content = game.IsKioskMode() ? "Kiosk Mode" : "Show Board";
                    txtStatusBanner.Text = $"{game.PlayerOne.Name} : Attack";

                    if (!game.IsHumanVsCpu())
                    {
                        changePlayerOneVisibility();
                    }

                    CPUCheck();
                    break;
            }
        }

        private void btnRotate_Click(object sender, RoutedEventArgs e)
        {

            Player placer = game.PlacingPlayer();

            if (placer != null)
            {
                placer.RotateShip();
            }

            UpdateShipPreview();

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

            UpdateShipPreview();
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

            UpdateShipPreview();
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

            UpdateShipPreview();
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

            UpdateShipPreview();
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

            UpdateShipPreview();
        }

        #endregion

        // Forces a board visible without accidentally toggling an already-visible board hidden
        private void EnsureBoardVisible(Board board)
        {
            if (board.getTile(0, 0).Visibility != Visibility.Visible)
            {
                board.changeVisibilty();
            }
        }

        // Opens the 2x2 four-board layout for Kiosk mode and GameOver
        // Updates the new xaml we addeed see the .xaml 86-190
        private void ShowAllBoards()
        {
            ColP1.Width = new GridLength(1, GridUnitType.Star);
            ColKioskDivider.Width = GridLength.Auto;
            ColP2.Width = new GridLength(1, GridUnitType.Star);
            KioskDivider.Visibility = Visibility.Visible;

            Grid.SetColumn(P2TargetViewbox, 2);
            Grid.SetColumn(P2OceanViewbox, 2);

            txtTargetHeading.Text = $"{(game.PlayerOne.Name ?? "Player 1").ToUpper()} TARGET";
            txtOceanHeading.Text = $"{(game.PlayerOne.Name ?? "Player 1").ToUpper()} OCEAN";
            txtP2TargetHeading.Text = $"{(game.PlayerTwo.Name ?? "Player 2").ToUpper()} TARGET";
            txtP2OceanHeading.Text = $"{(game.PlayerTwo.Name ?? "Player 2").ToUpper()} OCEAN";
            txtP2TargetHeading.Visibility = Visibility.Visible;
            txtP2OceanHeading.Visibility = Visibility.Visible;

            EnsureBoardVisible(game.PlayerOne.OceanBoard);
            EnsureBoardVisible(game.PlayerOne.TargetBoard);
            EnsureBoardVisible(game.PlayerTwo.OceanBoard);
            EnsureBoardVisible(game.PlayerTwo.TargetBoard);

            P1OceanGrid.Visibility = Visibility.Visible;
            P1TargetGrid.Visibility = Visibility.Visible;
            P2OceanGrid.Visibility = Visibility.Visible;
            P2TargetGrid.Visibility = Visibility.Visible;

            P1OceanGrid.IsHitTestVisible = false;
            P1TargetGrid.IsHitTestVisible = false;
            P2OceanGrid.IsHitTestVisible = false;
            P2TargetGrid.IsHitTestVisible = false;
        }

        // Keeps the bottom-right button synced with the current game state
        private void UpdateConcedeButton()
        {
            string state = game.getGameState();
            if (state == "Player 1 placing" || state == "Player 2 placing")
            {
                btnConcede.Content = "Quit";
            }
            else if (state == "GameOver")
            {
                btnConcede.Content = "Close";
            }
            else
            {
                btnConcede.Content = "Concede";
            }
        }

        #region changeVisibility
        private void changePlayerOneVisibility()
        {
            if (game.IsKioskMode())
            {
                ShowAllBoards();
                return;
            }

            if (game.PlayerOne is CPUPlayer)
            {
                P1OceanGrid.Visibility = Visibility.Collapsed;
                P1TargetGrid.Visibility = Visibility.Collapsed;

                return;
            }

            if (game.PlayerOne is HumanPlayer || game.PlayerTwo is HumanPlayer)
            {
                game.PlayerOne.OceanBoard.changeVisibilty();
                game.PlayerOne.TargetBoard.changeVisibilty();
            }

            // Containers follow their own tiles, so they cannot drift and never touch the other player
            bool p1Visible = game.PlayerOne.OceanBoard.getTile(0, 0).Visibility == Visibility.Visible;

            P1OceanGrid.Visibility = p1Visible ? Visibility.Visible : Visibility.Collapsed;
            P1TargetGrid.Visibility = p1Visible ? Visibility.Visible : Visibility.Collapsed;
        }

        private void changePlayerTwoVisibility()
        {
            // Kiosk mode check to show all boards 
            if (game.IsKioskMode())
            {
                ShowAllBoards();
                return;
            }

            if (game.PlayerTwo is CPUPlayer)
            {
                P2OceanGrid.Visibility = Visibility.Collapsed;
                P2TargetGrid.Visibility = Visibility.Collapsed;

                return;
            }

            if (game.PlayerOne is HumanPlayer || game.PlayerTwo is HumanPlayer)
            {
                game.PlayerTwo.OceanBoard.changeVisibilty();
                game.PlayerTwo.TargetBoard.changeVisibilty();
            }

            bool p2Visible = game.PlayerTwo.OceanBoard.getTile(0, 0).Visibility == Visibility.Visible;

            P2OceanGrid.Visibility = p2Visible ? Visibility.Visible : Visibility.Collapsed;
            P2TargetGrid.Visibility = p2Visible ? Visibility.Visible : Visibility.Collapsed;
        }

        #endregion

        public async void CPUCheck()
        {
            if (game.PlayerOne is CPUPlayer && game.getGameState() == "Player 1 attacking")
            {
                CPUPlayer cpu = (CPUPlayer)game.PlayerOne;

                cpu.CalculateAttack(game.PlayerTwo);

                if (cpu.LastAttackRow < 0 || cpu.LastAttackRow >= 10 || cpu.LastAttackCol < 0 || cpu.LastAttackCol >= 10)
                {
                    return;
                }

                tile_Click(cpu.TargetBoard.getTile(cpu.LastAttackRow, cpu.LastAttackCol), new RoutedEventArgs());

                await Task.Delay(TimeSpan.FromSeconds(3));

                if (game.getGameState() != "GameOver" && IsLoaded)
                {
                    btnAction_Click(actionButton, new RoutedEventArgs());
                }
            }

            else if (game.PlayerTwo is CPUPlayer && game.getGameState() == "Player 2 attacking")
            {
                CPUPlayer cpu = (CPUPlayer)game.PlayerTwo;

                cpu.CalculateAttack(game.PlayerOne);

                if (cpu.LastAttackRow < 0 || cpu.LastAttackRow >= 10 || cpu.LastAttackCol < 0 || cpu.LastAttackCol >= 10)
                {
                    return;
                }

                tile_Click(cpu.TargetBoard.getTile(cpu.LastAttackRow, cpu.LastAttackCol), new RoutedEventArgs());

                await Task.Delay(TimeSpan.FromSeconds(3));

                if (game.getGameState() != "GameOver" && IsLoaded)
                {
                    btnAction_Click(actionButton, new RoutedEventArgs());
                }
            }
        }

        public void ToggleTargetBoard(Board targetboard)
        {
            foreach (Tile tile in targetboard.Tiles)
            {
                tile.IsEnabled = !tile.IsEnabled;
            }
        }

        /* 
        This is all the helper methods needed for the UI. 
        Contains brushes, the painnting of the ocean tiles. 
        The mode name (pvp or ai) placing player, and clearing the ocean board. 
        This is used by both so the randomization can run multiple times.
        */
        #region ui adapter

        private Brush ThemeBrush(string key)
        {
            return (Brush)Application.Current.Resources[key];
        }

        private void PaintOceanTiles(Board ocean)
        {
            foreach (Tile t in ocean.Tiles)
            {
                t.Background = string.IsNullOrEmpty(t.Content as string) ? ThemeBrush("OceanTileBrush") : ThemeBrush("ShipTileBrush");
            }
        }

        private string ModeName()
        {
            string one = game.PlayerOne is CPUPlayer ? "CPU" : "Human";
            string two = game.PlayerTwo is CPUPlayer ? "CPU" : "Human";

            return $"{one} vs. {two}";
        }

        // Keeps the preview line in step with the picked ship and its orientation

        private void UpdateShipPreview()
        {
            Player placer = game.PlacingPlayer();

            if (placer == null || placer.CurrentShip == null)
            {
                return;
            }

            txtShipPreview.Text = $"SHIP PLACEMENT - {placer.CurrentShip.GetShipLabel()} ({placer.CurrentShip.Size}) [{placer.CurrentOrientation}]";
        }

        private void Log(string message)
        {
            ListBoxItem logEntry = new ListBoxItem();
            logEntry.Content = $"{DateTime.Now:HH:mm:ss}  {message}";

            if (message.Contains(" sank "))
            {
                logEntry.Foreground = Brushes.Red;
            }

            else
            {
                logEntry.Foreground = ThemeBrush("TextBrush");
            }

            lstCombatLog.Items.Add(logEntry);
            lstCombatLog.ScrollIntoView(logEntry);

            int accuracy = shotsFired == 0 ? 0 : (int)Math.Round(100.0 * shotsHit / shotsFired);
            txtCombatLogHeader.Text = $"COMBAT LOG  ({accuracy}% ACC)";
        }

        private void btnPlaceRandomly_Click(object sender, RoutedEventArgs e)
        {
            Player placer = game.PlacingPlayer();

            if (placer == null)
            {
                MessageBox.Show("Ships can only be placed during the placing phase");
                return;
            }

            // Always start from an empty board, otherwise repeated clicks stack ships

            placer.ClearOceanBoard(ThemeBrush("OceanTileBrush"));

            Random rand = new Random();

            foreach (Ship ship in placer.Ships)
            {
                if (placer.OceanBoard.PlaceShipRandomly(ship, rand))
                {
                    ship.IsPlaced = true;
                }
            }

            PaintOceanTiles(placer.OceanBoard);

            actionButton.IsEnabled = placer.CheckPlacePhaseEnd();
            Log($"{placer.Name} shuffled the fleet");
        }

        private void btnClearBoard_Click(object sender, RoutedEventArgs e)
        {
            Player placer = game.PlacingPlayer();

            if (placer == null)
            {
                return;
            }

            placer.ClearOceanBoard(ThemeBrush("OceanTileBrush"));

            actionButton.IsEnabled = false;
            Log($"{placer.Name} cleared the board");
        }

        private void btnNewGame_Click(object sender, RoutedEventArgs e)
        {
            StartGameWindow start = new StartGameWindow();
            start.Show();
            this.Close();
        }

        private void btnRules_Click(object sender, RoutedEventArgs e)
        {
            RulesWindow rules = new RulesWindow();
            rules.ShowDialog();
        }

        private void btnScoreboard_Click(object sender, RoutedEventArgs e)
        {
            // Scoreboard already parses the file safely, including blank lines

            if (!game.Scoreboard.CheckFile())
            {
                MessageBox.Show("No scores to show!");
                return;
            }

            ScoreboardWindow scoreboard = new ScoreboardWindow();

            scoreboard.lbxScoreboard.Items.Add("Player Name \t Wins-Losses");

            List<Player> players = game.Scoreboard.ReadScoreboard();

            foreach (Player player in players)
            {
                scoreboard.lbxScoreboard.Items.Add($"{player.Name} \t\t {player.WinCount}-{player.LossCount}");
            }

            scoreboard.ShowDialog();
        }

        #endregion

    }
}
