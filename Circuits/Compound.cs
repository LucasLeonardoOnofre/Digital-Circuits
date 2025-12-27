using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    // Compound gate containing multiple smaller gates
    public class Compound : Gate
    {
        // List of gates inside this compound
        public List<Gate> gates = new List<Gate>();
        // Add a gate to the compound
        public void AddGate(Gate gate)
        {
            gates.Add(gate);  // public List<Gate> Gates => gates;
        }
        // public property So it's acceable from the Form1
        public List<Gate> Gates
        {
            get { return gates; }
        }
        /// <summary>
        /// Move entire compound to new position (x,y)
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public override void MoveTo(int x, int y)
        {
            if (gates.Count == 0) return;// Nothing to move if no gates inside

            // Find current top-left corner of all contained gates
            int currentLeft = gates.Min(g => g.Left);
            int currentTop = gates.Min(g => g.Top);
            // Calculate how much to move each gate
            int deltaX = x - currentLeft;
            int deltaY = y - currentTop;
            // Move each gate by delta
            foreach (Gate gate in gates)
            {
                gate.MoveTo(gate.Left + deltaX, gate.Top + deltaY);
            }

            // Update this compound's position tracking
            left = x;
            top = y;
        }

        /// <summary>
        /// Selected property: get true only if all gates selected; set all gates selected/unselected
        /// </summary>
        public override bool Selected
        {
            get { return gates.All(g => g.Selected); }// Return true only if ALL contained gates are selected
            set
            {
                foreach (Gate g in gates) // Apply the same selected value to all gates
                {
                    g.Selected = value;
                }
                selected = value;
            }
        }

        /// <summary>
        /// Calculate total width that contains all gates
        /// </summary>
        /// <returns></returns>
        public override int GetWidth()
        {
            if (gates.Count == 0) return 0;
            int minX = gates.Min(g => g.Left);
            int maxX = gates.Max(g => g.Left + g.GetWidth());
            return maxX - minX;
        }
        /// <summary>
        /// Calculate total Height that contains all gates
        /// </summary>
        /// <returns></returns>
        public override int GetHeight()
        {
            if (gates.Count == 0) return 0; // No gates, no width
            int minY = gates.Min(g => g.Top);
            int maxY = gates.Max(g => g.Top + g.GetHeight());
            return maxY - minY; // Width spanning all gates
        }
        /// <summary>
        /// Draw all gates inside the compound
        /// </summary>
        /// <param name="paper"></param>
        public override void Draw(Graphics paper)
        {
            foreach (Gate gate in gates)
            {
                gate.Draw(paper);
            }
        }
        /// <summary>
        /// Evaluate compound gate - not implemented here
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override bool Evaluate()
        {
            
            throw new NotImplementedException();
        }
        // Create a copy of the compound gate
        public override Gate Clone()
        {
            Compound clone = new Compound();
            // Clone each gate inside the compound
            foreach (Gate gate in gates)
            {
                clone.AddGate(gate.Clone());
            }
            // Position the clone at same place
            clone.MoveTo(this.Left, this.Top);
            return clone;
        }
    }
}