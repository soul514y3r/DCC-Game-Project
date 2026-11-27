using UnityEngine;
using UnityEngine.UIElements;

public enum ButtonKind
{
    None,
    Consumable,
    Attack,
    Item,
}

[UxmlElement]
public partial class ActionButton : Button
{
    [UxmlAttribute]
    public ButtonKind Kind { get; set; } = ButtonKind.None;
}
