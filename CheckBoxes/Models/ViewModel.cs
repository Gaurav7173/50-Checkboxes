using System;
using System.Collections.Generic;

namespace CheckBoxes.Models;

public class ViewModel
{
    public List<CheckBoxOption> checkBoxes { get; set; } = new List<CheckBoxOption>();
    public List<string> sports { get; set; } = new List<string>();
}