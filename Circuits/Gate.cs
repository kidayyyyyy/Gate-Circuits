using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    /// <summary>
    /// Each gate represent different gate, hence being an abstract class
    /// Every gate has its own width, height and gap for pins
    /// Stores the pins in it and the images 
    /// </summary>

    public abstract class Gate
    {
        // The X and Y position values of the top left corner of the gate
        protected int _top; // The Y position
        protected int _left; // The X position

        // The dimensions of the gate
        protected int _width;
        protected int _height;
        protected int _gap;

        // Stores whether the gate has been selected or not
        protected bool _selected;

        // Stores the list of pins for the gate
        protected List<Pin> _pinsList = new List<Pin>();

        // Hold the selection state images for the gates with images 
        protected Image _selectedImage;
        protected Image _unselectedImage;

        // The font and font size for displaying text if needed
        public readonly Font _textFont = new Font("Arial", 12, FontStyle.Bold);


        /// <summary>
        /// Allows read and write of Y position
        /// </summary>
        public int Top { get { return _top; } set { _top = value; } }
        /// <summary>
        /// Allows read and write of X position
        /// </summary>
        public int Left { get { return _left; } set { _left = value; } }
        /// <summary>
        /// Allows read and write of the width
        /// </summary>
        public int Width { get { return _width; } set { _width = value; } }
        /// <summary>
        /// Allows read and write of the height
        /// </summary>
        public int Height { get { return _height; } set { _height = value; } }
        /// <summary>
        /// Allows read and write of the gap
        /// </summary>
        public int Gap { get { return _gap; }  set { _gap = value; } }  

        /// <summary>
        /// Allows read and write for is selected bool
        /// </summary>
        public bool Selected { get { return _selected; }  set { _selected = value; } }

        /// <summary>
        /// Allows read and write for different images of gate based on selection state
        /// </summary>
        public Image SelectedImage { get { return _selectedImage; } set { _selectedImage = value; } }
        public Image UnSelectedImage { get { return _unselectedImage; } set { _unselectedImage = value; } }

        /// <summary>
        /// Allows list of pins in gate to be readable
        /// </summary>
        public List<Pin> PinsList { get { return _pinsList; } }

        /// <summary>
        /// Intialises the gate from the values passed in. Not selected will be default
        /// </summary>
        /// <param name="x">The X position of the gate</param>
        /// <param name="y">The Y position of the gate</param>
        public Gate(int x, int y)
        {
            // New gates will be not selected by default
            Selected = false;
            Left = x;
            Top = y;
        }

        /// <summary>
        /// Checks if the if the gate has been clicked on 
        /// </summary>
        /// <param name="x">The X position of the mouse</param>
        /// <param name="y">The Y position of the mouse</param>
        /// <returns></returns>
        public virtual bool IsMouseOn(int x, int y)
        {
            // Check if the mouse X and Y position is within the dimensions of the gate 
            if (_left <= x && x < _left + _width && _top <= y && y < _top + _height)
            {
                return true;
            } else
            {
                return false;
            }
        }

        /// <summary>
        /// Moves the gate to the position specified
        /// </summary>
        /// <param name="x">The X position to move to</param>
        /// <param name="y">The Y position to move to</param>
        public virtual void MoveTo(int x, int y)
        {
            //Set the position of the gate to the values passed in
            Left = x;
            Top = y;
        }

        /// <summary>
        /// Draws the gate in the normal colour or in the selected colour
        /// </summary>
        /// <param name="paper">The graphic to draw with</param>
        public virtual void Draw(Graphics paper)
        {
            //Draw each of the pins in the list
            foreach (Pin p in PinsList)
            {
                p.Draw(paper);
            }

            // Display the image whether it is selected or not using the set images
            paper.DrawImage(Selected ? SelectedImage : UnSelectedImage, Left, Top);
        }

        // These are abstract methods as each gates are different 

        /// <summary>
        /// Abstract method to derive the gate's output.
        /// </summary>
        /// <returns>The result of the gate's evaluation</returns>
        public abstract bool Evaluate();

        /// <summary>
        /// Abstract method for cloning different gates
        /// </summary>
        /// <returns>The gate user wants to be cloned</returns>
        public abstract Gate Clone();
    }
}
