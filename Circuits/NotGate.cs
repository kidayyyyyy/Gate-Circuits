using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    /// <summary>
    /// The NOT gate has 2 pins, 1 input and 1 output
    /// Will return the opposite of gate's evaluation that it is connected to
    /// </summary>

    public class NotGate : Gate
    {
        /// <summary>
        /// Initialises the gate to the values passed in
        /// </summary>
        /// <param name="x">The X position of the gate</param>
        /// <param name="y">The Y position of the gate</param>
        public NotGate(int x, int y) : base(x, y)
        {
            // Set the images for what the NOT gate will look like when selected or not
            SelectedImage = Properties.Resources.NotGateAllRed;
            UnSelectedImage = Properties.Resources.NotGate;

            // Set dimensions
            Width = SelectedImage.Width;
            Height = SelectedImage.Height;
            Gap = 10;

            //Add the input pins to the gate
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

            // Move the pins too
            PinsList[0].X = x - Gap;
            PinsList[0].Y = y + Height - 15;
            PinsList[1].X = x + Width + Gap + 10;
            PinsList[1].Y = y + Height - 15;
        }

        /// <summary>
        /// Evaluate the output pin
        /// </summary>
        /// <returns>Returns the opposite bool value of the connected gate evaluation</returns>
        public override bool Evaluate()
        {
            // Check if the input pin is even connected
            if (PinsList[0].InputWire == null)
            {
                Console.WriteLine("Error: Input of NOT Gate is not connected");
                return false;
            }

            // If input wire connected, then find the gate of the input pin is connect to
            Gate gateA = PinsList[0].InputWire.FromPin.Owner;

            // Return the opposite evaluate bool value of the connected gate
            return !gateA.Evaluate();

        }

        /// <summary>
        /// Clone the NOT gate at a slight offset and copy the selection state
        /// </summary>
        /// <returns>Cloned NOT gate with the same selection state</returns>
        public override Gate Clone()
        {
            // Create a new NOT gate at a slightly offset position
            NotGate clone = new NotGate(_left + 20, _top + 20);

            // Copy the selection state
            clone.Selected = this.Selected;

            return clone;
        }
    }
}
