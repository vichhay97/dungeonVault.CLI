namespace dungeonVault.CLI
{
    public record Monster(
    string Name,
    int HitPoints,
    List<ArmorClassEntry> ArmorClass
    );

    public record ArmorClassEntry(
        string Type,
        int Value
    );
}