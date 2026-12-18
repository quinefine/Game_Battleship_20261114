using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Game_Battleship
{
    public class Player
    {

        // Player constructor

        public Player(string name, Board oceanBoard, Board targetBoard)
        {
            this.name = name;
            this.oceanBoard = oceanBoard;
            this.targetBoard = targetBoard;
        }

        // Player constructor

        public Player(string name, int winCount, int lossCount)
        {
            this.name = name;
            this.winCount = winCount;
            this.lossCount = lossCount;
        }

        // Fields to hold a player's wins and losses

        private int winCount = 0;
        private int lossCount = 0;

        // Fields to hold the player's previously attacked coordinates

        public int LastAttackRow;
        public int LastAttackCol;

        // Field to hold a player's name

        private string name;

        // Field to hold a player's victory status

        private bool wonGame = false;

        // Fields to hold a player's ocean and target board

        private Board targetBoard;
        private Board oceanBoard;

        // Holds the player's ships

        private Ship[] ships =
        {
            new Ship { Name = "D", Size = 2, Id = 1},
            new Ship { Name = "S", Size = 3, Id = 2 },
            new Ship { Name = "C", Size = 3, Id = 3 },
            new Ship { Name = "B", Size = 4, Id = 4 },
            new Ship { Name = "AC", Size = 5, Id = 5 }
        };

        // Holds the player's currently selected ship

        private Ship currentShip;

        // Holds the player's currently selected ship's orientation

        private char currentOrientation = 'V';

        // Gets and sets the player's current ship

        public Ship CurrentShip
        {
            get { return this.currentShip; }
            set { this.currentShip = value; }
        }

        // Gets and sets the player's current ship's orientation

        public char CurrentOrientation
        {
            get { return this.currentOrientation; }
            set { this.currentOrientation = value; }
        }

        // Gets and sets the player's wins and losses

        public int WinCount
        {
            get { return this.winCount; }
            set { this.winCount = value; }
        }

        public int LossCount
        {
            get { return this.lossCount; }
            set { this.lossCount = value; }
        }

        // Gets and sets the player's ocean and target board

        public Board TargetBoard
        {
            get { return this.targetBoard; }
            set { this.targetBoard = value; }
        }

        public Board OceanBoard
        {
            get { return this.oceanBoard; }
            set { this.oceanBoard = value; }
        }

        // Gets and sets the player's name

        public string Name
        {
            get { return this.name; }
            set { this.name = value; }
        }

        // Gets and sets the player's ships

        public Ship[] Ships
        {
            get { return this.ships; }
            set { this.ships = value; }
        }

        // Gets the play'er won game

        public bool WonGame
        {
            get { return this.wonGame; }
        }


        // Marks the winner of the game

        public void MarkWinner()
        {
            this.wonGame = true;
        }


        // Checks what board is being selected, what ship is being placed, and on what tile

        public virtual void PlaceShip()
        {

        }

        public virtual bool PlaceShip(Board oceanBoard, Ship ship, int row, int column)
        {
            MessageBox.Show("an error occurred \n a parent class virtual method fired");
            return false;
        }

        // Rotates the player's selected ship

        public void RotateShip()
        {
            if (CurrentOrientation == 'V')
            {
                CurrentOrientation = 'H';
            }

            else
            {
                CurrentOrientation = 'V';
            }
        }

        // Checks if all of the player's ships were placed

        public bool CheckPlacePhaseEnd()
        {

            int placed = 0;

            foreach (Ship s in this.Ships)
            {
                if (s.IsPlaced == true)
                {
                    placed++;
                }
            }

            return placed == 5;

        }

        // Performs an attack on the opposing player's board

        public Ship AttackTile (Player target, int row, int col)
        {
            this.TargetBoard.SetCoordinates(row, col, 1);

            int shipId = target.OceanBoard.GetCoordinateValue(row, col);

            if (shipId == 0)
            {
                return null;
            }

            Ship hitShip = target.ships[shipId - 1];

            return hitShip;
        }

        // SHOULD ONLY BE USED BY THE CPUPlayer SUBCLASS

        public virtual Ship CalculateAttack(Player target)
        {
            MessageBox.Show("an error occurred, a parent class method fired");
            return null;
        }

        // Wipes every tile, coordinate and placement flag for one player's ocean

        public void ClearOceanBoard(Brush oceanBoard)
        {
            for (int r = 0; r < 10; r++)
            {
                for (int c = 0; c < 10; c++)
                {
                    OceanBoard.SetCoordinates(r, c, 0);

                    Tile tile = OceanBoard.getTile(r, c);

                    tile.Content = "";
                    tile.IsEnabled = true;
                    tile.Background = oceanBoard;
                }
            }

            foreach (Ship ship in Ships)
            {
                ship.IsPlaced = false;
            }
        }
    }
}