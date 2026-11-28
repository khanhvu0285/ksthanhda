namespace Hotel.Common;

public sealed record SelectOptionItem(
    string Value,
    string Text,
    bool Selected = false);
