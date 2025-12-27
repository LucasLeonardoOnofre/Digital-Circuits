using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    // This class represents an input source in a circuit.
    public class InputSource : Gate
    {
        // Stores whether this input is high (true) or low (false)
        private bool isHigh = false;
        /// <summary>
        /// Constructor: set up the output pin and position
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public InputSource(int x, int y)
        {
            pins.Add(new Pin(this, false, 20));// One output pin
            MoveTo(x, y); // Place the input at (x, y)
        }
        /// <summary>
        /// Draw the input source: color changes based on on/off state
        /// </summary>
        /// <param name="paper"></param>
        public override void Draw(Graphics paper)
        {
            Brush brush;
            if (isHigh)
            {
                brush = Brushes.Green;
            }
            else
            {
                brush = Brushes.Gray;
            }

            // Draw the main rectangle
            paper.FillRectangle(brush, Left, Top, GetWidth(), GetHeight());

            // Draw the pin(s)
            foreach (Pin p in pins)
                p.Draw(paper);

            // Draw "1" or "0"

            string text;
            if (isHigh)
            {
                text = "1";
            }
            else
            {
                text = "0";
            }
            paper.DrawString(text, new Font("Arial", 12), Brushes.Black, Left + 10, Top + 10);
        }

        /// <summary>
        /// Move the input source to a new position (x,y)
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public override void MoveTo(int x, int y)
        {
            left = x;
            top = y;

            // Position output pin at right edge middle
            pins[0].X = x + GetWidth() + 5;
            pins[0].Y = y + GetHeight() / 2;
        }
        /// <summary>
        /// Width of the input box, fixed at 40 pixels
        /// </summary>
        /// <returns></returns>
        public override int GetWidth()
        {
            return 40;
        }
        /// <summary>
        /// Height of the input box, fixed at 40 pixels
        /// </summary>
        /// <returns></returns>
        public override int GetHeight()
        {
            return 40;
        }

        /// <summary>
        /// Check if the mouse (x, y) is clicking inside this input source's box
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public override bool IsMouseOn(int x, int y)
        {
            return x >= Left && x < Left + GetWidth() && y >= Top && y < Top + GetHeight();
        }

        /// <summary>
        /// Change the value from ON to OFF or vice versa
        /// </summary>
        public void Toggle()
        {
            isHigh = !isHigh;
        }

        /// <summary>
        /// Calculate the current value of this input source (simply return isHigh)
        /// </summary>
        /// <returns></returns>
        public override bool Evaluate()
        {
            return isHigh;
        }
        /// <summary>
        /// Make a copy of this input source at the same position and with same stat
        /// </summary>
        /// <returns></returns>
        public override Gate Clone()
        {
            InputSource clone = new InputSource(this.Left, this.Top);
            clone.isHigh = this.isHigh;  // copy internal state if needed
                                         
            return clone;
        }

    }
}

