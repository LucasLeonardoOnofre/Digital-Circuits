using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    // This class represents an OR logic gate in a digital circuit
    public class OrGate : Gate
    {// width and height of the main part of the gate
        protected const int WIDTH = 40;
        protected const int HEIGHT = 40;
        // length of the connector legs sticking out left and right
        protected const int GAP = 10;

        /// <summary>
        /// Initialises the Gate.
        /// </summary>
        /// <param name="x">The x position of the gate</param>
        /// <param name="y">The y position of the gate</param>
        public OrGate(int x, int y)
        {
            //Add the two input pins to the gate
            pins.Add(new Pin(this, true, 20));
            pins.Add(new Pin(this, true, 20));
            //Add the output pin to the gate
            pins.Add(new Pin(this, false, 10));
            //move the gate and the pins to the position passed in
            MoveTo(x, y);
        }

        /// <summary>
        /// Checks if the gate has been clicked on.
        /// </summary>
        /// <param name="x">The x position of the mouse click</param>
        /// <param name="y">The y position of the mouse click</param>
        /// <returns>True if the mouse click position is inside the gate</returns>
        public override bool IsMouseOn(int x, int y)
        {
            // Return true if x and y are inside the gate's rectangular area
            if (left <= x && x < left + WIDTH
                && top <= y && y < top + HEIGHT)
                return true;
            else
                return false;
        }

        /// <summary>
        /// Draws the gate in the normal colour or in the selected colour.
        /// </summary>
        /// <param name="paper"></param>
        public override void Draw(Graphics paper)
        {   //Check if the gate has been selected
            if (selected)
            {
                paper.DrawImage(Properties.Resources.OrGateAllRed, Left, Top);
            }
            else // otherwise draw the normal gate image
            {
                paper.DrawImage(Properties.Resources.OrGate, Left, Top);
            }
            //Draw each of the pins
            foreach (Pin p in pins)
                p.Draw(paper);

        }

        /// <summary>
        /// Moves the gate to the position specified.
        /// </summary>
        /// <param name="x">The x position to move the gate to</param>
        /// <param name="y">The y position to move the gate to</param>
        public override void MoveTo(int x, int y)
        {
            //Debugging message
            Console.WriteLine("pins = " + pins.Count);
            //Set the position of the gate to the values passed in
            left = x;
            top = y;

            // Position the first input pin on the left near the top
            pins[0].X = x - GAP;
            pins[0].Y = y + GAP;
            // Position the second input pin on the left near the bottom
            pins[1].X = x - GAP;
            pins[1].Y = y + HEIGHT;
            // Position the output pin on the right, centered vertically
            pins[2].X = x + WIDTH + GAP + 22;
            pins[2].Y = y + HEIGHT / 2 + 5;
        }
        /// <summary>
        /// Get width of the gate for drawing and layout.
        /// </summary>
        /// <returns>Width in pixels.</returns>
        public override int GetWidth() { return WIDTH; }
        /// <summary>
        /// Get height of the gate for drawing and layout.
        /// </summary>
        /// <returns>Height in pixels.</returns>
        public override int GetHeight() { return HEIGHT; }

        /// <summary>
        /// Calculates and returns the output value of the OR gate.
        /// </summary>
        /// <returns>True if at least one input is true; false otherwise.</returns>
        public override bool Evaluate()
        {
            // Evaluate the first input. If not connected, default to false.
            bool input1 = pins[0].InputWire?.FromPin.Owner.Evaluate() ?? false;
            // Evaluate the second input. If not connected, default to false.
            bool input2 = pins[1].InputWire?.FromPin.Owner.Evaluate() ?? false;
            // Output pin's signal is true if either input1 or input2 is true
            pins[2].Signal = input1 || input2;
            return pins[2].Signal;
        }
        /// <summary>
        /// Makes a copy of this gate at the same position.
        /// </summary>
        /// <returns>A new OrGate at the same (x, y).</returns>
        public override Gate Clone()
        {
            OrGate clone = new OrGate(this.Left, this.Top);
            // Clone pins similarly if they contain mutable state
            return clone;
        }

    }

}