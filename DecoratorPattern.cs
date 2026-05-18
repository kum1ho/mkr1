namespace Lab3;

public interface IHero
{
    string Name { get; }

    int Attack { get; }

    int Defense { get; }

    string Description();
}

public abstract class Hero : IHero
{
    protected Hero(string name, int attack, int defense)
    {
        Name = name;
        Attack = attack;
        Defense = defense;
    }

    public string Name { get; }

    public int Attack { get; }

    public int Defense { get; }

    public virtual string Description()
    {
        return $"{Name} (Attack: {Attack}, Defense: {Defense})";
    }
}

public sealed class Warrior : Hero
{
    public Warrior(string name) : base(name, 12, 8)
    {
    }
}

public sealed class Mage : Hero
{
    public Mage(string name) : base(name, 16, 3)
    {
    }
}

public sealed class Palladin : Hero
{
    public Palladin(string name) : base(name, 10, 12)
    {
    }
}

public abstract class HeroDecorator : IHero
{
    protected HeroDecorator(IHero hero)
    {
        WrappedHero = hero;
    }

    protected IHero WrappedHero { get; }

    public virtual string Name => WrappedHero.Name;

    public virtual int Attack => WrappedHero.Attack;

    public virtual int Defense => WrappedHero.Defense;

    public virtual string Description()
    {
        return WrappedHero.Description();
    }
}

public sealed class WeaponDecorator : HeroDecorator
{
    private readonly string weaponName;
    private readonly int attackBonus;

    public WeaponDecorator(IHero hero, string weaponName, int attackBonus) : base(hero)
    {
        this.weaponName = weaponName;
        this.attackBonus = attackBonus;
    }

    public override int Attack => base.Attack + attackBonus;

    public override string Description()
    {
        return $"{base.Description()} + Weapon[{weaponName}, +{attackBonus} ATK]";
    }
}

public sealed class ArmorDecorator : HeroDecorator
{
    private readonly string armorName;
    private readonly int defenseBonus;

    public ArmorDecorator(IHero hero, string armorName, int defenseBonus) : base(hero)
    {
        this.armorName = armorName;
        this.defenseBonus = defenseBonus;
    }

    public override int Defense => base.Defense + defenseBonus;

    public override string Description()
    {
        return $"{base.Description()} + Armor[{armorName}, +{defenseBonus} DEF]";
    }
}

public sealed class ArtifactDecorator : HeroDecorator
{
    private readonly string artifactName;
    private readonly int attackBonus;
    private readonly int defenseBonus;

    public ArtifactDecorator(IHero hero, string artifactName, int attackBonus, int defenseBonus) : base(hero)
    {
        this.artifactName = artifactName;
        this.attackBonus = attackBonus;
        this.defenseBonus = defenseBonus;
    }

    public override int Attack => base.Attack + attackBonus;

    public override int Defense => base.Defense + defenseBonus;

    public override string Description()
    {
        return $"{base.Description()} + Artifact[{artifactName}, +{attackBonus} ATK, +{defenseBonus} DEF]";
    }
}