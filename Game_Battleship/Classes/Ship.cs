using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Game_Battleship
{
    public class Ship
    {

        // Field to hold the ship's name

        private string name;

        // Field to hold the ship's ID

        private int id = 0;

        // Field to hold the ship's size/health

        private int size;

        // Field to hold the ship's orientation

        private char orientation = 'V';

        // Field to hold the amount of times the ship has been hit

        private int hitsTaken = 0;

        // Field to check if the ship is placed or sunk

        private bool isSunk = false;
        private bool isPlaced = false;

        // Gets and sets the ship's name

        public string Name
        {
            get { return this.name; }
            set { this.name = value; }
        }

        // Gets and sets the ship's ID

        public int Id
        {
            get { return this.id; }
            set { this.id = value; }
        }

        // Gets and sets the ship's size/health

        public int Size
        {
            get { return this.size; }
            set { this.size = value; }
        }

        // Gets and sets the ship's orientation

        public char Orientation
        {
            get { return this.orientation; }
            set { this.orientation = value; }
        }

        // Gets and sets the amount of times the ship has been hit

        public int HitsTaken
        {
            get { return this.hitsTaken; }
            set { this.hitsTaken = value; }
        }

        // Gets and sets the ship's sunk status

        public bool IsSunk
        {
            get { return this.isSunk; }
            set { this.isSunk = value; }
        }

        // Gets and sets the ship's placement status

        public bool IsPlaced
        {
            get { return this.isPlaced; }
            set { this.isPlaced = value; }
        }

        public string GetShipLabel()
        {
            switch (this.Id)
            {
                case 1: return "Destroyer";
                case 2: return "Submarine";
                case 3: return "Cruiser";
                case 4: return "Battleship";
                case 5: return "Carrier";
                default: return this.Name;
            }
        }

        // Updates damage done on a ship

        public void UpdateDamage()
        {
            hitsTaken++;

            if (hitsTaken == size)
            {
                isSunk = true;
            }
        }
    }
}
