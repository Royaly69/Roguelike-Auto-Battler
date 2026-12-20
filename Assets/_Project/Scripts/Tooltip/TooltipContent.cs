using System;
using System.Collections.Generic;

public struct TooltipLine
{
    public string label;
    public string value;   // may contain rich text (colors)
}

// What a tooltip shows. The views know nothing about items or units, they only render this.
public class TooltipContent
{
    public string title;
    public string subtitle;   // optional
    public string body;       // optional, rich text
    public List<TooltipLine> lines = new List<TooltipLine>();
    public string actionLabel;   // optional button (e.g. Discard)
    public Action action;
}