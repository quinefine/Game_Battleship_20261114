using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace Game_Battleship
{
    public class CPUPlayer : Player
    {

        public CPUPlayer(string name, Board oceanBoard, Board targetBoard, Difficulty difficulty) : base(name, oceanBoard, targetBoard)
        {

            this.difficulty = difficulty;

        }

        // Field for holding the difficulty options

        public enum Difficulty
        {
            Normal,
            Extreme
        }

        private readonly Difficulty difficulty;

        //ongoing list of Tiles that have hit markers but the ship is not sunk
        private List<Tile> damagedNotSunk;

        public List<Tile> DamagedNotSunk
        {
            get { return this.damagedNotSunk; }
            set { this.damagedNotSunk = value; }
        }

        // Field for attack randomization

        private readonly Random rng = new Random();

        //public int LastAttackRow
        //{
        //    get;
        //    private set;
        //}
        //public int LastAttackCol
        //{
        //    get;
        //    private set;
        //}

        public override Ship CalculateAttack(Player target)
        {
            List<int> availableAttacks = new List<int>();

            for (int currentRow = 0; currentRow < 10; currentRow++)
            {
                for (int currentColumn = 0; currentColumn < 10; currentColumn++)
                {

                    //if (this.TargetBoard.GetCoordinateValue(currentRow, currentColumn) == 0)
                    //{
                    //    availableAttacks.Add(currentRow * 10 + currentColumn);
                    //}

                    if (this.TargetBoard.getTile(currentColumn, currentRow).Background == Brushes.Aqua)
                    {
                        availableAttacks.Add(currentRow*10+currentColumn);
                    }

                }
            }

            int idk = 0;
            int selectedTile = availableAttacks[rng.Next(0, availableAttacks.Count)];

            this.LastAttackRow = selectedTile / 10;
            this.LastAttackCol = selectedTile % 10;

            return this.AttackTile(target, this.LastAttackRow, this.LastAttackCol);
        }

        public bool RandomizeShipPlacement(Ship ship, Random rand)
        {

            // Limits the number of random placements attempted

            const int MAX_ATTEMPTS = 1000;

            for (int i = 0; i < MAX_ATTEMPTS; i++)
            {

                // Randomizes the orientation of the ship

                if (rand.Next(2) == 0)
                {
                    ship.Orientation = 'H';
                }

                else
                {
                    ship.Orientation = 'V';
                }

                // Picks a random starting location

                int rowLocation = rand.Next(10);
                int colLocation = rand.Next(10);

                // Variable for checking that the ship can be placed there

                bool isValidSpot = true;

                // Ensures that no part of the ship can go outside the board

                if (ship.Orientation == 'V' && rowLocation + ship.Size > 10)
                    isValidSpot = false;

                else if (ship.Orientation == 'H' && colLocation + ship.Size > 10)
                    isValidSpot = false;

                // Checks to make sure that no part of the randomly placed ship conflicts with another ship

                for (int ii = 0; ii < ship.Size && isValidSpot == true; ii++)
                {

                    int rowToCheck = rowLocation;
                    int colToCheck = colLocation;

                    // Moves down a row for each part of a vertical ship

                    if (ship.Orientation == 'V')
                        rowToCheck += ii;

                    // Moves to the right of one column for each part of a horizontal ship
                    else if (ship.Orientation == 'H')
                        colToCheck += ii;

                    // A nonzero value means another ship already occupies this cell

                    if (OceanBoard.GetCoordinateValue(rowToCheck, colToCheck) != 0)
                        isValidSpot = false;
                }

                // Adds ship information to board and tiles

                if (isValidSpot == true)
                {
                    for (int ii = 0; ii < ship.Size; ii++)
                    {

                        int shipRow = rowLocation;
                        int shipCol = colLocation;

                        // Checks the location of each part of the ship

                        if (ship.Orientation == 'V')
                        {
                            shipRow += ii;
                        }

                        else
                        {
                            shipCol += ii;
                        }

                        // Sets the coordinates equal to the ships location

                        OceanBoard.SetCoordinates(shipRow, shipCol, ship.Id);

                        OceanBoard.getTile(shipRow, shipCol).Content = ship.Name;
                        OceanBoard.getTile(shipRow, shipCol).Background = Brushes.Aqua;

                    }

                    ship.IsPlaced = true;
                    return true;

                }

            }

            return false;

        }

        public override void PlaceShip() //places all ships at once
        {

            Random rand = new Random();
            
                foreach (Ship ship in this.Ships.OrderByDescending(s => s.Size))
                {
                    this.RandomizeShipPlacement(ship, rand);
                }

        }

        public List<Tile> SearchForHitShips(Player opponent, List<Tile> currentHitTiles)
        {
            List<Tile> updatedHitTiles = currentHitTiles;

            //first the extreme cpu scans their target board to locate if they have hit any of the opponents ships
            for (int currentRow = 0; currentRow < 10; currentRow++)
            {
                for (int currentColumn = 0; currentColumn < 10; currentColumn++)
                {

                    if (this.TargetBoard.getTile(currentColumn, currentRow).Background == Brushes.Red)
                    {
                        //add to the list of hit tiles
                        if (!opponent.Ships[opponent.OceanBoard.GetCoordinateValue(currentRow, currentColumn)].IsSunk)
                        {
                            updatedHitTiles.Add(opponent.OceanBoard.getTile(currentRow, currentColumn));
                        }
                        else
                        {
                            //if the ship is now sunk then it should be removed from hitTiles
                            updatedHitTiles.Remove(opponent.OceanBoard.getTile(currentRow, currentColumn));
                        }

                    }

                }

            }
            //this returned list will be referenced by the CPU to determine their attack first
            //if this list is null then the CPU will attack in accordance with the smallest opponent ship that isn't sunk
            return updatedHitTiles;

        }



    }
}
