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

            //maybe make an if statement for if its an easy CPU or extreme. If extreme then run the method for that attack
            //other option is to make CPUPlayer an ABSTRACT class (still a subclass of player tho) and have Easy/Extreme be subclasses of CPU
            //something we did in the last ZOO assignment

            //until we are able to differentiate between choosing normal and extreme as difficulties, we can just try running the else code to see if this actually works
            //SORRY IF IT DOESNT

            //if we do not get the coding for the extreme CPU attacking according to smallest ship size that is not sunk
            //then we can make the below if statement also run with || ExtremeAttack(target) == null;

            if (this.difficulty == Difficulty.Normal || ExtremeAttack(target) == null)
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

                int selectedTile = availableAttacks[rng.Next(0, availableAttacks.Count)];

                this.LastAttackRow = selectedTile / 10;
                this.LastAttackCol = selectedTile % 10;

                return this.AttackTile(target, this.LastAttackRow, this.LastAttackCol);
            }
            else
            {

                //this seems excessive, cant help but feel there is a simpler way to code this but this is what I have for now! :)

                //this may also be backwards with row -> YLocation and col -> XLocation

                int row = ExtremeAttack(target)[0].AlphabetToNumber(ExtremeAttack(target)[0].YLocation);
                int col = ExtremeAttack(target)[0].AlphabetToNumber(ExtremeAttack(target)[0].XLocation);
                return this.AttackTile(target, row, col);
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

                    if (this.TargetBoard.getTile(currentColumn, currentRow).Background == Brushes.Red)
                    {
                        //if the ship isn't sunk
                        if (!opponent.Ships[opponent.OceanBoard.GetCoordinateValue(currentRow, currentColumn)].IsSunk)
                        {
                            //get the orientation IF the ship has taken more than one hit (would be cheating if we got the orientation prior to that)
                            if (opponent.Ships[opponent.OceanBoard.GetCoordinateValue(currentRow, currentColumn)]
                                    .HitsTaken > 1)
                            {

                                //get the ship size and damage
                                int size = opponent
                                    .Ships[opponent.OceanBoard.GetCoordinateValue(currentRow, currentColumn)]
                                    .Size;

                                int damage = opponent
                                    .Ships[opponent.OceanBoard.GetCoordinateValue(currentRow, currentColumn)]
                                    .HitsTaken;

                                if (opponent.Ships[opponent.OceanBoard.GetCoordinateValue(currentRow, currentColumn)]
                                        .Orientation == 'H')
                                {
                                    //run a for loop that uses the difference between the size and damage taken to calculate the tiles to add to targetTiles
                                    //if the ship is horizontal then it would be a change to the... column? yeah, the column...

                                    for (int i = 1; i < size - damage + 1; i++)
                                    {
                                        if (this.TargetBoard.getTile(currentColumn + i, currentRow).Background == Brushes.Aqua)
                                        {
                                            targetTiles.Add(this.TargetBoard.getTile(currentColumn + i, currentRow));
                                        }
                                        if (this.TargetBoard.getTile(currentColumn - i, currentRow).Background == Brushes.Aqua)
                                        {
                                            targetTiles.Add(this.TargetBoard.getTile(currentColumn - i, currentRow));
                                        }
                                    }
                                    //this should work BUT if the ship size is 5, and the damage dealt is already 4, this loop will only run 1 time,
                                    //i = 1, 5-4+1 = 2. Do i need to add a separate counter and use a different for loop?
                                    //I need it to increment ONLY if a water tile gets added to the list
                                    //actually they initial for loop goes through the whole board so it would pick up the outermost damaged tile eventually?
                                    //will see if this turns out to be an actual issue once this method is implemented and tested
                                }
                                else
                                {

                                    //this is for if the ship has more than 1 damage and is vertical, so the row should be changed...
                                    for (int i = 1; i < size - damage + 1; i++)
                                    {
                                        if (this.TargetBoard.getTile(currentColumn, currentRow + i).Background == Brushes.Aqua)
                                        {
                                            targetTiles.Add(this.TargetBoard.getTile(currentColumn, currentRow + i));
                                        }
                                        if (this.TargetBoard.getTile(currentColumn, currentRow - i).Background == Brushes.Aqua)
                                        {
                                            targetTiles.Add(this.TargetBoard.getTile(currentColumn, currentRow - i));
                                        }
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

                            
                        }
                        

                    }

                }

            }

            if (targetTiles.Count == 0)
            {
                return null;
            }
            //this returned list will be referenced by the CPU to determine their attack first
            //if this list is null then the CPU will attack in accordance with the smallest opponent ship that isn't sunk (have not coded this yet)
            return targetTiles;

        }



    }
}
