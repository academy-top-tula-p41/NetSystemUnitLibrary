using UnitLibrary;
using System;
using System.Collections.Generic;
using System.Text;

namespace UnitLibrary
{
    class Infantry : Unit
    {
        public Infantry() : base("Infantry", 50, 70) { }
    }

    class Archer : Unit
    {
        public Archer() : base("Archer", 65, 40) { }
    }
}
