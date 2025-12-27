using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    // This class represents a NOT logic gate in a circuit
    public class NotGate : Gate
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
        public NotGate(int x, int y)
        {
            // Add single input pin
            pins.Add(new Pin(this, true, 12));

            // Add single output pin
            pins.Add(new Pin(this, false, 10));
            // Position the gate and pins at (x, y)
            MoveTo(x, y);
        }

        /// <inheritdoc />
        public override bool IsMouseOn(int x, int y)
        {
            return left <= x && x < left + WIDTH && top <= y && y < top + HEIGHT;
        }

        /// <summary>
        /// Draws the gate in the normal colour or in the selected colour.
        /// </summary>
        /// <param name="paper"></param>
        public override void Draw(Graphics paper)
        {
            //Check if the gate has been selected
            if (selected)
            {
                paper.DrawImage(Properties.Resources.NotGateAllRed, Left, Top);
            }
            else
            {
                paper.DrawImage(Properties.Resources.NotGate, Left, Top);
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
            left = x;
            top = y;

            // Position input pin on left center
            pins[0].X = x - GAP;
            pins[0].Y = y + HEIGHT / 2 + 5;

            // Position output pin slightly right of bubble circle
            pins[1].X = x + WIDTH + GAP + 10;
            pins[1].Y = y + HEIGHT / 2 + 5;
        }
        /// <summary>
        /// Get width of the gate for drawing and layout.
        /// </summary>
        /// <returns>Height in pixels.</returns>
        public override int GetWidth() => WIDTH;
        /// <summary>
        /// Get height of the gate for drawing and layout.
        /// </summary>
        /// <returns>Height in pixels.</returns>
        public override int GetHeight() => HEIGHT;
        /// <summary>
        /// Calculates and returns the output (true/false) of the NOT gate.
        /// Inverts the input: returns false if input is true, true if input is false.
        /// </summary>
        /// <returns>The NOT of the input pin value.</returns>
        public override bool Evaluate()
        {
            // Read value from the input pin.
            // If the pin is not connected, default to false
            bool input1 = pins[0].InputWire?.FromPin.Owner.Evaluate() ?? false;
            // Output is the logical NOT of input1
            pins[1].Signal = !input1;
            // Return the output signal
            return pins[1].Signal;
        }
        /// <summary>
        /// Makes a copy of this gate at the same position.
        /// </summary>
        /// <returns>A new OrGate at the same (x, y).</returns>
        public override Gate Clone()
        {
            NotGate clone = new NotGate(this.Left, this.Top);
            // Clone pins if necessary
            return clone;
        }

    }
}

