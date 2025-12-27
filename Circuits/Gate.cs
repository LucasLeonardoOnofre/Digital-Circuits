using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{//SuperClass which allows other subclass to inherit from and share methods and behaviours.
    abstract public class Gate
    {
        // left is the left-hand edge of the main part of the gate.
        // So the input pins are further left than left.
        protected int left;
        protected int top;// top is the top of the whole gate

        protected Brush selectedBrush = Brushes.Red;// Brush used when gate is selected.
        protected Brush normalBrush = Brushes.LightGray;// Brush used when gate is not selected

        /// <summary>
        /// This is the list of all the pins of this gate.
        /// An AND gate always has two input pins (0 and 1)
        /// and one output pin (number 2).
        /// </summary>
        protected List<Pin> pins = new List<Pin>();// Holds the pins (inputs and outputs) for this gate.
        protected bool selected = false; //Has the gate been selected
        /// <summary>
        /// Gets the x-coordinate of the left edge of the gate  
        /// </summary>
        public int Left { get { return left; } }

        /// <summary>
        /// Gets the y-coordinate of the top edge of the gate.
        /// </summary>
        public int Top { get { return top; } }

        /// <summary>
        /// Gets the list of input and output pins.
        /// </summary>
        public List<Pin> Pins { get { return pins; } }

        /// <summary>
        /// Determines whether the specified point is inside the gate's area.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public virtual bool IsMouseOn(int x, int y)
        {

            return left <= x && x < left + GetWidth()
                && top <= y && y < top + GetHeight();
        }

        /// <summary>
        /// Draws the gate on the provided graphics surface.
        /// </summary>
        /// <param name="paper"></param>
        public abstract void Draw(Graphics paper);

        /// <summary>
        /// Moves the gate and its pins to a new location.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public abstract void MoveTo(int x, int y);

        /// <summary>
        /// Gets the width of the gate.
        /// Must be overridden by each gate type to specify its own dimensions
        public abstract int GetWidth();

        /// <summary>
        /// Gets the height of the gate.
        /// Must be overridden by each gate type to specify its own dimensions.
        /// </summary>
        public abstract int GetHeight();

        /// <summary>
        /// Property to get or set whether the gate is selected
        /// </summary>
        public virtual bool Selected
        {
            get { return selected; }
            set { selected = value; }
        }
        
        /// <summary>
        /// Subclasses must provide their own implementation to compute the gate's output
        /// </summary>
        /// <returns></returns>
        public abstract bool Evaluate();//Step 5

        /// <summary>
        /// Subclasses must provide their own implementation to create a copy of the gate
        /// </summary>
        /// <returns></returns>
        public abstract Gate Clone(); // Step 6

    }
}

