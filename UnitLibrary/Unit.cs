namespace UnitLibrary
{
    public class Unit
    {
        const int MaxHealth = 100;
        public string Name { get; set; }
        public int Health { get; set; }
        public int AttackPower { get; set; }
        public int Defence { get; set; }
        public bool IsAlive => Health > 0;

        public Unit() { Name = ""; }
        public Unit(string name, int attack, int defence)
        {
            Name = name;
            Health = 100;
            AttackPower = attack;
            Defence = defence;
        }

        public virtual void Attack(Unit target)
        {
            if (!IsAlive)
            {
                Console.WriteLine($"{Name} defeated and unable attack");
                return;
            }

            if (!target.IsAlive)
            {
                Console.WriteLine($"{target.Name} already defeated");
                return;
            }

            int damage = Math.Max(1, AttackPower - target.Defence);
            Console.WriteLine($"{Name} attacked {target.Name} and deals {damage} damage");
            target.TakeDamage(damage);
        }

        public virtual void TakeDamage(int damage)
        {
            Health = Math.Max(0, Health - damage);
            Console.WriteLine($"{Name} receive {damage} of damage. HP: {(double)Health / MaxHealth}");

            if (!IsAlive)
                Console.WriteLine($"{Name} defeated");
        }

        public override string ToString()
        {
            return $"{Name} | HP: {(double)Health / MaxHealth} | ATK: {AttackPower} | DEF: {Defence} | {(IsAlive ? "Ready To Fight" : "Defeated")}";
        }
    }
}
