// One instance per equipped copy. Used as the "source" tag on everything the item grants,
// so two copies of the same item can be added and removed independently.
public class EquippedItem
{
    public ItemDefinition Item { get; }
    public EquippedItem(ItemDefinition item) { Item = item; }
}