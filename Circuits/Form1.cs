using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Circuits
{
    /// <summary>
    /// The main GUI for the COMPX102 digital circuits editor.
    /// This has a toolbar, containing buttons called buttonAnd, buttonOr, etc.
    /// The contents of the circuit are drawn directly onto the form.
    /// 
    /// </summary>
    /// ANSWERS DOWN BELLOW
    public partial class Form1 : Form
    {
        /// <summary>
        /// The (x,y) mouse position of the last MouseDown event.
        /// </summary>
        protected int startX, startY;

        /// <summary>
        /// If this is non-null, we are inserting a wire by
        /// dragging the mouse from startPin to some output Pin.
        /// </summary>
        protected Pin startPin = null;

        /// <summary>
        /// The (x,y) position of the current gate, just before we started dragging it.
        /// </summary>
        protected int currentX, currentY;

        /// <summary>
        /// The set of gates in the circuit
        /// </summary>
        protected List<Gate> gatesList = new List<Gate>();

        /// <summary>
        /// The set of connector wires in the circuit
        /// </summary>
        protected List<Wire> wiresList = new List<Wire>();

        /// <summary>
        /// The currently selected gate, or null if no gate is selected.
        /// </summary>
        protected Gate current = null;

        /// <summary>
        /// The new gate that is about to be inserted into the circuit
        /// </summary>
        protected Gate newGate = null;
        // Holds the compound being built
        private Compound newCompound = null;
        
        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        /// <summary>
        /// Finds the pin that is close to (x,y), or returns
        /// null if there are no pins close to the position.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns>The pin that has been selected</returns>
        public Pin findPin(int x, int y)
        {
            foreach (Gate g in gatesList)
            {
                foreach (Pin p in g.Pins)// Check each pin of the current gate
                {
                    if (p.isMouseOn(x, y))// If mouse is over this pin, return it
                        return p;
                }
            }
            return null; // No pin close to (x, y) was found
        }

        /// <summary>
        /// Handles all events when the mouse is moving.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (startPin != null) // If we are currently dragging a wire from a starting pin
            {
                Console.WriteLine("wire from " + startPin + " to " + e.X + "," + e.Y);
                currentX = e.X;
                currentY = e.Y;
                this.Invalidate();  // this will draw the line
            }
            else if (startX >= 0 && startY >= 0 && current != null)
            {
                Console.WriteLine("mouse move to " + e.X + "," + e.Y);
                current.MoveTo(currentX + (e.X - startX), currentY + (e.Y - startY));
                this.Invalidate();
            }
            else if (newGate != null)// Else if we are placing a new gate on the form
            {// Update current mouse position for new gate placement
                currentX = e.X;
                currentY = e.Y;
                this.Invalidate();
            }
        }

        /// <summary>
        /// Handles all events when the mouse button is released.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (startPin != null)
            {
                // see if we can insert a wire
                Pin endPin = findPin(e.X, e.Y);
                if (endPin != null)
                {
                    Console.WriteLine("Trying to connect " + startPin + " to " + endPin);
                    Pin input, output;
                    if (startPin.IsOutput)
                    {
                        input = endPin;
                        output = startPin;
                    }
                    else
                    {
                        input = startPin;
                        output = endPin;
                    }
                    if (input.IsInput && output.IsOutput)
                    {
                        if (input.InputWire == null)
                        {
                            Wire newWire = new Wire(output, input);
                            input.InputWire = newWire;
                            wiresList.Add(newWire);
                        }
                        else
                        {
                            MessageBox.Show("That input is already used.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error: you must connect an output pin to an input pin.");
                    }
                }
                startPin = null;
                this.Invalidate();
            }
            // We have finished moving/dragging
            startX = -1;
            startY = -1;
            currentX = 0;
            currentY = 0;
        }

        /// <summary>
        /// This will create a new And gate.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonAnd_Click(object sender, EventArgs e)
        {
            newGate = new AndGate(0, 0);
        }

        /// <summary>
        /// Redraws all the graphics for the current circuit.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            //Draw all of the gates
            foreach (Gate g in gatesList)
            {
                g.Draw(e.Graphics);
            }
            //Draw all of the wires
            foreach (Wire w in wiresList)
            {
                w.Draw(e.Graphics);
            }

            if (startPin != null)
            {
                e.Graphics.DrawLine(Pens.White,
                    startPin.X, startPin.Y,
                    currentX, currentY);
            }
            if (newGate != null)
            {
                // show the gate that we are dragging into the circuit
                newGate.MoveTo(currentX, currentY);
                newGate.Draw(e.Graphics);
            }
        }
        /// <summary>
        /// This will create a new OrGate
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            newGate = new OrGate(0, 0);
        }
        /// <summary>
        /// This will create a new NotGate
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            newGate = new NotGate(0, 0);
        }
        /// <summary>
        /// This will create an InputBox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            newGate = new InputSource(0, 0);
        }
        /// <summary>
        /// This will create a output lamp Object
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            newGate = new OutputLamp(0, 0);
        }
        /// <summary>
        /// Handles the outputLamp functionality
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            foreach (Gate g in gatesList)
            {
                if (g is OutputLamp lamp) // If this gate is an OutputLamp

                {
                    lamp.Evaluate(); // Evaluate the state of the lamp
                }
            }
            this.Invalidate(); // trigger redraw with updated lamp states
        }
        /// <summary>
        /// This method creates a new copy  of the current gate object
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            // Check if there is a currently selected gate that we want to copy
            if (current != null)
            {
                // Create a clone (copy) of the currently selected gate
                newGate = current.Clone();
                newGate.MoveTo(current.Left + 10, current.Top + 10);//Moves new copy to the side
                this.Invalidate(); // Trigger redraw to show newGate if needed
            }
            else
            {
                MessageBox.Show("Select a gate to copy."); // If no gate is selected, show a message
            }
        }
        /// <summary>
        /// Starts the compound grouping mode by creating a new Compound object.
        /// The user is prompted to select gates to add to this group.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void toolStripButton7_Click(object sender, EventArgs e)
        {
            newCompound = new Compound(); //Start compound
            MessageBox.Show("Group mode: Select gates to add to group.");

        }
        /// <summary>
        /// Completes the compound group creation. 
        /// Removes grouped gates from the main gates list and adds the compound as a new gate to be placed.
        /// Prompts the user to place the newly created compound gate.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton8_Click(object sender, EventArgs e)
        {

            if (newCompound != null)
            {
                // Remove gates that were added to the compound from gatesList
                foreach (Gate g in newCompound.gates) 
                {
                    gatesList.Remove(g);
                }

                //add the compound gate itself
                newGate = newCompound;
                newCompound = null;
                MessageBox.Show("Group created. Place it as a new gate.");
            }
            else
            {
                MessageBox.Show("No group in progress.");
            }
        }
        /// <summary>
        /// Updates the currently selected gate and, if group-building mode is active,
        /// adds the selected gate to the compound group.
        /// </summary>
        private void GateSelected(Gate selectedGate)
        {
            current = selectedGate; // Always update the current selected gate

            // If building a group, add the gate to the compound
            if (newCompound != null && current != null)
            {
                newCompound.AddGate(current);
                MessageBox.Show("Gate added to group.");
            }
        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {
           
        }  


        /// <summary>
        /// Handles events while the mouse button is pressed down.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (current == null)
            {
                // try to start adding a wire
                startPin = findPin(e.X, e.Y);
            }
            else if (current.IsMouseOn(e.X, e.Y))
            {
                // start dragging the current object around
                startX = e.X;
                startY = e.Y;
                currentX = current.Left;
                currentY = current.Top;
            }
        }

        /// <summary>
        /// Handles all events when a mouse is clicked in the form.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            //Check if a gate is currently selected
            if (current != null)
            {
                //Unselect the selected gate
                current.Selected = false;
                current = null;
                this.Invalidate();

            }
            // See if we are inserting a new gate
            if (newGate != null)
            {
                newGate.MoveTo(e.X, e.Y);
                gatesList.Add(newGate);
                newGate = null;
                this.Invalidate();
            }
            else
            {
                // search for the first gate under the mouse position
                foreach (Gate g in gatesList)
                {
                    if (g.IsMouseOn(e.X, e.Y))
                    {
                        if (g is InputSource inputSource)
                        {
                            inputSource.Toggle();  // toggle state
                            this.Invalidate();     // trigger redraw
                            return;                // exit after toggle to avoid selection change
                        }
                        else
                        {
                            g.Selected = true;
                            GateSelected(g); //GateSelected instead of setting current
                            this.Invalidate();
                            break;
                        }
                    }
                }
            }
        }
    }
}
//Question 1
//Fully document the base class (Gate) is a better practice, and add targeted documentation in subclasses
//like AndGate where behavior diverges or needs clarification.Comments are not inherited, at least i could not find that out.

//Question 2
//I guess the advantages of abstract methods enforces that subclasses provide behavior and provides design consistency.
// And what can be disadvantageous is less flexible and there's no default implementation like Virtual methods

//Question 3 
//Yes, if a class contains even one abstract method, the class itself must be declared abstract.

//Question 4
//The design can handle Compound gates inside other Compound gates because it treats every gate the same way.
