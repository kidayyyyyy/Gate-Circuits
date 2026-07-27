using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    /// <summary>
    /// The OR gate has 3 pins, 2 inputs and 1 output
    /// Will return 1 if either of the input pins have high voltage or binary value of 1
    /// </summary>

    public class OrGate : Gate
    {
        /// <summary>
        /// Initialises the gate to the values passed in 
        /// </summary>
        /// <param name="x">The X position of the gate</param>
        /// <param name="y">The Y position of the gate</param>
        public OrGate(int x, int y) : base(x, y)
        {
            // Set the images for what the OR gate will look like when selected or not
            SelectedImage = Properties.Resources.OrGateAllRed;
            UnSelectedImage = Properties.Resources.OrGate;

            // Set dimensions
            Width = SelectedImage.Width;
            Height = SelectedImage.Height;
            Gap = 10;

            //Add the two input pins to the gate
            PinsList.Add(new Pin(this, true, 20));
            PinsList.Add(new Pin(this, true, 20));
            //Add the output pin to the gate
            PinsList.Add(new Pin(this, false, 30));
            // Move gate
            MoveTo(x, y);
        }

        /// <summary>
        /// Moves the gate to the position specified
        /// </summary>
        /// <param name="x">The X position to move the gate to</param>
        /// <param name="y">The Y position to move the gate to</param>
        public override void MoveTo(int x, int y)
        {
            base.MoveTo(x, y);

            // Also move the pins too
            PinsList[0].X = x - Gap + 8;
            PinsList[0].Y = y + Gap;
            PinsList[1].X = x - Gap + 8;
            PinsList[1].Y = y + Height;
            PinsList[2].X = x + Width + Gap + 15;
            PinsList[2].Y = y + Height - 15;
        }

        /// <summary>
        /// Evaluate the pins connected to the input pins of the OR gate
        /// </summary>
        /// <returns>True if gate A or B evaluations are True. If neither are True then return False</returns>
        public override bool Evaluate()
        {
            // This is to check if the gate's input pins are fully used
            // If only one is connected then treat gate like a wire
            // This also happens in circuitverse.org
            int connectedInputPins = 0;

            // Find how many input pins are used
            foreach (Pin pin in PinsList)
            {
                if (pin.IsInput && pin.InputWire != null)
                {
                    connectedInputPins++;
                }
            }

            // If only one is used then find that connected input and evaluate that gate
            if (connectedInputPins == 1)
            {
                foreach (Pin pin in PinsList)
                {
                    if (pin.IsInput && pin.InputWire != null)
                    {
                        return pin.InputWire.FromPin.Owner.Evaluate();
                    }
                }
            } 
            // If two are used then treat the gate as an OR gate
            else if (connectedInputPins == 2)
            {
                // Find the gates connected to the input of the OR gate
                Gate gateA = PinsList[0].InputWire.FromPin.Owner;
                Gate gateB = PinsList[1].InputWire.FromPin.Owner;

                // Check if one of the connected gates return a high voltage first then check if they are completed
                return gateA.Evaluate() || gateB.Evaluate();
            } else
            {
                Console.WriteLine("ERROR: Either input pins of the OR Gate is not connected");
            }
                return false;
        }

        /// <summary>
        /// Clones the OR gate with a slight offset to the original gate
        /// </summary>
        /// <returns>The clonned OR gate with copied selection state of original</returns>
        public override Gate Clone()
        {
            // Create a new OR Gate at a slightly offset position
            OrGate clone = new OrGate(_left + 20, _top + 20);

            // Copy the selection state
            clone.Selected = this.Selected;

            // Returns the cloned OR gate
            return clone;
        }
    }
}
