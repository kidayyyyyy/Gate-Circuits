using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Circuits
{
    /* 
      1. Is it a better idea to fully document the Gate class or the AndGate
      subclass? Can you inherit comments?
      XML comments can be inherited. If you document the abstract gate class, the documentation goes to
      all subclasses through IntelliSense.
      This allows user to understand the base document that all gates have. So it is better to doccument the Gate class 
      rather than the AndGate class

      2. What is the advantage of making a method abstract in the superclass
      rather than just writing a virtual method with no code in the body of
      the method? Is there any disadvantage to an abstract method?
      Advantages of using abstract methods:
          Abstract methods must be overridden in subclasses. The compiler will give an error if a subclass does not have it.
          Prevents method from doing nothing that a virtual method with nothing would have.
          Also clearly communicates that a functionality must be provided by subclasses.
      Disadvantages:
          Subclasses must implement the method even if they do not need it.

      3. If a class has an abstract method in it, does the class have to be
      abstract?
      Yes, if a class contains even one abstract method, the entire class must be declared abstract.

      4. What would happen in your program if one of the gates added to your
      Compound Gate is another Compound Gate? Is your design robust
      enough to cope with this situation?
      The program is able to have a compound and other stuff inside another compound. However the compound inside the
      compound will not be able to have the gates' pins connected and user cannot click on the gates inside that compound.
      
   */

    /// <summary>
    /// The main GUI for the COMPX102 digital circuits editor.
    /// This has a toolbar, containing buttons called buttonAnd, buttonOr, etc.
    /// The contents of the circuit are drawn directly onto the form.
    /// </summary>
    /// 

    public partial class Form1 : Form
    {
        /// <summary>
        /// The (x,y) mouse position of the last MouseDown event
        /// </summary>
        protected int startX, startY;

        /// <summary>
        /// If this is non-null, we are inserting a wire by
        /// dragging the mouse from startPin to some output Pin
        /// </summary>
        protected Pin startPin = null;

        /// <summary>
        /// The (x,y) position of the current gate, just before we started dragging it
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
        /// The currently selected gate, or null if no gate is selected
        /// </summary>
        protected Gate current = null;

        /// <summary>
        /// The new gate that is about to be inserted into the circuit
        /// </summary>
        protected Gate newGate = null;

        // The new compound gate being created
        protected Compound newCompound = null;

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        /// <summary>
        /// Finds the pin that is close to (x,y), or returns
        /// null if there are no pins close to the position
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns>The pin that has been selected</returns>
        public Pin findPin(int x, int y)
        {
            // First, check if we have a selected gate individual or compound
            if (current != null)
            {
                // If current is a compound, check all gates within it
                if (current is Compound selectedCompound)
                {
                    foreach (Gate childGate in selectedCompound.GatesInCompound)
                    {
                        foreach (Pin childGatePin in childGate.PinsList)
                        {
                            if (childGatePin.IsMouseOn(x, y))
                                return childGatePin;
                        }
                    }
                }
                else
                {
                    // Current is an individual gate, check its pins
                    foreach (Pin p in current.PinsList)
                    {
                        if (p.IsMouseOn(x, y))
                            return p;
                    }
                }
            }
            else
            {
                // No current selection, check all gates and compounds
                foreach (Gate g in gatesList)
                {
                    // If it is a compound, check all its gates
                    if (g is Compound compound)
                    {
                        foreach (Gate childGate in compound.GatesInCompound)
                        {
                            foreach (Pin p in childGate.PinsList)
                            {
                                if (p.IsMouseOn(x, y))
                                    return p;
                            }
                        }
                    }
                    else
                    {
                        // It is an individual gate, check its pins
                        foreach (Pin p in g.PinsList)
                        {
                            if (p.IsMouseOn(x, y))
                                return p;
                        }
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Handles all events when the mouse is moving
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (startPin != null)
            {
                currentX = e.X;
                currentY = e.Y;
                this.Invalidate();  // This will draw the line
            }
            else if (startX >= 0 && startY >= 0 && current != null)
            {
                current.MoveTo(currentX + (e.X - startX), currentY + (e.Y - startY));
                this.Invalidate();
            }
            else if (newGate != null)
            {
                currentX = e.X;
                currentY = e.Y;
                this.Invalidate();
            }
        }

        /// <summary>
        /// Handles all events when the mouse button is released
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (startPin != null)
            {
                // See if we can insert a wire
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
                            MessageBox.Show("That input is already used.", "New Wire Connection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("You must connect an output pin to an input pin.", "New Wire Connection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                startPin = null;
                this.Invalidate();
            }

            // Check if we moved a gate that is part of a compound
            if (current != null && startX >= 0 && startY >= 0)
            {
                // Find if the moved gate is part of any compound
                foreach (Gate gate in gatesList)
                {
                    if (gate is Compound compound && compound.GatesInCompound.Contains(current))
                    {
                        // Update the compound bounds incase any gates inside that compound has moved
                        compound.UpdateBounds();
                        break;
                    }
                }
            }

            // We have finished moving/dragging
            startX = -1;
            startY = -1;
            currentX = 0;
            currentY = 0;
        }

        /// <summary>
        /// Handles events while the mouse button is pressed down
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
        /// Handles all events when a mouse is clicked in the form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            
            // Check if creating a new compound
            if (newCompound != null)
            {
                // Search for gates under the mouse to add to compound
                foreach (Gate g in gatesList.ToList())
                {
                    // Check if the gate clicked on is not already in the compound
                    if (g.IsMouseOn(e.X, e.Y) && !newCompound.GatesInCompound.Contains(g))
                    {
                        // Add the gate clicked on to the new compound 
                        newCompound.AddGate(g);
                        g.Selected = true; // Visual feedback
                        this.Invalidate();
                        return; // Only add one gate per click
                    }
                }
            }

            // Check if a gate or compound is currently selected
            if (current != null)
            {
                // Unselect the selected gate or compound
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
                // Mouse click was a select since not creating a new gate
                foreach (Gate gate in gatesList)
                {
                    if (gate.IsMouseOn(e.X, e.Y))
                    {
                        if (gate is Compound)
                        {
                            // Parse that gate as a compound to access gate in compound
                            Compound existingCompound = (Compound)gate;
                            bool gateInCompoundSelected = false;

                            // First check if mouse is on any gate within the compound
                            foreach (Gate childGate in existingCompound.GatesInCompound)
                            {
                                if (childGate.IsMouseOn(e.X, e.Y))
                                {
                                    Console.WriteLine("Selected a gate: " + childGate.ToString() + "in compound");
                                    childGate.Selected = true;
                                    current = childGate;
                                    gateInCompoundSelected = true;
                                    break;
                                }
                            }

                            // If no gate in compound was selected, select the compound itself
                            if (!gateInCompoundSelected)
                            {
                                Console.WriteLine("Selected a compound and not a gate");
                                gate.Selected = true;
                                current = gate;
                            }

                            this.Invalidate();
                            break;
                        }
                        else
                        {
                            // If no gate in compound or compound itself was selected, then select the gate
                            Console.WriteLine("Selected a gate: " + gate.ToString());
                            gate.Selected = true;
                            current = gate;
                            this.Invalidate();
                            break;
                        }
                    } 
                }
            }
            if (current == null)
            {
                Console.WriteLine("Clicked on nothing");
            }
        }

        /// <summary>
        /// This will create a new AND gate
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonAnd_Click(object sender, EventArgs e)
        {
            newGate = new AndGate(0, 0);
        }

        /// <summary>
        /// This will create a new OR gate
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonOr_Click(object sender, EventArgs e)
        {
            newGate = new OrGate(0, 0);
        }

        /// <summary>
        /// This will create a new NOT gate
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonNot_Click(object sender, EventArgs e)
        {
            newGate = new NotGate(0, 0);
        }

        /// <summary>
        /// This will create a new input source
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonInput_Click(object sender, EventArgs e)
        {
            newGate = new InputSource(0, 0);
        }

        /// <summary>
        /// This will create a new output lamp
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonOutput_Click(object sender, EventArgs e)
        {
            newGate = new OutputLamp(0, 0);
        }

        /// <summary>
        /// Evaluate all logic gates to get the ouput values for all logic gates
        /// Also update all output lamp displays
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonEvaluate_Click(object sender, EventArgs e)
        {
            // Find gates in the gate list to evaluate
            foreach (Gate gate in gatesList)
            {
                // Check if the gate has a proper evaluate method
                if (gate is InputSource || gate is AndGate || gate is OrGate || gate is NotGate) // Add other gate types as needed
                {
                    gate.Evaluate();
                }

                // If gate is a compound then evaluate all gates inside that compound
                if (gate is Compound)
                {
                    Compound exisitingCompound = (Compound)gate;
                    foreach (Gate childGate in exisitingCompound.GatesInCompound)
                    {
                        childGate.Evaluate();
                        if (childGate is OutputLamp outputLamp)
                        {
                            outputLamp.UpdateState();
                        }
                    }
                }
            }

            foreach (Gate gate in gatesList)
            {
                if (gate is OutputLamp outputLamp)
                {
                    outputLamp.UpdateState();
                }
            }

            // Refresh display
            this.Invalidate();
        }

        /// <summary>
        /// Allows user to create a new compound when user clicks on start group button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonStartGroup_Click(object sender, EventArgs e)
        {
            // Deselect all gates in gate list
            foreach (Gate gate in gatesList)
            {
                gate.Selected = false;
            }
            this.Invalidate();
            current = null;

            // Confirm if user wants to add a new compound
            DialogResult result = MessageBox.Show("Click OK to start and select gates to add to the compound. Click End Group when finished.\n\nYou can also cancel adding a new compound by clicking on this again and click on CANCEL.", "Creating A New Compound", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            if (result == DialogResult.OK)
            {
                // Start creating a new compound
                newCompound = new Compound(0, 0);
                newGate = null; // Clear any other new gate
                return;
            }
            // Cancels the creation of new compound if user does not click on OK
            newCompound = null;
            newGate = null;
            this.Invalidate();

        }

        /// <summary>
        /// Finish the compound once user clicks on end group button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonEndGroup_Click(object sender, EventArgs e)
        {
            // Check if creating a new compound and there is atleast 2 gates in the new compound
            if (newCompound != null && newCompound.GatesInCompound.Count > 1)
            {
                // Deselect all gates after
                foreach (Gate gate in gatesList.ToList())
                {
                    gate.Selected = false;
                }

                // Remove the gates in the compound from the gate list
                foreach (Gate gate in newCompound.GatesInCompound)
                {
                    gatesList.Remove(gate);
                }

                // Move the compound to the form and reset
                newGate = newCompound;
                newCompound = null;

                // Update the display
                this.Invalidate();
            }
            else if (newCompound == null)
            {
                MessageBox.Show("Click on start group first to create a new compound.", "No Compound Being Created", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Deselect all gates just to be sure
                foreach (Gate gate in gatesList)
                {
                    gate.Selected = false;
                }
                // Update display
                this.Invalidate();

            } else if (newCompound.GatesInCompound.Count < 2)
            {
                MessageBox.Show("Please select at least two objects.", "Cannot Create New Compound", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Allow user to cancel the creating new compound operation by click end group button
                newCompound = null;
                // Deselect all gates 
                foreach (Gate gate in gatesList)
                {
                    gate.Selected = false;
                }
                // Update display
                this.Invalidate();
            }
        }

        /// <summary>
        /// Clone selected gate or compound by calling the clone method of the selected gate or each gate in the compound 
        /// which is handled in the compound class
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonClone_Click(object sender, EventArgs e)
        {
            // Store the selected gate or compound
            Gate selectedGateOrCompound = null;

            // Find the currently selected gate in the gate list
            foreach (Gate gate in gatesList)
            {
                if (gate.Selected)
                {
                    selectedGateOrCompound = gate;
                    break;
                }
            }
            // Check if user has clicked on a gate or compound to clone
            if (selectedGateOrCompound != null)
            {
                // Clone the selected gate
                Gate newGateOrCompound = selectedGateOrCompound.Clone();

                // If cloning a compound, get and add the wires
                if (selectedGateOrCompound is Compound originalCompound)
                {
                    // Parse gate class back to a compound type
                    Compound clonedCompound = (Compound)newGateOrCompound;

                    // Creates a dictionary to track which original gate to which cloned gate
                    // This is for recreating wires between correct gates
                    Dictionary<Gate, Gate> cloneMap = new Dictionary<Gate, Gate>();
                    foreach (Gate originalGate in originalCompound.GatesInCompound)
                    {
                        // Find the corresponding cloned gate based on X and Y position between each other
                        Gate clonedGate = FindCorrespondingClonedGate(originalGate, clonedCompound);
                        if (clonedGate != null)
                        {
                            // Add matches to the mapping dictionary
                            cloneMap.Add(originalGate, clonedGate);
                        }
                    }

                    // Gets a copy of all internal wires using gate mapping
                    List<Wire> internalWires = originalCompound.GetClonedWires(cloneMap);

                    // Add the internal wires to the main wires list so they get drawn
                    foreach (Wire wire in internalWires)
                    {
                        wiresList.Add(wire);
                    }
                }

                // Add the new gate or compound to the gate list
                gatesList.Add(newGateOrCompound);

                // Deselect the original and select the new one to move
                selectedGateOrCompound.Selected = false;
                newGateOrCompound.Selected = true;
                current = newGateOrCompound;

                // Redraw the circuit
                this.Invalidate();
            }
            else
            {
                // Inform user has to click on something to clone
                MessageBox.Show("Please select a gate or compound to clone.", "No Gate Or Compound Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Help match original gate with its cloned counterpart within 
        /// the new compound via its X and Y position
        /// This is to help clone gates in a compound
        /// </summary>
        /// <param name="originalGate"></param>
        /// <param name="clonedCompound"></param>
        /// <returns>Returns the match or null if not matching gate is found</returns>
        private Gate FindCorrespondingClonedGate(Gate originalGate, Compound clonedCompound)
        {
            // Go through each gate in the compound 
            foreach (Gate clonedGate in clonedCompound.GatesInCompound)
            {
                // Check type matching to ensure both gated are the same type
                // Also check if the X (left) and Y (top) position are approx. 20 pixels from original within 5 pixels
                // margin of error
                if (clonedGate.GetType() == originalGate.GetType() &&
                    Math.Abs(clonedGate.Left - (originalGate.Left + 20)) < 5 &&
                    Math.Abs(clonedGate.Top - (originalGate.Top + 20)) < 5)
                {
                    return clonedGate;
                }
            }
            return null;
        }

        /// <summary>
        /// Redraws all the graphics for the current circuit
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

            // Show a blue outline of the compound gate being created
            if (newCompound != null) 
            {
                using (Pen compoundPen = new Pen(Color.Blue, 2))
                {
                    e.Graphics.DrawRectangle(compoundPen, newCompound.Left, newCompound.Top, newCompound.Width, newCompound.Height);
                }
            }
        }

      
    }
}
