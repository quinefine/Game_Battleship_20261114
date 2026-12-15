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
            Tile attack = new Tile();
            int row = 0;
            int col = 0;


            if (this.difficulty == Difficulty.Normal)
            {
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
                            availableAttacks.Add(currentRow * 10 + currentColumn);
                        }

                    }
                }

                //removed the idk int variable that was here
                //TODO this is throwing an error
                int selectedTile = availableAttacks[rng.Next(0, availableAttacks.Count)];

                this.LastAttackRow = selectedTile / 10;
                this.LastAttackCol = selectedTile % 10;

                return this.AttackTile(target, this.LastAttackRow, this.LastAttackCol);
            }


            //if not on normal mode and no ships have been hit, an attack will be made that ensures there is enough ocean for the smallest of the opponents ship that has not been sunk
            else if (ExtremeAttack(target) == null)
            {
                attack = AdvancedAttack(target, out row, out col);
                //repeats this method until it returns a tile
                while (attack == null)
                {
                    attack = AdvancedAttack(target, out row, out col);
                }

                this.LastAttackRow = row;
                this.LastAttackCol = col;

                return this.AttackTile(target, this.LastAttackRow, this.LastAttackCol);
            }

            //this runs if there is a hit ship that isnt sunk
            else
            {

                //TODO the hunting isn't working, it might be a row/column mix up or my logic may be off
                //TODO most likely off due to the change in the background colors of the tiles since the conditional statements depend on that
                
                //two extreme CPUs can go a whole game against each other without crashing

                attack = ExtremeAttack(target)[0];

                this.LastAttackCol = attack.AlphabetToNumber(attack.YLocation);
                this.LastAttackRow = int.Parse(attack.XLocation);

                return this.AttackTile(target, this.LastAttackRow, this.LastAttackCol);

            }

            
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

        public List<Tile> ExtremeAttack(Player opponent)
        {
            //ongoing list that gets rebuilt everytime its the CPU's turn
            List<Tile> targetTiles = new List<Tile>();


            //first the extreme cpu scans their target board to locate if they have hit any of the opponents ships
            for (int currentRow = 0; currentRow < 10; currentRow++)
            {
                for (int currentColumn = 0; currentColumn < 10; currentColumn++)
                {
                    //if (this.TargetBoard.getTile(currentColumn, currentRow).Background == Brushes.Red)
                    if (opponent.OceanBoard.getTile(currentColumn, currentRow).Background == Brushes.Red)
                    {
                        //if the ship isn't sunk
                        if (!opponent.Ships[opponent.OceanBoard.GetCoordinateValue(currentRow, currentColumn)].IsSunk)
                        {
                            //get the orientation IF the ship has taken more than one hit (would be cheating if we got the orientation prior to that)
                            if (opponent.Ships[opponent.OceanBoard.GetCoordinateValue(currentRow, currentColumn)]
                                    .HitsTaken > 1)
                            {

                                if (opponent.Ships[opponent.OceanBoard.GetCoordinateValue(currentRow, currentColumn)]
                                        .Orientation == 'V')
                                {
                                    //if the ship is vertical, check up and down on the column

                                    if (this.TargetBoard.getTile(currentColumn + 1, currentRow).Background == Brushes.Aqua)
                                    {
                                        targetTiles.Add(this.TargetBoard.getTile(currentColumn + 1, currentRow));
                                    }
                                    if (this.TargetBoard.getTile(currentColumn - 1, currentRow).Background == Brushes.Aqua)
                                    {
                                        targetTiles.Add(this.TargetBoard.getTile(currentColumn - 1, currentRow));
                                    }


                                }
                                else
                                {

                                    //this is for if the ship has more than 1 damage and is horizontal, so checking side to side on the row

                                    if (this.TargetBoard.getTile(currentColumn, currentRow + 1).Background == Brushes.Aqua)
                                    {
                                        targetTiles.Add(this.TargetBoard.getTile(currentColumn, currentRow + 1));
                                    }
                                    if (this.TargetBoard.getTile(currentColumn, currentRow - 1).Background == Brushes.Aqua)
                                    {
                                        targetTiles.Add(this.TargetBoard.getTile(currentColumn, currentRow - 1));
                                    }



                                }
                            }
                            //else statement to add all the tiles around the 1 hit as available attacks
                            else
                            {
                                //if the tiles around the hit are water, add them as targetTiles
                                if (this.TargetBoard.getTile(currentColumn, currentRow + 1).Background == Brushes.Aqua)
                                {
                                    targetTiles.Add(this.TargetBoard.getTile(currentColumn, currentRow + 1));
                                }
                                if (this.TargetBoard.getTile(currentColumn, currentRow - 1).Background == Brushes.Aqua)
                                {
                                    targetTiles.Add(this.TargetBoard.getTile(currentColumn, currentRow - 1));
                                }
                                if (this.TargetBoard.getTile(currentColumn + 1, currentRow).Background == Brushes.Aqua)
                                {
                                    targetTiles.Add(this.TargetBoard.getTile(currentColumn + 1, currentRow));
                                }
                                if (this.TargetBoard.getTile(currentColumn - 1, currentRow).Background == Brushes.Aqua)
                                {
                                    targetTiles.Add(this.TargetBoard.getTile(currentColumn - 1, currentRow));
                                }

                            }

                            //if the list isnt null, return it now instead of continuing to search through the board
                            if (targetTiles.Count != 0)
                            {
                                return targetTiles;
                            }
                            
                        }
                        

                    }

                }

            }

            if (targetTiles.Count == 0)
            {
               
                return null;
                
            }
            
            return targetTiles;

        }

        public Tile AdvancedAttack(Player opponent, out int r, out int c)
        {
            //generate a random number for the column and row
            
            r = rng.Next(0, 9);

            //bool for flags

            //enough room horizontally (changing r)
            bool validH = true;

            //enough room vertically (changing c)
            bool validV = true;

            
            c = rng.Next(0, 9);

            //run method to get smallest opponent ship size
            int smallest = GetSmallest(opponent);

            //if the tile at the given coordinates is water and is surrounded by
            //enough water to fit the opponents smallest unsunk boat, then return that tile

            //checks horizontally
            for (int r1 = 0; r1 < smallest; r1++)
            {
                if (validH == true)
                {
                    if (r + r1 > 9 || this.TargetBoard.getTile(c, r + r1).Background != Brushes.Aqua)
                    {
                        //if either are false, the check is continued on the other end
                        for (int r2 = r1; r2 < smallest; r2++)
                        {
                            if (validH == true)
                            {
                                if (r - r2 < 0 || this.TargetBoard.getTile(c, r - r2).Background != Brushes.Aqua)
                                {
                                    validH = false;
                                }
                            }

                            
                        }
                    }
                    
                }
            }

            //checks vertically
            for (int c1 = 0; c1 < smallest; c1++)
            {
                if (validV == true)
                {
                    if (c + c1 > 9 || this.TargetBoard.getTile(c + c1, r).Background != Brushes.Aqua)
                    {
                        for (int c2 = c1; c2 < smallest; c2++)
                        {
                            if (validV == true)
                            {
                                if (c - c2 < 0 || this.TargetBoard.getTile(c - c2, r).Background != Brushes.Aqua)
                                {
                                    validH = false;
                                }
                            }
                            
                        }

                    }
                        
                }
            }

            //if both bools are false, returns null
            if (validH == false && validV == false)
            {
                return null;
            }

            //return valid attack
            return this.TargetBoard.getTile(c, r);

        }

        public int GetSmallest(Player opponent)
        {
            int smallest = 0;

            foreach (Ship s in opponent.Ships)
            {
                if (!s.IsSunk)
                {
                    smallest = s.Size;
                }

                if (smallest != 0)
                {
                    return smallest;
                }
            }

            return smallest;
        }


    }
}
