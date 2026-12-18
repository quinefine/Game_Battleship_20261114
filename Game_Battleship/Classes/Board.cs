using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Game_Battleship
{
    public class Board
    {

        // Creates an array to hold the coordinates on the board

        private int[,] coordinates = new int[10, 10];

        // Holds the 2D array of tiles that constructs each player's boards

        private Tile[,] tiles = new Tile[10, 10];

        // Stores the row and column labels

        private Label[,] labels = new Label[2, 10];

        // Holds the boards's title 

        private Label title;

        // Holds each cell's status that determines whether or not a ship is there

        public int[,] Coordinates
        {
            get { return this.coordinates; }
        }

        // Holds the tile buttons

        public Tile[,] Tiles
        {
            get { return this.tiles; }
        }

        // Sets the coordinates of the tile

        public void SetCoordinates(int row, int col, int value)
        {
            coordinates[row, col] = value;
        }

        // Returns the coordinates of the tile

        public int GetCoordinateValue(int row, int col)
        {
            return coordinates[row, col];
        }

        // Adds a tile to the 2D tiles array

        public void addTile(Tile tile)
        {
            tiles[tile.AlphabetToNumber(tile.YLocation) - 1, int.Parse(tile.XLocation) - 1] = tile;
        }

        // Returns the selected tile of choice

        public Tile getTile(int x, int y)
        {
            return tiles[x, y];
        }

        // Sets the title for each board's label

        public void setTitle(Label titl)
        {
            title = titl;
        }

        // Stores row or column values in labels

        public void addLabel(Label label, bool isNumber, int num)
        {
            if (isNumber)
            {
                labels[0, num] = label;
            }
            else
            {
                labels[1, num] = label;
            }
        }

        //

        public Label getLabel(bool isNumber, int num)
        {
            if (isNumber)
            {
                return labels[0, num];
            }

            else
            {
                return labels[1, num];
            }
        }

        // Changes the visibility of the player's boards

        public void changeVisibilty()
        {
            foreach (Tile tile in tiles)
            {
                if (tile.Visibility == Visibility.Hidden)
                {
                    tile.Visibility = Visibility.Visible;
                }

                else
                {
                    tile.Visibility = Visibility.Hidden;
                }
            }
            foreach (Label label in labels)
            {
                if (label.Visibility == Visibility.Hidden)
                {
                    label.Visibility = Visibility.Visible;
                }

                else
                {
                    label.Visibility = Visibility.Hidden;
                }
            }

            if (title.Visibility == Visibility.Hidden)
            {
                title.Visibility = Visibility.Visible;
            }

            else
            {
                title.Visibility = Visibility.Hidden;
            }
        }

        // Determines whether or not the highlighted ship placement 

        public bool CanPreviewShip(int row, int col, int size, char orientation, int shipId)
        {
            if (row < 0 || row >= 10 || col < 0 || col >= 10)
            {
                return false;
            }

            if (orientation == 'H' && col + size > 10)
            {
                return false;
            }

            if (orientation == 'V' && row + size > 10)
            {
                return false;
            }

            for (int i = 0; i < size; i++)
            {
                int r = orientation == 'V' ? row + i : row;
                int c = orientation == 'H' ? col + i : col;

                int value = GetCoordinateValue(r, c);

                if (value != 0 && value != shipId)
                {
                    return false;
                }
            }

            return true;

        }

        public bool PlaceShipRandomly(Ship ship, Random rand)
        {
            for (int attempt = 0; attempt < 1000; attempt++)
            {
                ship.Orientation = rand.Next(2) == 0 ? 'H' : 'V';

                int startRow = rand.Next(10);
                int startCol = rand.Next(10);

                if (ship.Orientation == 'V' && startRow + ship.Size > 10)
                {
                    continue;
                }
                if (ship.Orientation == 'H' && startCol + ship.Size > 10)
                {
                    continue;
                }

                bool valid = true;

                for (int i = 0; i < ship.Size; i++)
                {
                    int r = ship.Orientation == 'V' ? startRow + i : startRow;
                    int c = ship.Orientation == 'H' ? startCol + i : startCol;

                    if (GetCoordinateValue(r, c) != 0)
                    {
                        valid = false;
                        break;
                    }

                }

                if (valid)
                {
                    for (int i = 0; i < ship.Size; i++)
                    {
                        int r = ship.Orientation == 'V' ? startRow + i : startRow;
                        int c = ship.Orientation == 'H' ? startCol + i : startCol;

                        SetCoordinates(r, c, ship.Id);
                        getTile(r, c).Content = ship.Name;
                    }

                    return true;

                }
            }

            return false;

        }
    }
}
