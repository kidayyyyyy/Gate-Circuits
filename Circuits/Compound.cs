using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Circuits
{
    /// <summary>
    /// Represents a compound gate that contains multiple gates grouped together
    /// This allows for creating reusable circuit components from multiple gates
    /// </summary>
    public class Compound : Gate
    {
        // List of gates contained in this compound
        private List<Gate> _gatesInCompound = new List<Gate>();

        // The pen used when the compound has been selected
        private Pen _selectionPen = new Pen(Color.Red, 2);

        /// <summary>
        /// Gets the list of gates contained in this compound
        /// </summary>
        public List<Gate> GatesInCompound { get { return _gatesInCompound; } }

        /// <summary>
        /// Initializes a new instance of the compound class
        /// </summary>
        /// <param name="x">The X position of the compound</param>
        /// <param name="y">The Y position of the compound</param>
        public Compound(int x, int y) : base(x, y)
        {
            // Compound gates do not have their own pins

            // Default dimensions
            Width = 100;
            Height = 100;
            Gap = 10;
        }

        /// <summary>
        /// Adds a gate to this compound
        /// </summary>
        /// <param name="gate">The gate to add to the compound</param>
        public void AddGate(Gate gate)
        {
            _gatesInCompound.Add(gate);
            // Update compound bounds to according to the new gate with other gates
            UpdateBounds();
        }

        /// <summary>
        /// Updates the compound's bounds to contain all gates within it
        /// </summary>
        public void UpdateBounds()
        {
            // Do not bother if there is no gates in the compound
            if (_gatesInCompound.Count == 0) return;

            // Find the lowest left value in all of the gates in compound
            int minX = _gatesInCompound.Min(g => g.Left);
            // Find the lowest left top in all of the gates in compound
            int minY = _gatesInCompound.Min(g => g.Top);
            // Find furthest X positon in all of the gates in compound
            int maxX = _gatesInCompound.Max(g => g.Left + g.Width);
            // Find furthest Y positon in all of the gates in compound
            int maxY = _gatesInCompound.Max(g => g.Top + g.Height);

            // Set new limits 
            // The left will now be the gate with the lowest left value
            Left = minX;
            // The top will now be the gate with the lowest top value
            Top = minY;
            // The new width will now be the furthest X point minus the closest X point
            Width = maxX - minX;
            // The new height will now be the furthest Y point minus the closest Y point
            Height = maxY - minY;
        }

        /// <summary>
        /// Checks if the specified point is within the bounds of this compound
        /// </summary>
        /// <param name="x">The X coordinate to check</param>
        /// <param name="y">The Y coordinate to check</param>
        /// <returns>True if the point is within the compound's bounds</returns>
        public override bool IsMouseOn(int x, int y)
        {
            // First check if mouse is on any of the gates within the compound
            foreach (Gate gate in _gatesInCompound)
            {
                if (gate.IsMouseOn(x, y))
                {
                    return true;
                }
            }

            // If mouse is not on gate then check if mouse is on any of the compound's gates' pins
            foreach (Gate gate in _gatesInCompound)
            {
                foreach (Pin pin in gate.PinsList)
                {
                    if (pin.IsMouseOn(x, y))
                    {
                        return true;
                    }
                }
            }

            // Finally check if mouse is within the compound's bounds
            return Left <= x && x < Left + Width && Top <= y && y < Top + Height;
        }

        /// <summary>
        /// Moves the compound and all its contained gates to the specified position
        /// </summary>
        /// <param name="x">The new X position</param>
        /// <param name="y">The new Y position</param>
        public override void MoveTo(int x, int y)
        {
            // Calculate the offset from current position
            int deltaX = x - Left;
            int deltaY = y - Top;

            // Move all gates by the same offset
            foreach (Gate gate in _gatesInCompound)
            {
                gate.MoveTo(gate.Left + deltaX, gate.Top + deltaY);
            }

            // Update compound position
            Left = x;
            Top = y;
        }

        /// <summary>
        /// Draws the compound and all its contained gates
        /// </summary>
        /// <param name="paper">The graphics object to draw on</param>
        public override void Draw(Graphics paper)
        {
            // Draw all gates in the compound
            foreach (Gate gate in _gatesInCompound)
            {
                gate.Draw(paper);
            }

            // Draw selection rectangle around the entire compound if compound is selected
            if (Selected)
            {
                paper.DrawRectangle(_selectionPen, _left, _top, _width, _height);   
            }
        }

        /// <summary>
        /// For compounds, evaluation is handled by individual gates
        /// </summary>
        /// <returns>Always return false as compounds do not evaluate themselves</returns>
        public override bool Evaluate()
        {
            return false;
        }

        /// <summary>
        /// Creates a deep clone of this compound, including all contained gates and their wires
        /// </summary>
        /// <returns>A new Compound instance with cloned gates. Wires are not connected yet</returns>
        public override Gate Clone()
        {
            // Create a new compound at a slightly offset position
            Compound newCompound = new Compound(_left + 20, _top + 20);

            // Dictionary to map original gates to their clones for wire reconstruction by tracking which
            // original gate corresponds to which cloned gate
            Dictionary<Gate, Gate> cloneMap = new Dictionary<Gate, Gate>();

            // Clone all gates and add to the new compound
            foreach (Gate gate in _gatesInCompound)
            {
                Gate clonedGate = gate.Clone();
                newCompound.AddGate(clonedGate);
                // Keep track if which gates are cloned with the original
                cloneMap.Add(gate, clonedGate);
            }

            return newCompound;
        }

        /// <summary>
        /// Clones wires by adding wires
        /// </summary>
        /// <param name="cloneMap">Takes the gate mapping dictionary</param>
        /// <returns>All successfully created cloned wires</returns>
        public List<Wire> GetClonedWires(Dictionary<Gate, Gate> cloneMap)
        {
            // Stores the newly created cloned wires
            List<Wire> clonedWires = new List<Wire>();

            // Process each gate in compound
            foreach (Gate originalGate in _gatesInCompound)
            {
                // Ensure the gate was successfully cloned before going ahead
                if (!cloneMap.ContainsKey(originalGate)) continue;

                // Retrieves the corresponding cloned gate
                Gate clonedGate = cloneMap[originalGate];

                // Process each pin by index
                for (int i = 0; i < originalGate.PinsList.Count; i++)
                {
                    // Use same index to find corresponding pins
                    Pin originalPin = originalGate.PinsList[i];
                    Pin clonedPin = clonedGate.PinsList[i];

                    // Only process input pins with wires connected
                    if (originalPin.IsInput && originalPin.InputWire != null)
                    {
                        Wire originalWire = originalPin.InputWire;
                        // Locate which gate contains the pin that the wire comes from
                        Gate originalOutputGate = FindGateContainingPin(originalWire.FromPin);

                        // Ensure both ends of the wire are within the same compound
                        if (originalOutputGate != null && cloneMap.ContainsKey(originalOutputGate))
                        {
                            // Find the cloned version of the output gate 
                            Gate clonedOutputGate = cloneMap[originalOutputGate];
                            // Locate the equivalent pin in the cloned gate
                            Pin clonedOutputPin = FindCorrespondingPin(originalWire.FromPin, clonedOutputGate);

                            // Final check before creating the wire
                            // Ensures that the pin and it is on an output pin
                            if (clonedOutputPin != null && clonedOutputPin.IsOutput)
                            {
                                // Create new wire between the actual pins in cloned gates
                                Wire newWire = new Wire(clonedOutputPin, clonedPin);

                                // Set the wire as the input wire for the cloned pin
                                clonedPin.InputWire = newWire;

                                clonedWires.Add(newWire);
                            }
                        }
                    }
                }
            }

            return clonedWires;
        }

        /// <summary>
        /// Finds which gate in this compound contains the given pin
        /// </summary>
        /// <param name="pin">The pin to search for</param>
        /// <returns>The gate containing the pin, or null if not found</returns>
        private Gate FindGateContainingPin(Pin pin)
        {
            foreach (Gate gate in _gatesInCompound)
            {
                if (gate.PinsList.Contains(pin))
                {
                    return gate;
                }
            }
            // Return nothing if could not find pin
            return null;
        }

        /// <summary>
        /// Finds the pin in the cloned gate that corresponds to the original pin
        /// </summary>
        /// <param name="originalPin">The original pin to find correspondence for</param>
        /// <param name="clonedGate">The cloned gate to search in</param>
        /// <returns>The corresponding pin in the cloned gate, or null if not found</returns>
        private Pin FindCorrespondingPin(Pin originalPin, Gate clonedGate)
        {
            // Finds which gate in the owns this pin
            Gate originalGate = FindGateContainingPin(originalPin);
            if (originalGate != null)
            {
                // Determine the position of the pin within its gate's pin list
                int pinIndex = originalGate.PinsList.IndexOf(originalPin);
                // Use the same index to find the equivalent pin in the cloned gate
                // Ensure the pin was actually found and has enough pins
                if (pinIndex >= 0 && pinIndex < clonedGate.PinsList.Count)
                {
                    return clonedGate.PinsList[pinIndex];
                }
            }
            return null;
        }

        /// <summary>
        /// Gets or sets whether this compound is selected
        /// Selecting a compound selects all contained gates
        /// </summary>
        public new bool Selected
        {
            get { return _selected; }
            set
            {
                _selected = value;
                foreach (Gate gate in _gatesInCompound)
                {
                        gate.Selected = value;                       
                }
            }
        }
    }
}