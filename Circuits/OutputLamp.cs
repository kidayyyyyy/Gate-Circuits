using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    /// <summary>
    /// The output lamp which will display the result of logic operations with 0 (off) or 1 (on) 
    /// The lamp will only have 1 pin which is the input pin
    /// </summary>

    public class OutputLamp : Gate
    {
        // Stores the value of output after evaluating logic operations.
        private bool _isOn;

        // The colour of the lamp when on
        private Brush _onStateColour = Brushes.Yellow;
        // The colour of the lamp when off
        private Brush _offStateColour = Brushes.White;
        // The colour of the lamp when selected
        private Brush _selectedColour = Brushes.Red;

        // Get set for the binary output value
        public bool IsOn{ get { return _isOn; } set { _isOn = value; } }

        /// <summary>
        /// Initialises the output lamp from values passed in
        /// </summary>
        /// <param name="x">The X position of the lamp</param>
        /// <param name="y">The Y position of the lamp</param>
        public OutputLamp (int x, int y) : base (x, y) 
        {
            // Initialise the dimensions of the lamp
            Width = 40;
            Height = 40;
            Gap = 50;

            // Add an input pin
            PinsList.Add(new Pin(this, true, 20));

            // Move the lamp when output lamp initialised
            MoveTo(x,y);
        }

        /// <summary>
        /// Draw the lamp and change the colour of the lamp via selection or the output value 
        /// </summary>
        /// <param name="paper">The graphic paper used to draw the lamp</param>
        public override void Draw(Graphics paper)
        {
           // Draw the input pin
            PinsList[0].Draw(paper);

            // Set the colour based on if it is on or off
            Brush currentState = IsOn ? _onStateColour : _offStateColour;
            // The text to show the binary value of the lamp
            string stateText = IsOn ? "1 (On)" : "0 (Off)";

            // Draw the lamp using the colour if its selected or the current state colour
            paper.FillEllipse(Selected ? _selectedColour : currentState, Left, Top, Width, Height);

            // Draw a black outline of the lamp
            paper.DrawEllipse(new Pen(Color.Black, 1), Left, Top, Width, Height);
            // Display the text of the lamp to the right
            paper.DrawString(stateText, _textFont, Brushes.Black, Left + Gap, Top + 11);
        }

        /// <summary>
        /// Moves the lamp and the input pin
        /// </summary>
        /// <param name="x">The X position of the lamp to move to</param>
        /// <param name="y">The Y position of the lamp to move to</param>
        public override void MoveTo(int x, int y)
        {
            base.MoveTo(x, y);

            // Move the pin too
            PinsList[0].X = x - 10;
            PinsList[0].Y = y  + (Height/2);
        }

        /// <summary>
        /// Since this is an abstract method, will just return false
        /// </summary>
        /// <returns>Output lamps do no produce any output. They just display the result to the user</returns>
        public override bool Evaluate()
        {
            return false;
        }

        /// <summary>
        /// Update the state of the lamp whether it is on or off from the output pin gate to the input pin
        /// </summary>
        public void UpdateState()
        {
            // Checks if the input wire is connected
            if (PinsList[0].InputWire == null)
            {
                Console.WriteLine("Error: The input pin of the output lamp is not connected");
                // Since nothing is connected, just return an off signal just to be sure
                IsOn = false;
                return;
            }

            // Find the gate of the input pin is connected to
            Gate inputGate = PinsList[0].InputWire.FromPin.Owner;
            // Set the on or off state from the evaluation of the gate it is connected to
            IsOn = inputGate.Evaluate();
        }

        /// <summary>
        /// Clones the output lamp
        /// </summary>
        /// <returns>A cloned output lamp with a slight offset, also copies the selection state and on or off state</returns>
        public override Gate Clone()
        {
            // Create a new OutputLamp at a slightly offset position
            OutputLamp clone = new OutputLamp(_left + 20, _top + 20);

            // Copy the lamp state
            clone.IsOn = this.IsOn;

            // Copy the selection state
            clone.Selected = this.Selected;

            return clone;
        }
    }
}
