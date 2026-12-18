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

        // CPUPlayer Constructor

        public CPUPlayer(string name, Board oceanBoard, Board targetBoard, Difficulty difficulty) : base(name, oceanBoard, targetBoard)
        {
            this.difficulty = difficulty;
        }

        // Field for holding the available difficulty options

        public enum Difficulty
        {
            Normal,
            Extreme
        }

        // Field for holding the selected difficulty options

        private readonly Difficulty difficulty;

        // Returns the selected difficulty

        public Difficulty CPUDifficulty
        {
            get { return this.difficulty; }
        }

        // Ongoing list of Tiles that have hit markers but the ship is not sunk

        private List<Tile> damagedNotSunk;

        // Return the lists of damaged ship

        public List<Tile> DamagedNotSunk
        {
            get { return this.damagedNotSunk; }
            set { this.damagedNotSunk = value; }
        }

        // Field for attack randomization

        private static readonly Random rng = new Random();

        // Calculates the attack route that a CPU will take depending on the difficulty

        public override Ship CalculateAttack(Player target)
        {
            List<int> availableAttacks = new List<int>();

            if (this.difficulty == Difficulty.Extreme)
            {
                availableAttacks = SearchForNearbyShipTiles(target);
            }

            if (availableAttacks.Count == 0)
            {
                for (int row = 0; row < 10; row++)
                {
                    for (int col = 0; col < 10; col++)
                    {

                        if (this.TargetBoard.GetCoordinateValue(row, col) == 0)
                        {
                            availableAttacks.Add(row * 10 + col);
                        }

                    }
                }
            }

            if (availableAttacks.Count == 0)
            {
                this.LastAttackRow = -1;
                this.LastAttackCol = -1;
                return null;
            }

            int selectedTile = availableAttacks[rng.Next(availableAttacks.Count)];

            this.LastAttackRow = selectedTile / 10;
            this.LastAttackCol = selectedTile % 10;

            return this.AttackTile(target, this.LastAttackRow, this.LastAttackCol);
        }

        // Searches for ships on tiles near a successful hit; SHOULD ONLY BE USED IN EXPERT MODE

        public List<int> SearchForNearbyShipTiles(Player target)
        {

            List<int> coordinates = new List<int>();

            for (int row = 0; row < 10; row++)
            {
                for (int col = 0; col < 10; col++)
                {

                    // Checks if the coordinates of the selected tile has been hit before

                    if (this.TargetBoard.GetCoordinateValue(row, col) != 0)
                    {

                        int shipId = target.OceanBoard.GetCoordinateValue(row, col);

                        // Validates the shipId of the ship being attacked 

                        if (shipId >= 1 && shipId <= target.Ships.Length)
                        {
                            Ship hitShip = target.Ships[shipId - 1];

                            if (!hitShip.IsSunk)
                            {

                                // Attacks all around the cell of the ship that was just struck

                                if (hitShip.HitsTaken <= 1)
                                {
                                    AddUnattemptedTiles(coordinates, row - 1, col);
                                    AddUnattemptedTiles(coordinates, row + 1, col);

                                    AddUnattemptedTiles(coordinates, row, col - 1);
                                    AddUnattemptedTiles(coordinates, row, col + 1);
                                }

                                // Attacks only atop and below the struck ship once the ship has been hit twice

                                else if (hitShip.Orientation == 'V')
                                {
                                    AddUnattemptedTiles(coordinates, row - 1, col);
                                    AddUnattemptedTiles(coordinates, row + 1, col);
                                }

                                // Attacks only left and right the struck ship once the ship has been hit twice

                                else if (hitShip.Orientation == 'H')
                                {
                                    AddUnattemptedTiles (coordinates, row, col - 1);
                                    AddUnattemptedTiles (coordinates, row, col + 1);
                                }
                            }
                        }
                    }
                }
            }

            return coordinates;

        }

        // Searches for tiles that haven't been attacked yet; SHOULD ONLY BE USED IN EXPERT MODE

        private void AddUnattemptedTiles(List<int> candidates, int row, int col)
        {
            
            if (row >= 0 && row < 10 &&
                col >= 0 && col < 10)
            {

                // Ensures that the same tile hasn't been hit
                // A value of 0 means the tile has not been hit yet

                if (this.TargetBoard.GetCoordinateValue(row, col) == 0)
                {

                    int tileIndex = row * 10 + col;

                    if (!candidates.Contains(tileIndex))
                    {
                        candidates.Add(tileIndex);
                    }
                }

            }

        } 

        // Randomizes where the CPU player's ships will be placed on the board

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

        // Allows a player to place a ship on the board

        public override void PlaceShip()
        {

            Random rand = rng;
            
                foreach (Ship ship in this.Ships.OrderByDescending(s => s.Size))
                {
                    this.RandomizeShipPlacement(ship, rand);
                }

        }
    }
}
