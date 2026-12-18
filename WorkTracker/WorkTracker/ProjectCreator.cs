using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WorkTracker
{
    public partial class ProjectCreator : Form
    {
        public ProjectCreator()
        {
            InitializeComponent();
            this.ProjectCreatorEmployeeLabel.Text = string.Empty;
        }
    }
}
