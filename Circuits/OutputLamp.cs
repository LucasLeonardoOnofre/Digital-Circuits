using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Circuits
{
    // This class represents a lamp (light bulb) in a circuit
    // The lamp shows ON or OFF depending on its input signal
    public class OutputLamp : Gate
    {
        // Keeps track of whether the lamp is ON or OFF
        private bool isOn = false;
        /// <summary>
        /// Constructor: sets up the lamp at a given position (x, y)
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public OutputLamp(int x, int y)
        {
            // One input pin
            pins.Add(new Pin(this, true, 20));
            MoveTo(x, y);
        }

        /// <summary>
        /// Draw the lamp and its pin on the form
        /// </summary>
        /// <param name="paper"></param>
        public override void Draw(Graphics paper)
        {
            Brush brush;
            if (isOn)
            {
                brush = Brushes.Yellow;   // Use yellow if the lamp is ON
            }
            else
            {
                brush = Brushes.DarkGray; // Use dark gray if the lamp is OFF
            }


            // Draw the lamp as a circle
            paper.FillEllipse(brush, Left, Top, GetWidth(), GetHeight());

            // Draw the pin(s)
            foreach (Pin p in pins)
                p.Draw(paper);
        }
        
        /// <summary>
        /// Move the lamp to given coordinates
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public override void MoveTo(int x, int y)
        {
            left = x;
            top = y;

            // Position input pin on the left center
            pins[0].X = x - 5;
            pins[0].Y = y + GetHeight() / 2;
        }
        /// <summary>
        /// Return the fixed width of the lamp (20 pixels)
        /// </summary>
        /// <returns></returns>
        public override int GetWidth()
        {
            return 20;
        }
        /// <summary>
        /// Return the fixed height of the lamp (20 pixels)
        /// </summary>
        /// <returns></returns>
        public override int GetHeight()
        {
            return 20;
        }
        /// <summary>
        /// Check if mouse is clicking on the lamp area
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public override bool IsMouseOn(int x, int y)
        {
            return x >= Left && x < Left + GetWidth() && y >= Top && y < Top + GetHeight();
        }
        /// <summary>
        /// Evaluate whether the lamp should be ON or OFF
        /// </summary>
        /// <returns></returns>
        public override bool Evaluate()
        {
            // If the input pin has no wire connected, show error
            if (pins[0].InputWire == null)
            {
                MessageBox.Show("Error: Lamp input not connected.");
                isOn = false; // Lamp stays OFF
            }
            else
            {   // Lamp turns ON if the connected gate output is true
                isOn = pins[0].InputWire.FromPin.Owner.Evaluate();
            }
            return isOn;
        }
        /// <summary>
        /// Make a copy (clone) of the lamp
        /// </summary>
        /// <returns></returns>
        public override Gate Clone()
        {
            OutputLamp clone = new OutputLamp(this.Left, this.Top);
            // Copy internal state like isOn if needed
            clone.isOn = this.isOn;
            return clone;
        }

    }
}

