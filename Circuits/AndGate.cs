using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Circuits
{
    /// <summary>
    /// This class implements an AND gate with two inputs
    /// and one output.
    /// </summary>
    public class AndGate : Gate
    { // width and height of the main part of the gate
        protected const int WIDTH = 40;
        protected const int HEIGHT = 40;
        // length of the connector legs sticking out left and right
        protected const int GAP = 10;

        /// <summary>
        /// Initialises the Gate.
        /// </summary>
        /// <param name="x">The x position of the gate</param>
        /// <param name="y">The y position of the gate</param>
        public AndGate(int x, int y)
        {
            //Add the two input pins to the gate
            pins.Add(new Pin(this, true, 20));
            pins.Add(new Pin(this, true, 20));
            //Add the output pin to the gate
            pins.Add(new Pin(this, false, 20));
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
        {
            Brush brush;
            //Check if the gate has been selected
            if (selected)
            {
                brush = selectedBrush;
            }
            else
            {
                brush = normalBrush;
            }
            //Draw each of the pins
            foreach (Pin p in pins)
                p.Draw(paper);

            // AND is simple, so we can use a circle plus a rectange.
            // An alternative would be to use a bitmap.
            paper.FillEllipse(brush, left, top, WIDTH, HEIGHT);
            paper.FillRectangle(brush, left, top, WIDTH / 2, HEIGHT);

            //Note: You can also use the images that have been imported into the project if you wish,
            //      using the code below.  You will need to space the pins out a bit more in the constructor.
            //      There are provided images for the other gates and selected versions of the gates as well.
            //paper.DrawImage(Properties.Resources.AndGate, Left, Top);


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
            // must move the pins too
            pins[0].X = x - GAP;
            pins[0].Y = y + GAP;
            pins[1].X = x - GAP;
            pins[1].Y = y + HEIGHT - GAP;
            pins[2].X = x + WIDTH + GAP;
            pins[2].Y = y + HEIGHT / 2;
        }
        /// <summary>
        /// Returns the width of this gate for layout and drawing
        /// </summary>
        /// <returns></returns>
        public override int GetWidth() { return WIDTH; }
        /// <summary>
        /// Returns the height of this gate for layout and drawing
        /// </summary>
        /// <returns></returns>
        public override int GetHeight() { return HEIGHT; }
        /// <summary>
        /// Evaluates the AND gate output based on the two input pins
        /// </summary>
        /// <returns></returns>
        public override bool Evaluate()
        {
            // Initialize input values to false by default
            bool input1 = false;
            bool input2 = false;
            // Check if first input pin has a connected wire
            // If no wire, show an error message
            if (pins[0].InputWire == null)
            {
                MessageBox.Show("Error: Input pin 1 not connected.");
            }
            else
            {// Evaluate the connected gate and get its output for input1
                input1 = pins[0].InputWire.FromPin.Owner.Evaluate();
            }
            //Second input check and error message
            if (pins[1].InputWire == null)
            {
                MessageBox.Show("Error: Input pin 2 not connected.");
            }
            else
            {
                // Evaluate the connected gate and get its output for input2
                input2 = pins[1].InputWire.FromPin.Owner.Evaluate();
            }
            // The AND gate output is true only if both inputs are true
            pins[2].Signal = input1 && input2; // store output signal if you want
            // Return the result of the AND operation
            return pins[2].Signal;
        }
        /// <summary>
        /// Create a new copy of this AND gate at the same position
        /// </summary>
        /// <returns></returns>
        public override Gate Clone()
        {
            // If pins have internal state, clone them.
            AndGate clone = new AndGate(this.Left, this.Top);
            return clone; // Return the cloned object
        }

    }
}
