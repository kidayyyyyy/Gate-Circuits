using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Circuits.Properties;

namespace Circuits
{
    /// <summary>
    /// This class implements an AND gate with 3 pins, 2 inputs and 1 output
    /// </summary>
    public class AndGate : Gate
    {
        /// <summary>
        /// Initialises the gate to the values it is passed in
        /// </summary>
        /// <param name="x">The x position of the gate</param>
        /// <param name="y">The y position of the gate</param>
        public AndGate(int x, int y) : base(x,y)
        {
            // Set the images for what the AND gate will look like when selected or not
            SelectedImage = Properties.Resources.AndGateAllRed;
            UnSelectedImage = Properties.Resources.AndGate;

            // Set dimensions
            Width = SelectedImage.Width;
            Height = SelectedImage.Height;
            Gap = 10;

            //Add the two input pins to the gate
            PinsList.Add(new Pin(this, true, 20));
            PinsList.Add(new Pin(this, true, 20));
            //Add the output pin to the gate
            PinsList.Add(new Pin(this, false, 30));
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

            // Must move the pins too
            PinsList[0].X = x - Gap;
            PinsList[0].Y = y + Gap;
            PinsList[1].X = x - Gap;
            PinsList[1].Y = y + Height;
            PinsList[2].X = x + Width + Gap + 15;
            PinsList[2].Y = y + Height - 15;
        }

        /// <summary>
        /// Evaluate the pins connected to the input pins of the AND gate
        /// </summary>
        /// <returns>True if gate A and B evaluations are True. If neither are True or only one is True then return False</returns>
        public override bool Evaluate()
        {
            
            if (PinsList[0].InputWire == null || PinsList[1].InputWire == null)
            {
                Console.WriteLine("ERROR: Either of the input pins of AND Gate is not connected");
                return false;
            }

            // If two input pins are connected then continue
            // Find the gates connected to the input of the OR gate
            Gate gateA = PinsList[0].InputWire.FromPin.Owner;
            Gate gateB = PinsList[1].InputWire.FromPin.Owner;

            return gateA.Evaluate() && gateB.Evaluate();
            
        }

        /// <summary>
        /// Clones an AND gate at a slight offset
        /// </summary>
        /// <returns>A cloned AND gate with an offset position. Also copies the original selection state</returns>
        public override Gate Clone()
        {
            // Create a new AndGate at a slightly offset position
            AndGate clone = new AndGate(_left + 20, _top + 20);

            // Copy the selection state
            clone.Selected = this.Selected;

            return clone;
        }
    }
}
